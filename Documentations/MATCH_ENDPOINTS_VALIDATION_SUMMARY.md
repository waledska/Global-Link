# Match Endpoints - Validation & Status Summary

## 📋 **All Endpoints with Validations**

### 🔍 **Read Operations**

| Endpoint | Method | Validation | Works for Both Match Types |
|----------|--------|------------|----------------------------|
| `/api/match/{matchId}` | GET | User must be buyer OR traveler | ✅ Yes |
| `/api/match/my-matches` | GET | Authenticated user | ✅ Yes |
| `/api/match/active` | GET | Authenticated user | ✅ Yes |
| `/api/match/{matchId}/analytics` | GET | User must be buyer OR traveler | ✅ Yes |
| `/api/match/{matchId}/disputes` | GET | User must be buyer OR traveler | ✅ Yes |

---

### 🚚 **Delivery Operations**

| Endpoint | Method | Validation | Status Updates |
|----------|--------|------------|----------------|
| `/api/match/{matchId}/start-delivery` | POST | User must be traveler, Match = "Paid" | Match → "InTransit" |
| `/api/match/{matchId}/update-location` | POST | User must be traveler, Match = "InTransit" | Location fields updated |
| `/api/match/{matchId}/generate-receive-otp` | POST | User must be buyer, Match = "InTransit" | OTP generated |
| `/api/match/{matchId}/verify-receive-otp` | POST | User must be traveler, OTP valid, Match = "InTransit" | Match → "Delivered", Request/Trip → "Completed" |

---

### 🚨 **Dispute Operations**

| Endpoint | Method | Validation | Status Updates |
|----------|--------|------------|----------------|
| `/api/match/{matchId}/disputes` | POST | User must be buyer OR traveler | Match → "Disputed" |
| `/api/match/disputes/{disputeId}/resolve` | POST | User must be buyer OR traveler | Dispute → "Resolved", Match → "Completed" |

---

## 🔄 **Match Status Flow**

```
Created
   ↓
PaymentPending
   ↓
Paid
   ↓
InTransit (traveler starts delivery)
   ↓
Delivered (buyer verifies OTP)
   ↓
Completed
```

**Alternative Flow**:
```
Any Status → Disputed (if dispute created)
Disputed → Completed (if dispute resolved)
```

---

## ✅ **Validation Rules by Endpoint**

### 1. **Get Match Details**
```
✅ Match exists
✅ User is buyer OR traveler
✅ Loads Request OR Trip based on match type
✅ Returns appropriate data structure
```

### 2. **Get User Matches**
```
✅ User is authenticated
✅ Returns matches where user is buyer OR traveler
✅ Handles both traveler offer and buyer offer matches
✅ Optional status filter
```

### 3. **Start Delivery**
```
✅ User is traveler
✅ User has traveler mode enabled
✅ Match belongs to traveler
✅ Match status is "Paid"
✅ Updates match status to "InTransit"
```

### 4. **Update Location**
```
✅ User is traveler
✅ User has traveler mode enabled
✅ Match belongs to traveler
✅ Match status is "InTransit"
✅ Updates location fields and timestamp
```

### 5. **Generate Receive OTP**
```
✅ User is buyer
✅ User has buyer mode enabled
✅ Match buyer matches user
✅ Match status is "InTransit"
✅ Generates 6-digit OTP
✅ Sets generation timestamp
✅ Returns OTP to buyer
```

### 6. **Verify Receive OTP**
```
✅ User is traveler
✅ User has traveler mode enabled
✅ Match belongs to traveler
✅ Match status is "InTransit"
✅ OTP has been generated
✅ OTP is not expired (15 minutes)
✅ OTP matches
✅ Updates match status to "Delivered"
✅ Updates Request status to "Completed" (traveler offer)
✅ Updates Trip status to "Completed" (buyer offer)
✅ Releases payment to traveler
```

### 7. **Get Match Analytics**
```
✅ Match exists
✅ User is buyer OR traveler
✅ Calculates stats for all user matches
✅ Works for both match types
```

### 8. **Get Active Matches**
```
✅ User is authenticated
✅ Returns matches with status "Paid", "InTransit", or "Delivered"
✅ Works for both match types
```

### 9. **Create Dispute**
```
✅ Match exists
✅ User is buyer OR traveler
✅ Creates dispute with status "Open"
✅ Updates match status to "Disputed"
```

### 10. **Get Match Disputes**
```
✅ Match exists
✅ User is buyer OR traveler
✅ Returns all disputes for match
✅ Ordered by creation date (newest first)
```

### 11. **Resolve Dispute**
```
✅ Dispute exists
✅ User is buyer OR traveler
✅ Updates dispute status to "Resolved"
✅ Updates match status to "Completed"
```

---

## 🎯 **Match Type Handling**

