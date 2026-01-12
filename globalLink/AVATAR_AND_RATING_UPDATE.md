# Avatar URL and Rating Update Summary

## Overview
Updated all endpoints that return `TripSummaryModel` and `RequestSummaryModel` to include:
- **Traveler Avatar URL** and **Traveler Rating** for trips
- **Buyer Avatar URL** and **Buyer Rating** for requests

## Files Updated

### 1. TravelerTripService.cs
Updated the following methods to include traveler avatar URL and rating:

- ✅ `GetAvailableTripsAsync()` - **Already had these fields**
  - Endpoint: `GET /api/TravelerTrip/available`
  - This is the main endpoint mentioned by the user

- ✅ `GetUserTripsAsync()` - **UPDATED**
  - Endpoint: `GET /api/TravelerTrip/my-trips`
  - Now includes: `TravelerId`, `TravelerName`, `TravelerAvatarUrl`, `TravelerRating`

- ✅ `SearchTripsAsync()` - **UPDATED**
  - Endpoint: `POST /api/TravelerTrip/search`
  - Now includes: `TravelerId`, `TravelerName`, `TravelerAvatarUrl`, `TravelerRating`

- ✅ `GetRecommendedRequestsForTripAsync()` - **UPDATED**
  - Endpoint: `GET /api/TravelerTrip/{tripId}/recommended-requests`
  - Now includes buyer info: `BuyerId`, `BuyerName`, `BuyerAvatarUrl`, `BuyerRating`, `ImageUrl`

### 2. BuyerRequestService.cs
Updated the following methods to include buyer avatar URL and rating:

- ✅ `GetUserRequestsAsync()` - **Already had these fields**
  - Endpoint: `GET /api/BuyerRequest/my-requests`
  - This is the main endpoint for reading requests for the buyer

- ✅ `GetAllRequestsAsync()` - **Already had these fields**
  - Endpoint: `GET /api/BuyerRequest/all`

- ✅ `SearchRequestsAsync()` - **UPDATED**
  - Endpoint: `POST /api/BuyerRequest/search`
  - Now includes: `BuyerId`, `BuyerName`, `BuyerAvatarUrl`, `BuyerRating`, `ImageUrl`

- ✅ `GetRecommendedRequestsAsync()` - **UPDATED**
  - Endpoint: `GET /api/BuyerRequest/recommended`
  - Now includes: `BuyerId`, `BuyerName`, `BuyerAvatarUrl`, `BuyerRating`, `ImageUrl`

### 3. MatchService.cs
Updated `GetMatchDetailsAsync()` to include both buyer and traveler information:

- ✅ **UPDATED**
  - Endpoint: `GET /api/Match/{matchId}`
  - For `RequestSummaryModel`: includes `BuyerId`, `BuyerName`, `BuyerAvatarUrl`, `BuyerRating`, `ImageUrl`
  - For `TripSummaryModel`: includes `TravelerId`, `TravelerName`, `TravelerAvatarUrl`, `TravelerRating`

### 4. OfferService.cs
Updated `GetOfferDetailsAsync()` to include both buyer and traveler information:

- ✅ **UPDATED**
  - Endpoint: `GET /api/Offer/{offerId}`
  - For `RequestSummaryModel`: includes `BuyerId`, `BuyerName`, `BuyerAvatarUrl`, `BuyerRating`, `ImageUrl`
  - For `TripSummaryModel`: includes `TravelerId`, `TravelerName`, `TravelerAvatarUrl`, `TravelerRating`

## Rating Calculation

### Traveler Rating
Calculated as the average of all ratings where:
- `ToUserId` = Traveler's ID
- `RoleContext` = "BuyerRatesTraveler"

### Buyer Rating
Calculated as the average of all ratings where:
- `ToUserId` = Buyer's ID
- `RoleContext` = "TravelerRatesBuyer"

## Models Already Supported These Fields

The view models (`TripSummaryModel` and `RequestSummaryModel`) already had these properties defined:

### TripSummaryModel
```csharp
public string TravelerId { get; set; }
public string TravelerName { get; set; }
public string? TravelerAvatarUrl { get; set; }
public decimal TravelerRating { get; set; }
```

### RequestSummaryModel
```csharp
public string BuyerId { get; set; }
public string BuyerName { get; set; }
public string? BuyerAvatarUrl { get; set; }
public decimal BuyerRating { get; set; }
```

## Testing

To test the changes, make API calls to any of the updated endpoints. The response should now include:

1. **For trips** (`TripSummaryModel`):
   - `travelerId`: ID of the traveler
   - `travelerName`: Full name of the traveler
   - `travelerAvatarUrl`: URL to the traveler's avatar image (or null if not set)
   - `travelerRating`: Average rating score for the traveler (0 if no ratings)

2. **For requests** (`RequestSummaryModel`):
   - `buyerId`: ID of the buyer
   - `buyerName`: Full name of the buyer
   - `buyerAvatarUrl`: URL to the buyer's avatar image (or null if not set)
   - `buyerRating`: Average rating score for the buyer (0 if no ratings)
   - `imageUrl`: URL to the request image (if any)

## Note on Avatar URLs

If a user doesn't have an avatar set (`AvatarUrl` is null in the database), the `travelerAvatarUrl` or `buyerAvatarUrl` field will be `null` in the response. Make sure users can upload their avatars through the user profile endpoints to populate this field.

## Database Migration

A database migration was required to add the `ImageUrl` column to the `BuyerRequests` table:

**Migration:** `20251123121930_AddImageUrlToBuyerRequest`

This migration adds:
- `ImageUrl` column to the `BuyerRequests` table (nvarchar(max), nullable)

The migration has been applied successfully to the database.

