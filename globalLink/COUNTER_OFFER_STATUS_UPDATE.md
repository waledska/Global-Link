# Counter Offer Status Tracking - Implementation Complete

## Summary
Added proper status tracking for counter offers to track their lifecycle (Pending → Accepted/Rejected).

---

## ✅ Changes Made

### 1. **Added CounterOfferStatus Enum**
File: `DataAndContext/ModelsForProject/OfferCounter.cs`

```csharp
public enum CounterOfferStatus
{
    Pending = 0,   // Initial state when created
    Accepted = 1,  // When accepted by the other party
    Rejected = 2   // When rejected by the other party
}
```

### 2. **Added Status Field to OfferCounter Model**
```csharp
public CounterOfferStatus Status { get; set; } = CounterOfferStatus.Pending;
```

### 3. **Updated AcceptCounterOfferAsync**
File: `Services/OfferService.cs`

**New Validations:**
- ✅ Check if counter offer is pending
- ✅ Set counter offer status to Accepted
- ✅ Update counter offer's UpdatedAt timestamp
- ✅ **Automatically reject all other pending counter offers** on the same offer

**Logic:**
```csharp
if (counterOffer.Status != CounterOfferStatus.Pending)
    return "Counter offer is not pending";

// Mark as accepted
counterOffer.Status = CounterOfferStatus.Accepted;
counterOffer.UpdatedAt = DateTime.UtcNow;

// Reject all other pending counter offers
var otherCounterOffers = await _context.OfferCounters
    .Where(c => c.OfferId == counterOffer.OfferId && 
                c.Id != counterOffer.Id && 
                c.Status == CounterOfferStatus.Pending)
    .ToListAsync();

foreach (var other in otherCounterOffers)
{
    other.Status = CounterOfferStatus.Rejected;
    other.UpdatedAt = DateTime.UtcNow;
}
```

### 4. **Updated RejectCounterOfferAsync**
**New Validations:**
- ✅ Check if counter offer is pending
- ✅ Set counter offer status to Rejected
- ✅ Update counter offer's UpdatedAt timestamp

**Logic:**
```csharp
if (counterOffer.Status != CounterOfferStatus.Pending)
    return "Counter offer is not pending";

counterOffer.Status = CounterOfferStatus.Rejected;
counterOffer.UpdatedAt = DateTime.UtcNow;
```

### 5. **Updated CounterOfferModel**
File: `vModels/offerModels.cs`

**Added Fields:**
```csharp
public DateTime? UpdatedAt { get; set; }
public CounterOfferStatus Status { get; set; }
```

**Removed:**
- Old: `public string Status { get; set; } = default!; // Pending/Accepted/Rejected`
- Now using enum instead of string

### 6. **Updated Service Queries**
All places that return `CounterOfferModel` now include:
```csharp
CreatedAt = c.CreatedAt,
UpdatedAt = c.UpdatedAt,
Status = c.Status
```

**Locations:**
- `GetOfferDetailsAsync` - Returns counter offers with offer details
- `GetCounterOffersAsync` - Returns all counter offers for an offer

### 7. **Created Database Migration**
File: `Migrations/20251026163744_AddStatusToOfferCounter.cs`

Adds `Status` column to `OfferCounters` table with default value 0 (Pending).

---

## 🔄 Counter Offer Lifecycle

```
1. Counter Offer Created
   Status: Pending
   
2a. Counter Offer Accepted
    Status: Accepted
    → Original offer price updated
    → All other counter offers rejected automatically
    
2b. Counter Offer Rejected
    Status: Rejected
    → No changes to original offer
```

---

## 📊 Status Meanings

| Status | Value | Meaning | Can Modify? |
|--------|-------|---------|-------------|
| **Pending** | 0 | Just created, awaiting response | ✅ Can accept/reject |
| **Accepted** | 1 | Accepted by other party, price updated | ❌ Final state |
| **Rejected** | 2 | Rejected by other party | ❌ Final state |