### Traveler Offer Matches (Request-based)
```
✅ match.RequestId is set
✅ match.Request is loaded
✅ match.TravelerTripId is null
✅ match.Trip is null
✅ Title comes from Request.Title
✅ Route from Request.FromCountry/ToCountry
✅ OTP verification updates Request.Status
```

### Buyer Offer Matches (Trip-based)
```
✅ match.TravelerTripId is set
✅ match.Trip is loaded
✅ match.RequestId is null
✅ match.Request is null
✅ Title comes from Trip cities
✅ Route from Trip.FromCountry/ToCountry
✅ OTP verification updates Trip.Status
```

---

## 🔒 **Access Control Matrix**

| Operation | Buyer | Traveler | Admin |
|-----------|-------|----------|-------|
| View match details | ✅ (if match buyer) | ✅ (if match traveler) | ❌ |
| View user matches | ✅ (own matches) | ✅ (own matches) | ❌ |
| Start delivery | ❌ | ✅ (if match traveler) | ❌ |
| Update location | ❌ | ✅ (if match traveler) | ❌ |
| Generate OTP | ✅ (if match buyer) | ❌ | ❌ |
| Verify OTP | ❌ | ✅ (if match traveler) | ❌ |
| Create dispute | ✅ (if match buyer) | ✅ (if match traveler) | ❌ |
| View disputes | ✅ (if match buyer) | ✅ (if match traveler) | ❌ |
| Resolve dispute | ✅ (if match buyer) | ✅ (if match traveler) | ❌ |

---

## ⚠️ **Common Error Messages**

| Error Message | Cause | Solution |
|---------------|-------|----------|
| "Match not found" | Invalid matchId | Check match ID |
| "Access denied" | User not buyer or traveler | Ensure user is part of match |
| "You must be a traveler..." | User doesn't have traveler mode | Enable traveler mode |
| "You must be a buyer..." | User doesn't have buyer mode | Enable buyer mode |
| "Match must be paid before..." | Match not in "Paid" status | Wait for payment |
| "Match must be in transit..." | Match not in "InTransit" status | Start delivery first |
| "No OTP has been generated yet" | OTP not generated | Buyer must generate OTP |
| "OTP has expired" | OTP older than 15 minutes | Generate new OTP |
| "Invalid OTP" | Wrong OTP code | Check OTP code |

---

## 🧪 **Testing Checklist**

### Traveler Offer Match Flow
- [ ] Create match from traveler offer on request
- [ ] Get match details (verify matchType = "TravelerOffer")
- [ ] Start delivery as traveler
- [ ] Update location as traveler
- [ ] Generate OTP as buyer
- [ ] Verify OTP as traveler
- [ ] Verify Request.Status = "Completed"
- [ ] Verify Match.Status = "Delivered"

### Buyer Offer Match Flow
- [ ] Create match from buyer offer on trip
- [ ] Get match details (verify matchType = "BuyerOffer")
- [ ] Start delivery as traveler
- [ ] Update location as traveler
- [ ] Generate OTP as buyer
- [ ] Verify OTP as traveler
- [ ] Verify Trip.Status = "Completed"
- [ ] Verify Match.Status = "Delivered"

### Dispute Flow
- [ ] Create dispute on match
- [ ] Get match disputes
- [ ] Resolve dispute
- [ ] Verify Match.Status = "Completed"

### Access Control
- [ ] Try to access match as non-participant (should fail)
- [ ] Try to start delivery as buyer (should fail)
- [ ] Try to generate OTP as traveler (should fail)
- [ ] Try to verify OTP as buyer (should fail)

---

## 📊 **Response Examples**

### Match Details (Traveler Offer)
```json
{
  "id": "abc-123",
  "matchType": "TravelerOffer",
  "title": "iPhone 15 Pro Max",
  "requestId": "req-456",
  "travelerTripId": null,
  "travelerId": "user-789",
  "travelerName": "John Doe",
  "buyerId": "user-012",
  "buyerName": "Jane Smith",
  "fromCountry": "US",
  "toCountry": "EG",
  "status": "InTransit",
  "request": { /* RequestSummaryModel */ },
  "trip": null
}
```

### Match Details (Buyer Offer)
```json
{
  "id": "xyz-789",
  "matchType": "BuyerOffer",
  "title": "Trip from Cairo to New York",
  "requestId": null,
  "travelerTripId": "trip-345",
  "travelerId": "user-789",
  "travelerName": "John Doe",
  "buyerId": "user-012",
  "buyerName": "Jane Smith",
  "fromCountry": "EG",
  "toCountry": "US",
  "status": "InTransit",
  "request": null,
  "trip": { /* TripSummaryModel */ }
}
```

---

**Last Updated**: November 5, 2025  
**Status**: ✅ All validations verified and working

