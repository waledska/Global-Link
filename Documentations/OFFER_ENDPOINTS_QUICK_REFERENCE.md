# Offer Endpoints - Quick Reference Card

## 📋 All Endpoints with Status Checks

### 🔵 Create Operations

| Endpoint | Method | Status Check | Status Update |
|----------|--------|--------------|---------------|
| `/api/offer/request/{requestId}` | POST | Request = `Open` | Offer = `Pending` |
| `/api/offer/trip/{tripId}` | POST | Trip = `Open` | Offer = `Pending` |
| `/api/offer/{offerId}/counter-offer` | POST | Request/Trip = `Open`, Offer = `Pending` | CounterOffer = `Pending` |

---

### 🟢 Accept Operations

| Endpoint | Method | Status Check | Status Update |
|----------|--------|--------------|---------------|
| `/api/offer/{offerId}/accept` | POST | Request/Trip = `Open`, Offer = `Pending` | Request/Trip = `InProgress`, Offer = `Accepted`, Others = `Rejected` |
| `/api/offer/counter-offers/{counterOfferId}/accept` | POST | Request/Trip = `Open`, Offer = `Pending`, Counter = `Pending` | Request/Trip = `InProgress`, Offer = `Accepted`, Counter = `Accepted`, Others = `Rejected` |

---

### 🔴 Reject Operations

| Endpoint | Method | Status Check | Status Update |
|----------|--------|--------------|---------------|
| `/api/offer/{offerId}/reject` | POST | Request/Trip = `Open`, Offer = `Pending` | Offer = `Rejected` |
| `/api/offer/counter-offers/{counterOfferId}/reject` | POST | Request/Trip = `Open`, Counter = `Pending` | Counter = `Rejected` |

---

### 🟡 Update/Delete Operations

| Endpoint | Method | Status Check | Status Update |
|----------|--------|--------------|---------------|
| `/api/offer/{offerId}` | PUT | Request/Trip = `Open`, Offer = `Pending` | Offer updated |
| `/api/offer/{offerId}` | DELETE | Request/Trip = `Open`, Offer = `Pending` | Offer deleted |
| `/api/offer/{offerId}/withdraw` | POST | Request/Trip = `Open`, Offer = `Pending` | Offer = `Withdrawn` |

---

### 🔍 Read Operations

| Endpoint | Method | Status Check | Status Update |
|----------|--------|--------------|---------------|
| `/api/offer/{offerId}` | GET | None | None |
| `/api/offer/user` | GET | None | None |
| `/api/offer/request/{requestId}` | GET | None | None |
| `/api/offer/trip/{tripId}` | GET | None | None |
| `/api/offer/{offerId}/counter-offers` | GET | Access check only | None |
| `/api/offer/{offerId}/messages` | GET | Access check only | None |
| `/api/offer/{offerId}/analytics` | GET | None | None |

---

## 🎯 Quick Status Reference

### Request/Trip Status Values
- `Open` - Accepting offers ✅
- `InProgress` - Offer accepted, match created 🔒
- `Completed` - Delivery completed 🏁
- `Cancelled` - Request/Trip cancelled ❌

### Offer Status Values
- `Pending` - Awaiting response ⏳
- `Accepted` - Offer accepted ✅
- `Rejected` - Offer rejected ❌
- `Withdrawn` - Offer withdrawn by creator 🔙
- `Expired` - Offer expired ⏰

### Counter Offer Status Values
- `Pending` - Awaiting response ⏳
- `Accepted` - Counter offer accepted ✅
- `Rejected` - Counter offer rejected ❌

---

## 🔒 Access Control Rules

### Traveler Offers (on Requests)
| Operation | Who Can Do It |
|-----------|---------------|
| Create | Traveler |
| Accept | Buyer (request owner) |
| Reject | Buyer (request owner) |
| Withdraw | Traveler (offer creator) |
| Update | Traveler (offer creator) |
| Delete | Traveler (offer creator) |
| Counter Offer | Traveler OR Buyer |
| Accept Counter | NOT the counter offer creator |
| Reject Counter | NOT the counter offer creator |

### Buyer Offers (on Trips)
| Operation | Who Can Do It |
|-----------|---------------|
| Create | Buyer |
| Accept | Traveler (trip owner) |
| Reject | Traveler (trip owner) |
| Withdraw | Buyer (offer creator) |
| Update | Buyer (offer creator) |
| Delete | Buyer (offer creator) |
| Counter Offer | Buyer OR Traveler |
| Accept Counter | NOT the counter offer creator |
| Reject Counter | NOT the counter offer creator |

---

## ⚠️ Common Error Messages

| Error Message | Cause | Solution |
|---------------|-------|----------|
| "Request is no longer open" | Request status is not `Open` | Ensure request is still open |
| "Trip is no longer open" | Trip status is not `Open` | Ensure trip is still open |
| "Offer is not pending" | Offer status is not `Pending` | Cannot modify non-pending offers |
| "Request already has an accepted offer" | Match already exists for request | Cannot accept multiple offers |
| "Trip already has an accepted offer" | Match already exists for trip | Cannot accept multiple offers |
| "Access denied" | User doesn't have permission | Check user role and ownership |
| "You cannot accept your own counter offer" | User created the counter offer | Only the other party can accept |
| "Counter offer is not pending" | Counter offer status is not `Pending` | Cannot modify non-pending counter offers |

---

## 🔄 Typical Workflows

### Workflow 1: Traveler Offers on Buyer Request
```
1. Buyer creates request → Request status = Open
2. Traveler creates offer → Offer status = Pending
3. Buyer accepts offer → Request = InProgress, Offer = Accepted, Match created
```

### Workflow 2: Buyer Offers on Traveler Trip
```
1. Traveler creates trip → Trip status = Open
2. Buyer creates offer → Offer status = Pending
3. Traveler accepts offer → Trip = InProgress, Offer = Accepted, Match created
```

### Workflow 3: Counter Offer Negotiation
```
1. Party A creates offer → Offer status = Pending
2. Party B creates counter offer → Counter status = Pending
3. Party A accepts counter → Request/Trip = InProgress, Offer = Accepted, Counter = Accepted, Match created
```

### Workflow 4: Offer Rejection
```
1. Party A creates offer → Offer status = Pending
2. Party B rejects offer → Offer status = Rejected
3. Request/Trip remains Open for other offers
```

---

## 📊 Status Transition Matrix

| From Status | To Status | Trigger |
|-------------|-----------|---------|
| `Open` | `InProgress` | Offer/Counter Offer Accepted |
| `Pending` | `Accepted` | Offer/Counter Offer Accepted |
| `Pending` | `Rejected` | Offer/Counter Offer Rejected OR Another Offer Accepted |
| `Pending` | `Withdrawn` | Offer Withdrawn by Creator |

---

## 🎯 Testing Checklist

- [ ] Create traveler offer on open request
- [ ] Create buyer offer on open trip
- [ ] Accept offer and verify status updates
- [ ] Reject offer and verify status updates
- [ ] Withdraw offer and verify status updates
- [ ] Create counter offer on pending offer
- [ ] Accept counter offer and verify status updates
- [ ] Reject counter offer and verify status updates
- [ ] Try to create offer on closed request (should fail)
- [ ] Try to create offer on closed trip (should fail)
- [ ] Try to accept offer on closed request (should fail)
- [ ] Try to accept offer on closed trip (should fail)
- [ ] Verify other offers rejected when one is accepted
- [ ] Verify other counter offers rejected when one is accepted

---

**Last Updated**: November 5, 2025  
**Status**: ✅ Production Ready

