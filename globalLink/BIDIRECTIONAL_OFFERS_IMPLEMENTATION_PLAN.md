# Bidirectional Offers Implementation Plan

## Overview
Implementing a **bidirectional marketplace** where:
1. **Travelers** can create offers on **Buyer Requests** (existing ✅)
2. **Buyers** can create offers on **Traveler Trips** (NEW 🆕)

## Database Changes

### Offer Entity (COMPLETED ✅)

```csharp
public class Offer : Entity
{
    // For Traveler Offers on Buyer Requests
    public Guid? RequestId { get; set; }              // For traveler offers
    public string? TravelerId { get; set; }            // Traveler making offer
    public Guid? TripId { get; set; }                  // Optional link to trip
    
    // For Buyer Offers on Traveler Trips
    public Guid? TravelerTripId { get; set; }         // For buyer offers  
    public string? BuyerId { get; set; }               // Buyer making offer
    
    // Common
    public decimal Price { get; set; }
    public string? Message { get; set; }
    public OfferStatus Status { get; set; }
    public OfferType Type { get; set; }                // NEW: TravelerOffer or BuyerOffer
}

public enum OfferType
{
    TravelerOffer = 0,  // Traveler → Buyer Request
    BuyerOffer = 1      // Buyer → Traveler Trip
}
```

### Validation Rules:
- Either (`RequestId` + `TravelerId`) OR (`TravelerTripId` + `BuyerId`) must be set
- Both cannot be set at the same time
- Type must match the filled fields

## Service Layer Changes

### IOfferService - New Methods:

```csharp
// For BUYERS to create offers on traveler trips
Task<string> CreateBuyerOfferAsync(string buyerId, CreateBuyerOfferModel model);

// Get offers for a specific trip (for trip owner)
Task<IEnumerable<OfferModel>> GetTripOffersAsync(string tripId, string userId);

// For TRAVELERS to accept buyer offers on their trips
// (AcceptOfferAsync will be updated to handle both cases)
```

### OfferService - Method Updates:

#### 1. CreateOfferAsync (Existing - Traveler offers on requests)
- Keep as is
- Set `Type = OfferType.TravelerOffer`
- Validate traveler cannot offer on own request

#### 2. CreateBuyerOfferAsync (NEW - Buyer offers on trips)
```csharp
public async Task<string> CreateBuyerOfferAsync(string buyerId, CreateBuyerOfferModel model)
{
    // 1. Validate buyer is enabled
    // 2. Validate trip exists and is active
    // 3. Validate buyer is not the trip owner
    // 4. Validate price > 0
    // 5. Create offer with Type = BuyerOffer
    // 6. Set TravelerTripId, BuyerId
    // 7. Leave RequestId, TravelerId as null
}
```

#### 3. AcceptOfferAsync (UPDATE - Handle both flows)
```csharp
public async Task<string> AcceptOfferAsync(string offerId, string userId)
{
    var offer = await GetOfferWithDetails(offerId);
    
    if (offer.Type == OfferType.TravelerOffer)
    {
        // EXISTING FLOW: Buyer accepts traveler's offer
        // - Validate user is the buyer (request owner)
        // - Create match with buyer request
        // - Set match.Request, match.Traveler
    }
    else // OfferType.BuyerOffer
    {
        // NEW FLOW: Traveler accepts buyer's offer
        // - Validate user is the traveler (trip owner)
        // - Create match with traveler trip
        // - Set match.Buyer, match.Traveler
        // - Need to create a temporary BuyerRequest OR adjust Match entity
    }
}
```

#### 4. Query Methods to Update:
- `GetOfferDetailsAsync` - handle both types
- `GetRequestOffersAsync` - keep as is (for requests only)
- `GetTripOffersAsync` - NEW (for trips)
- `GetUserOffersAsync` - update to include buyer offers
- `GetOfferAnalyticsAsync` - update for both types

## Match Creation Challenge

**Problem**: Current `Match` entity requires:
- `RequestId` (Guid)
- `TravelerId` (string)
- `OfferId` (Guid)

**For Buyer Offers on Trips**, we have:
- No `BuyerRequest` (buyer is offering on an existing trip)
- `TravelerTripId` instead
- Need to link buyer somehow

### Solution Options:

#### Option A: Make RequestId Nullable in Match
```csharp
public class Match : Entity
{
    public Guid? RequestId { get; set; }              // Nullable
    public Guid? TravelerTripId { get; set; }         // NEW
    public string BuyerId { get; set; }               // NEW - extracted from request or offer
    public string TravelerId { get; set; }
    public Guid OfferId { get; set; }
    // ... rest
}
```