---

## 🎯 Business Rules

### When Accepting a Counter Offer:
1. ✅ Only the user who DID NOT create it can accept
2. ✅ Must be in Pending status
3. ✅ Updates the original offer's price
4. ✅ Sets counter offer to Accepted
5. ✅ **Automatically rejects all other pending counter offers** (prevents multiple acceptances)

### When Rejecting a Counter Offer:
1. ✅ Only the user who DID NOT create it can reject
2. ✅ Must be in Pending status
3. ✅ Sets counter offer to Rejected
4. ✅ No changes to original offer

### Who Can Do What:
- **Traveler** (who made the offer):
  - Can create counter offer ❌ (would be negotiating with themselves)
  - Can accept buyer's counter offer ✅
  - Can reject buyer's counter offer ✅

- **Buyer** (who owns the request):
  - Can create counter offer ✅
  - Can accept traveler's counter offer ✅
  - Can reject traveler's counter offer ✅

---

## 🧪 Testing Scenarios

### Scenario 1: Buyer Creates Counter Offer, Traveler Accepts
```
1. Original Offer: Traveler offers $50
2. Buyer creates counter offer: $45
   → Status: Pending
3. Traveler accepts counter offer
   → Status: Accepted
   → Original offer price: $50 → $45
```

### Scenario 2: Multiple Counter Offers
```
1. Original Offer: $50
2. Buyer creates counter offer A: $45 (Status: Pending)
3. Buyer creates counter offer B: $40 (Status: Pending)
4. Traveler accepts counter offer B ($40)
   → Counter offer B Status: Accepted
   → Counter offer A Status: Rejected (automatic)
   → Original offer price: $50 → $40
```

### Scenario 3: Cannot Accept/Reject Already Processed
```
1. Counter offer Status: Accepted
2. Try to reject it
   → ❌ "Counter offer is not pending"
```

### Scenario 4: Cannot Accept Own Counter Offer
```
1. Buyer creates counter offer: $45
2. Buyer tries to accept it
   → ❌ "You cannot accept your own counter offer"
```

---

## 📝 API Response Examples

### GET /api/Offer/{offerId}/counter-offers

**Before (old):**
```json
{
  "id": "abc123",
  "price": 45.00,
  "status": "Pending"  // Always showed "Pending" hardcoded
}
```

**After (now):**
```json
{
  "id": "abc123",
  "price": 45.00,
  "createdAt": "2025-10-26T10:00:00Z",
  "updatedAt": "2025-10-26T10:05:00Z",
  "status": "Accepted"  // Actual status from database
}
```

**Status Values in JSON:**
- Since we added `JsonStringEnumConverter` in `Program.cs`, enums are returned as strings:
  - `"Pending"`
  - `"Accepted"`
  - `"Rejected"`

---

## 🚀 Next Steps

To apply the migration to the database:
```bash
cd globalLink
dotnet ef database update
```

Or the app will auto-migrate on startup if configured.

---

## ✅ Checklist

- ✅ Created CounterOfferStatus enum
- ✅ Added Status field to OfferCounter model
- ✅ Updated AcceptCounterOfferAsync with status logic
- ✅ Updated RejectCounterOfferAsync with status logic
- ✅ Added auto-rejection of other counter offers when one is accepted
- ✅ Updated CounterOfferModel view model
- ✅ Updated all service queries to include status
- ✅ Created and verified database migration
- ✅ Build succeeded with no errors

---

## 📌 Important Notes

1. **Default Status**: All new counter offers start as `Pending` (value 0)
2. **Enum as String**: Counter offer status is returned as string in API responses (e.g., "Pending", not 0)
3. **Immutable States**: Once Accepted or Rejected, status cannot be changed
4. **Cascade Rejection**: Accepting one counter offer automatically rejects all others
5. **Timestamp Tracking**: UpdatedAt is set when status changes

