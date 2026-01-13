# Match Status Timeline - User Display Explanation

## ❓ **Your Questions Answered**

### Q1: "Which states should be shown for the user as a timeline?"
**Answer**: The **Match statuses** should be shown as a timeline (like Amazon tracking).

### Q2: "Is it for the buyer request states or offer states?"
**Answer**: It's for the **Match states**, NOT request or offer states. The timeline tracks the delivery progress after payment.

### Q3: "When should the timeline start?"
**Answer**: The timeline should **start showing after payment** (when Match.Status = "Paid").

---

## 🎯 **Timeline Display Logic**

### For BUYER (Timeline View)
The buyer sees the **Match status timeline** showing delivery progress:

```
📦 Your Order Tracking

✅ Payment completed
   Nov 5, 2025 10:00 AM
   
✅ The traveler received the product
   Nov 5, 2025 2:00 PM
   
✅ On the way to the airport
   Nov 5, 2025 4:00 PM
   
🔄 He got on the plane
   In progress...
   
⏳ Get off the plane
   Pending
   
⏳ At the delivery site
   Pending
   
⏳ Package received
   Pending
```

**What to display**:
- ✅ = Completed status (with timestamp from Match.UpdatedAt)
- 🔄 = Current status (in progress)
- ⏳ = Future status (pending)

---

### For TRAVELER (Action View)
The traveler sees the **current status and next action**:

```
📦 Delivery Status

Current Status: On the way to the airport
Updated: Nov 5, 2025 4:00 PM

Next Action: Click "Boarded Plane" when you board the plane

[Button: Update to "Boarded Plane"]
```

---

## 📊 **Status Mapping**

### Match Status → Display Text

| Match.Status | Display Text for Buyer | Who Updates |
|--------------|------------------------|-------------|
| `Paid` | "Payment completed" | System (after payment) |
| `ProductReceived` | "The traveler received the product" | Traveler |
| `OnWayToAirport` | "On the way to the airport" | Traveler |
| `BoardedPlane` | "He got on the plane" | Traveler |
| `LandedAtDestination` | "Get off the plane" | Traveler |
| `AtDeliveryLocation` | "At the delivery site" | Traveler |
| `Delivered` | "Package received" | System (after OTP) |
| `Completed` | "Delivery completed" | System (after payment release) |

---

## 🔍 **What NOT to Show**

### ❌ Don't Show Request Status
```
❌ Request.Status (Open, InProgress, Completed, Cancelled)
   → This is for the request lifecycle, NOT delivery tracking
```

### ❌ Don't Show Offer Status
```
❌ Offer.Status (Pending, Accepted, Rejected, Withdrawn)
   → This is for offer negotiation, NOT delivery tracking
```

### ❌ Don't Show Trip Status
```
❌ Trip.Status (Open, InProgress, Completed, Cancelled)
   → This is for the trip lifecycle, NOT delivery tracking
```

---

## ✅ **What TO Show**

### ✅ Show Match Status Timeline
```
✅ Match.Status → This is the ONLY status for delivery tracking
   (Paid → ProductReceived → OnWayToAirport → ... → Completed)
```

---

## 🎨 **Frontend Implementation Guide**

### Get Match Details
```http
GET /api/match/{matchId}
Authorization: Bearer {token}
```

**Response**:
```json
{
  "id": "abc-123",
  "status": "OnWayToAirport",
  "createdAt": "2025-11-05T10:00:00Z",
  "updatedAt": "2025-11-05T16:00:00Z",
  // ... other fields
}
```

### Display Timeline
```javascript
// Get all possible statuses in order
const statuses = [
  { code: "Paid", text: "Payment completed" },
  { code: "ProductReceived", text: "The traveler received the product" },
  { code: "OnWayToAirport", text: "On the way to the airport" },
  { code: "BoardedPlane", text: "He got on the plane" },
  { code: "LandedAtDestination", text: "Get off the plane" },
  { code: "AtDeliveryLocation", text: "At the delivery site" },
  { code: "Delivered", text: "Package received" },
  { code: "Completed", text: "Delivery completed" }
];

// Current match status from API
const currentStatus = match.status; // e.g., "OnWayToAirport"

// Find current status index
const currentIndex = statuses.findIndex(s => s.code === currentStatus);

// Display timeline
statuses.forEach((status, index) => {
  if (index < currentIndex) {
    // Completed status
    displayStatus(status, "completed", match.updatedAt);
  } else if (index === currentIndex) {
    // Current status
    displayStatus(status, "in-progress", match.updatedAt);
  } else {
    // Future status
    displayStatus(status, "pending", null);
  }
});
```

---

## 📱 **Mobile App Display**

### Timeline Component
```
┌─────────────────────────────────────┐
│  📦 Delivery Tracking               │
├─────────────────────────────────────┤
│  ✅ Payment completed               │
│     Nov 5, 10:00 AM                 │
│     │                               │
│  ✅ Traveler received product       │
│     Nov 5, 2:00 PM                  │
│     │                               │
│  ✅ On the way to airport           │
│     Nov 5, 4:00 PM                  │
│     │                               │
│  🔄 Boarded the plane               │
│     In progress...                  │
│     │                               │
│  ⏳ Landed at destination           │
│     Pending                         │
│     │                               │
│  ⏳ At delivery site                │
│     Pending                         │
│     │                               │
│  ⏳ Package received                │
│     Pending                         │
└─────────────────────────────────────┘
```

---

## 🔄 **Status Update Flow**

### 1. After Payment (System)
```
Match.Status = "Paid"
→ Timeline starts showing to buyer
```

### 2. Traveler Updates (Manual)
```
POST /api/match/{matchId}/update-status
{"status": "ProductReceived"}

→ Match.Status = "ProductReceived"
→ Timeline updates for buyer
```

### 3. OTP Verification (System)
```
POST /api/match/{matchId}/verify-receive-otp
{"otp": "123456"}

→ Match.Status = "Delivered" → "Completed"
→ Timeline shows final status
```

---

## 💡 **Key Points**

1. **Only Match.Status matters for timeline**
   - Don't mix with Request.Status or Offer.Status
   - Match.Status is the single source of truth

2. **Timeline starts after payment**
   - Before payment: Don't show timeline
   - After payment: Show all statuses with current progress

3. **Use Match.UpdatedAt for timestamps**
   - Each status update changes Match.UpdatedAt
   - Display this timestamp for completed statuses

4. **Sequential progression**
   - Statuses must be updated in order
   - Cannot skip statuses
   - Cannot go backwards

5. **Different views for different users**
   - Buyer: Timeline view (read-only)
   - Traveler: Action view (can update status)

---

## 🎯 **Summary**

### What to Show in Timeline
```
✅ Match.Status progression
✅ Display text from MatchStatusHelper.GetStatusDisplayText()
✅ Timestamps from Match.UpdatedAt
✅ Visual indicators (✅ 🔄 ⏳)
```

### What NOT to Show
```
❌ Request.Status
❌ Offer.Status
❌ Trip.Status
❌ Location coordinates
❌ Manual location updates
```

### When to Show
```
✅ After Match.Status = "Paid"
✅ Until Match.Status = "Completed"
```

---

**This is the Amazon-style tracking you requested!** 🎉

The timeline shows **Match delivery progress** using predefined statuses, making it simple and familiar for users.