**Pros**:
- Clean separation
- Both flows can coexist
- Match can reference either request or trip

**Cons**:
- Requires Match entity changes
- Migration needed
- More complex

#### Option B: Auto-create Buyer Request
When buyer creates offer on trip:
1. Auto-generate a minimal `BuyerRequest` based on trip details
2. Link offer to this auto-generated request
3. Use existing match creation logic

**Pros**:
- No Match entity changes needed
- Reuses existing logic

**Cons**:
- Creates "fake" buyer requests
- More database records
- Less clean

### Recommended: Option A (Proper Implementation)

Update Match entity to support both flows properly.

## API Endpoints

### New Endpoints:

```
POST /api/Offer/trip/{tripId}
- Buyer creates offer on traveler trip
- Body: CreateBuyerOfferModel
- Auth: Buyer only

GET /api/Offer/trip/{tripId}
- Get all offers for a trip
- Auth: Trip owner (traveler) or offer makers

POST /api/Offer/{offerId}/accept
- Accept offer (EXISTING but updated logic)
- For traveler offers: Buyer accepts
- For buyer offers: Traveler accepts
```

### Updated Models:

```csharp
public class CreateBuyerOfferModel
{
    [Required]
    public string TravelerTripId { get; set; }
    
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
    
    public string? Message { get; set; }
}

public class OfferModel
{
    // Existing fields...
    public OfferType Type { get; set; }              // NEW
    public string? TravelerTripId { get; set; }      // NEW
    public string? BuyerId { get; set; }             // NEW
    public string? BuyerName { get; set; }           // NEW
}
```

## Payment & Delivery Flow

### For Buyer Offers on Trips:

```
1. Traveler creates Trip
2. Buyer creates Offer on Trip
3. Traveler accepts Offer
4. Match created
5. BUYER pays (same as current flow)
6. Traveler ships
7. OTP verification
8. Payment released to traveler
```

**Same payment flow, just reversed offer direction!**

## Implementation Order

1. ✅ Update Offer entity
2. ✅ Update ApplicationDbContext
3. 🔄 Update Match entity (Option A)
4. 🔄 Create migration
5. 🔄 Update OfferService - Add CreateBuyerOfferAsync
6. 🔄 Update OfferService - Modify AcceptOfferAsync
7. 🔄 Update OfferService - Add GetTripOffersAsync
8. 🔄 Update OfferService - Update query methods
9. 🔄 Update offer models
10. 🔄 Add controller endpoints
11. 🔄 Test both flows
12. 🔄 Update documentation

## Testing Plan

### Test Case 1: Buyer Offers on Trip
1. Traveler creates trip
2. Buyer creates offer on trip
3. Verify offer created with correct Type
4. Traveler views offers on their trip
5. Traveler accepts offer
6. Match created successfully
7. Payment flow works

### Test Case 2: Traveler Offers on Request (Existing)
1. Buyer creates request
2. Traveler creates offer
3. Buyer accepts
4. Match created
5. Payment flow works

### Test Case 3: Cross-Type Validation
1. Buyer cannot accept buyer offer
2. Traveler cannot accept traveler offer
3. Cannot create offer on own request/trip
4. Price must be > 0

## Migration Strategy

```sql
-- Add new columns to Offers table
ALTER TABLE Offers ADD TravelerTripId uniqueidentifier NULL;
ALTER TABLE Offers ADD BuyerId nvarchar(450) NULL;
ALTER TABLE Offers ADD Type nvarchar(32) NOT NULL DEFAULT 'TravelerOffer';

-- Make existing columns nullable
ALTER TABLE Offers ALTER COLUMN RequestId uniqueidentifier NULL;
ALTER TABLE Offers ALTER COLUMN TravelerId nvarchar(450) NULL;

-- Add indexes
CREATE INDEX IX_Offers_TravelerTripId_BuyerId ON Offers(TravelerTripId, BuyerId);

-- Add foreign keys
ALTER TABLE Offers ADD CONSTRAINT FK_Offers_TravelerTrips_TravelerTripId 
    FOREIGN KEY (TravelerTripId) REFERENCES TravelerTrips(Id);
ALTER TABLE Offers ADD CONSTRAINT FK_Offers_Users_BuyerId 
    FOREIGN KEY (BuyerId) REFERENCES AspNetUsers(Id);

-- Update existing offers to have Type = 'TravelerOffer'
UPDATE Offers SET Type = 'TravelerOffer' WHERE Type IS NULL OR Type = '';
```

---

**Status**: Planning Complete  
**Next Step**: Update Match entity to support both flows

