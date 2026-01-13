# Match Tracking Simplification Plan

## 🎯 **Goal**
Simplify match tracking by removing manual location updates and using predefined status milestones (like Amazon tracking).

---

## 📊 **New Match Status Flow**

### Status Timeline (Shown to Buyer after Payment)

```
1. Paid                    → Payment completed, waiting for traveler
2. ProductReceived         → "The traveler received the product"
3. OnWayToAirport          → "On the way to the airport"
4. BoardedPlane            → "He got on the plane"
5. LandedAtDestination     → "Get off the plane"
6. AtDeliveryLocation      → "At the delivery site"
7. Delivered               → "Package received" (OTP verified)
8. Completed               → Payment released to traveler
```

**Alternative Flows**:
- `Cancelled` - Match cancelled
- `Disputed` - Dispute raised
- `Refunded` - Payment refunded to buyer

---

## 🔄 **Status Transitions**

### Who Can Update Status

| From Status | To Status | Who Can Update | Action Required |
|-------------|-----------|----------------|-----------------|
| `Paid` | `ProductReceived` | Traveler | Click "Confirm Product Received" |
| `ProductReceived` | `OnWayToAirport` | Traveler | Click "On Way to Airport" |
| `OnWayToAirport` | `BoardedPlane` | Traveler | Click "Boarded Plane" |
| `BoardedPlane` | `LandedAtDestination` | Traveler | Click "Landed at Destination" |
| `LandedAtDestination` | `AtDeliveryLocation` | Traveler | Click "At Delivery Location" |
| `AtDeliveryLocation` | `Delivered` | Buyer | Generate & Traveler Verify OTP |
| `Delivered` | `Completed` | System | Automatic after OTP verification |

---

## 🗑️ **What to Remove**

### 1. From Match Entity
- ❌ `CurrentLocation` (string)
- ❌ `CurrentLatitude` (decimal?)
- ❌ `CurrentLongitude` (decimal?)
- ❌ `LastLocationUpdate` (DateTime?)

### 2. From MatchController
- ❌ `UpdateDeliveryLocation` endpoint (POST `/api/match/{matchId}/update-location`)

### 3. From MatchService
- ❌ `UpdateDeliveryLocationAsync` method

### 4. From View Models
- ❌ `UpdateLocationModel` class
- ❌ Location fields from `MatchDetailsModel`

---

## ✅ **What to Add**

### 1. New Endpoint in MatchController
```csharp
[HttpPost("{matchId}/update-status")]
public async Task<IActionResult> UpdateMatchStatus(
    string matchId, 
    [FromBody] UpdateMatchStatusModel model)
```

### 2. New Method in MatchService
```csharp
public async Task<string> UpdateMatchStatusAsync(
    string matchId, 
    string userId, 
    string newStatus)
```

### 3. New View Model
```csharp
public class UpdateMatchStatusModel
{
    [Required]
    public string Status { get; set; } = default!;
    public string? Notes { get; set; }
}
```

### 4. Status Display Helper
```csharp
public static class MatchStatusHelper
{
    public static string GetStatusDisplayText(string status)
    {
        return status switch
        {
            "Paid" => "Payment completed",
            "ProductReceived" => "The traveler received the product",
            "OnWayToAirport" => "On the way to the airport",
            "BoardedPlane" => "He got on the plane",
            "LandedAtDestination" => "Get off the plane",
            "AtDeliveryLocation" => "At the delivery site",
            "Delivered" => "Package received",
            "Completed" => "Delivery completed",
            _ => status
        };
    }
}
```

---

## 📋 **Implementation Steps**

1. ✅ Update Match entity (remove location fields)
2. ✅ Update MatchDetailsModel (remove location fields)
3. ✅ Remove UpdateLocationModel
4. ✅ Add UpdateMatchStatusModel
5. ✅ Remove UpdateDeliveryLocationAsync from MatchService
6. ✅ Add UpdateMatchStatusAsync to MatchService
7. ✅ Remove UpdateDeliveryLocation endpoint from MatchController
8. ✅ Add UpdateMatchStatus endpoint to MatchController
9. ✅ Update StartDeliveryAsync to set status to "ProductReceived"
10. ✅ Update VerifyReceiveOtpAsync to set status to "Delivered" then "Completed"
11. ✅ Update ApplicationDbContext (remove location columns)
12. ✅ Create migration

---

## 🎯 **Timeline Display Logic**

### For Buyer
Show all statuses after "Paid" in chronological order with timestamps:

```
✅ Payment completed - Nov 5, 2025 10:00 AM
✅ The traveler received the product - Nov 5, 2025 2:00 PM
✅ On the way to the airport - Nov 5, 2025 4:00 PM
🔄 He got on the plane - In progress
⏳ Get off the plane - Pending
⏳ At the delivery site - Pending
⏳ Package received - Pending
```

### For Traveler
Show current status and next action:

```
Current Status: On the way to the airport
Next Action: Click "Boarded Plane" when you board
```

---

## 🔒 **Validation Rules**

1. ✅ Only traveler can update status (except OTP verification)
2. ✅ Can only move to next status in sequence
3. ✅ Cannot skip statuses
4. ✅ Cannot go backwards
5. ✅ Match must be in "Paid" status or later
6. ✅ User must be traveler (for status updates)
7. ✅ Status must be valid

---

## 📊 **Status Enum**

```csharp
public enum MatchStatus
{
    Created,              // Match created
    PaymentPending,       // Waiting for payment
    Paid,                 // Payment completed ⭐ Timeline starts here
    ProductReceived,      // Traveler received product
    OnWayToAirport,       // Traveler heading to airport
    BoardedPlane,         // Traveler boarded plane
    LandedAtDestination,  // Traveler landed
    AtDeliveryLocation,   // Traveler at delivery site
    Delivered,            // Product delivered (OTP verified)
    Completed,            // Payment released
    Cancelled,            // Match cancelled
    Disputed,             // Dispute raised
    Refunded              // Payment refunded
}
```

---

## 🧪 **Testing Scenarios**

### Happy Path
1. Payment completed → Status = "Paid"
2. Traveler clicks "Confirm Product Received" → Status = "ProductReceived"
3. Traveler clicks "On Way to Airport" → Status = "OnWayToAirport"
4. Traveler clicks "Boarded Plane" → Status = "BoardedPlane"
5. Traveler clicks "Landed" → Status = "LandedAtDestination"
6. Traveler clicks "At Delivery Location" → Status = "AtDeliveryLocation"
7. Buyer generates OTP, Traveler verifies → Status = "Delivered"
8. System automatically → Status = "Completed"

### Error Cases
- ❌ Try to skip status (e.g., Paid → BoardedPlane)
- ❌ Try to go backwards (e.g., BoardedPlane → OnWayToAirport)
- ❌ Buyer tries to update status (only traveler can)
- ❌ Update status before payment

---

## 📝 **Migration Required**

```sql
-- Remove location tracking columns
ALTER TABLE Matches DROP COLUMN CurrentLocation;
ALTER TABLE Matches DROP COLUMN CurrentLatitude;
ALTER TABLE Matches DROP COLUMN CurrentLongitude;
ALTER TABLE Matches DROP COLUMN LastLocationUpdate;
```

---

**Status**: 📝 Plan Complete - Ready for Implementation

