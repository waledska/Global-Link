# Match Status - Quick Reference Card

## 🎯 **Simple Answer to Your Question**

### "Which status should be shown as timeline?"
**Answer**: **Match.Status** (NOT Request.Status or Offer.Status)

### "When to start showing timeline?"
**Answer**: **After payment** (when Match.Status = "Paid")

---

## 📊 **The 8 Status Timeline**

```
1. Paid                    → "Payment completed"
2. ProductReceived         → "The traveler received the product"
3. OnWayToAirport          → "On the way to the airport"
4. BoardedPlane            → "He got on the plane"
5. LandedAtDestination     → "Get off the plane"
6. AtDeliveryLocation      → "At the delivery site"
7. Delivered               → "Package received"
8. Completed               → "Delivery completed"
```

---

## 🔄 **Quick Flow**

```
Payment Success
    ↓
Match.Status = "Paid" ⭐ TIMELINE STARTS HERE
    ↓
Traveler updates status (2-6)
    ↓
OTP Verification
    ↓
Match.Status = "Delivered" → "Completed"
```

---

## 🎨 **Display Example**

### Buyer Sees (Timeline)
```
✅ Payment completed (Nov 5, 10:00 AM)
✅ Traveler received product (Nov 5, 2:00 PM)
✅ On way to airport (Nov 5, 4:00 PM)
🔄 Boarded plane (In progress)
⏳ Landed (Pending)
⏳ At delivery site (Pending)
⏳ Package received (Pending)
```

### Traveler Sees (Action)
```
Current: On way to airport
Next: Click "Boarded Plane"
[Update Status Button]
```

---

## 🚀 **API Endpoints**

### Get Timeline
```http
GET /api/match/{matchId}
→ Returns match with current status
```

### Update Status (Traveler Only)
```http
POST /api/match/{matchId}/update-status
{
  "status": "BoardedPlane"
}
```

---

## ✅ **DO**
- ✅ Show Match.Status as timeline
- ✅ Start timeline after "Paid"
- ✅ Use sequential statuses
- ✅ Show timestamps

## ❌ **DON'T**
- ❌ Show Request.Status
- ❌ Show Offer.Status
- ❌ Show Trip.Status
- ❌ Allow status skipping

---

## 💡 **Key Insight**

**Match = Delivery Tracking**
- Match.Status = Where is my package?
- Request.Status = Request lifecycle (different!)
- Offer.Status = Negotiation (different!)

**Only Match.Status matters for the timeline!**

---

**That's it!** Simple as Amazon tracking. 📦

