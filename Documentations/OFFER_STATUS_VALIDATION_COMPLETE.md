# Offer Controller - Status Validation & Updates Complete

## ✅ Overview

All offer operations now properly **check** and **update** the status of Buyer Requests and Traveler Trips to ensure data integrity and business logic compliance.

---

## 📋 Status Checks & Updates by Endpoint

### 1. **Create Offer** ✅

#### POST `/api/offer/request/{requestId}` (Traveler creates offer on request)
**Status Checks**:
- ✅ Request must exist and not be deleted
- ✅ Request must be in `Open` status
- ✅ User must be a traveler

**Status Updates**:
- ❌ None (request stays `Open` until offer is accepted)

**Code Location**: `CreateOfferAsync` (lines 17-58)

---

#### POST `/api/offer/trip/{tripId}` (Buyer creates offer on trip)
**Status Checks**:
- ✅ Trip must exist and not be deleted
- ✅ Trip must be in `Open` status
- ✅ User must be a buyer

**Status Updates**:
- ❌ None (trip stays `Open` until offer is accepted)

**Code Location**: `CreateBuyerOfferAsync` (lines 61-102)

---

### 2. **Accept Offer** ✅

#### POST `/api/offer/{offerId}/accept`

**For Traveler Offers (on Requests)**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Request must be `Open`
- ✅ Request must not have an existing match
- ✅ User must be a buyer (request owner)

**Status Updates**:
- ✅ Offer status → `Accepted`
- ✅ Request status → `InProgress`
- ✅ Other pending offers on same request → `Rejected`
- ✅ Creates Match with status `Created`

**Code Location**: `AcceptOfferAsync` (lines 519-570)

---

**For Buyer Offers (on Trips)**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Trip must be `Open`
- ✅ Trip must not have an existing match
- ✅ User must be a traveler (trip owner)

**Status Updates**:
- ✅ Offer status → `Accepted`
- ✅ Trip status → `InProgress`
- ✅ Other pending offers on same trip → `Rejected`
- ✅ Creates Match with status `Created`

**Code Location**: `AcceptOfferAsync` (lines 574-627)

---

### 3. **Reject Offer** ✅

#### POST `/api/offer/{offerId}/reject`

**For Traveler Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Request must be `Open`
- ✅ User must be a buyer (request owner)

**Status Updates**:
- ✅ Offer status → `Rejected`
- ❌ Request status unchanged (stays `Open`)

**Code Location**: `RejectOfferAsync` (lines 642-667)

---

**For Buyer Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Trip must be `Open`
- ✅ User must be a traveler (trip owner)

**Status Updates**:
- ✅ Offer status → `Rejected`
- ❌ Trip status unchanged (stays `Open`)

**Code Location**: `RejectOfferAsync` (lines 647-673)

---

### 4. **Withdraw Offer** ✅

#### POST `/api/offer/{offerId}/withdraw`

**For Traveler Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Request must be `Open`
- ✅ User must be the traveler who created the offer

**Status Updates**:
- ✅ Offer status → `Withdrawn`
- ❌ Request status unchanged (stays `Open`)

**Code Location**: `WithdrawOfferAsync` (lines 690-703)

---

**For Buyer Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Trip must be `Open`
- ✅ User must be the buyer who created the offer

**Status Updates**:
- ✅ Offer status → `Withdrawn`
- ❌ Trip status unchanged (stays `Open`)

**Code Location**: `WithdrawOfferAsync` (lines 704-724)

---

### 5. **Update Offer** ✅

#### PUT `/api/offer/{offerId}`

**For Traveler Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Request must be `Open`
- ✅ User must be the traveler who created the offer

**Status Updates**:
- ✅ Offer `UpdatedAt` timestamp updated
- ❌ Offer status unchanged (stays `Pending`)
- ❌ Request status unchanged (stays `Open`)

**Code Location**: `UpdateOfferAsync` (lines 425-437)

---

**For Buyer Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Trip must be `Open`
- ✅ User must be the buyer who created the offer

**Status Updates**:
- ✅ Offer `UpdatedAt` timestamp updated
- ❌ Offer status unchanged (stays `Pending`)
- ❌ Trip status unchanged (stays `Open`)

**Code Location**: `UpdateOfferAsync` (lines 438-458)

---

### 6. **Delete Offer** ✅

#### DELETE `/api/offer/{offerId}`

**For Traveler Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Request must be `Open`
- ✅ User must be the traveler who created the offer

**Status Updates**:
- ✅ Offer deleted from database
- ❌ Request status unchanged (stays `Open`)

**Code Location**: `DeleteOfferAsync` (lines 473-485)

---

**For Buyer Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Trip must be `Open`
- ✅ User must be the buyer who created the offer

**Status Updates**:
- ✅ Offer deleted from database
- ❌ Trip status unchanged (stays `Open`)

**Code Location**: `DeleteOfferAsync` (lines 486-501)

---

### 7. **Create Counter Offer** ✅

#### POST `/api/offer/{offerId}/counter-offer`

**For Traveler Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Request must be `Open`
- ✅ User must be traveler OR buyer (request owner)

**Status Updates**:
- ✅ Counter offer created with status `Pending`
- ❌ Offer status unchanged (stays `Pending`)
- ❌ Request status unchanged (stays `Open`)

**Code Location**: `CreateCounterOfferAsync` (lines 738-746)

---

**For Buyer Offers**:

**Status Checks**:
- ✅ Offer must be `Pending`
- ✅ Trip must be `Open`
- ✅ User must be buyer OR traveler (trip owner)

**Status Updates**:
- ✅ Counter offer created with status `Pending`
- ❌ Offer status unchanged (stays `Pending`)
- ❌ Trip status unchanged (stays `Open`)

**Code Location**: `CreateCounterOfferAsync` (lines 747-755)

---

### 8. **Accept Counter Offer** ✅

#### POST `/api/offer/counter-offers/{counterOfferId}/accept`

**For Traveler Offers**:

**Status Checks**:
- ✅ Counter offer must be `Pending`
- ✅ Offer must be `Pending`
- ✅ Request must be `Open`
- ✅ Request must not have an existing match
- ✅ User must NOT be the counter offer creator

**Status Updates**:
- ✅ Counter offer status → `Accepted`
- ✅ Offer status → `Accepted`
- ✅ Offer price updated to counter offer price
- ✅ Request status → `InProgress`
- ✅ Other pending counter offers → `Rejected`
- ✅ Other pending offers on same request → `Rejected`
- ✅ Creates Match with status `Created`

**Code Location**: `AcceptCounterOfferAsync` (lines 815-864)

---

**For Buyer Offers**:

**Status Checks**:
- ✅ Counter offer must be `Pending`
- ✅ Offer must be `Pending`
- ✅ Trip must be `Open`
- ✅ Trip must not have an existing match
- ✅ User must NOT be the counter offer creator

**Status Updates**:
- ✅ Counter offer status → `Accepted`
- ✅ Offer status → `Accepted`
- ✅ Offer price updated to counter offer price
- ✅ Trip status → `InProgress`
- ✅ Other pending counter offers → `Rejected`
- ✅ Other pending offers on same trip → `Rejected`
- ✅ Creates Match with status `Created`

**Code Location**: `AcceptCounterOfferAsync` (lines 865-962)

---

### 9. **Reject Counter Offer** ✅

#### POST `/api/offer/counter-offers/{counterOfferId}/reject`

**For Traveler Offers**:

**Status Checks**:
- ✅ Counter offer must be `Pending`
- ✅ Request must be `Open`
- ✅ User must NOT be the counter offer creator

**Status Updates**:
- ✅ Counter offer status → `Rejected`
- ❌ Offer status unchanged (stays `Pending`)
- ❌ Request status unchanged (stays `Open`)

**Code Location**: `RejectCounterOfferAsync` (lines 997-1006)

---

**For Buyer Offers**:

**Status Checks**:
- ✅ Counter offer must be `Pending`
- ✅ Trip must be `Open`
- ✅ User must NOT be the counter offer creator

**Status Updates**:
- ✅ Counter offer status → `Rejected`
- ❌ Offer status unchanged (stays `Pending`)
- ❌ Trip status unchanged (stays `Open`)

**Code Location**: `RejectCounterOfferAsync` (lines 1007-1030)

---

## 📊 Status Flow Summary

### Buyer Request Status Flow
```
Open → InProgress (when offer/counter offer accepted)
```

### Traveler Trip Status Flow
```
Open → InProgress (when offer/counter offer accepted)
```

### Offer Status Flow
```
Pending → Accepted (when accepted or counter offer accepted)
Pending → Rejected (when rejected or another offer accepted)
Pending → Withdrawn (when withdrawn by creator)
```

### Counter Offer Status Flow
```
Pending → Accepted (when accepted)
Pending → Rejected (when rejected or another counter offer accepted)
```

---

## 🔒 Business Rules Enforced

### 1. **Request/Trip Must Be Open**
- ✅ Cannot create offers on closed requests/trips
- ✅ Cannot update offers if request/trip is closed
- ✅ Cannot delete offers if request/trip is closed
- ✅ Cannot withdraw offers if request/trip is closed
- ✅ Cannot create counter offers if request/trip is closed
- ✅ Cannot accept counter offers if request/trip is closed
- ✅ Cannot reject counter offers if request/trip is closed

### 2. **Offer Must Be Pending**
- ✅ Cannot update non-pending offers
- ✅ Cannot delete non-pending offers
- ✅ Cannot withdraw non-pending offers
- ✅ Cannot accept non-pending offers
- ✅ Cannot reject non-pending offers
- ✅ Cannot create counter offers on non-pending offers

### 3. **One Match Per Request/Trip**
- ✅ Cannot accept offer if request already has a match
- ✅ Cannot accept offer if trip already has a match
- ✅ Cannot accept counter offer if request already has a match
- ✅ Cannot accept counter offer if trip already has a match

### 4. **Automatic Status Updates**
- ✅ Accepting offer updates request/trip to `InProgress`
- ✅ Accepting offer rejects all other pending offers
- ✅ Accepting counter offer updates request/trip to `InProgress`
- ✅ Accepting counter offer rejects all other pending offers and counter offers

---

## ✅ Validation Checklist

- [x] **Create Offer**: Checks request/trip is `Open`
- [x] **Accept Offer**: Checks request/trip is `Open`, updates to `InProgress`
- [x] **Reject Offer**: Checks request/trip is `Open`
- [x] **Withdraw Offer**: Checks request/trip is `Open`
- [x] **Update Offer**: Checks request/trip is `Open`
- [x] **Delete Offer**: Checks request/trip is `Open`
- [x] **Create Counter Offer**: Checks request/trip is `Open`
- [x] **Accept Counter Offer**: Checks request/trip is `Open`, updates to `InProgress`
- [x] **Reject Counter Offer**: Checks request/trip is `Open`

---

## 🎯 Testing Scenarios

### Scenario 1: Try to accept offer on closed request
```http
# Close request first
PUT /api/buyerrequest/{requestId}/cancel

# Try to accept offer
POST /api/offer/{offerId}/accept
```
**Expected**: 400 Bad Request - "Request is no longer open"

### Scenario 2: Try to create counter offer on closed trip
```http
# Close trip first
PUT /api/travelertrip/{tripId}/close

# Try to create counter offer
POST /api/offer/{offerId}/counter-offer
```
**Expected**: 400 Bad Request - "Trip is no longer open for counter offers"

### Scenario 3: Accept offer and verify status updates
```http
# Accept offer
POST /api/offer/{offerId}/accept

# Verify request status
GET /api/buyerrequest/{requestId}
```
**Expected**: Request status is `InProgress`

### Scenario 4: Accept offer and verify other offers rejected
```http
# Create multiple offers
POST /api/offer/request/{requestId} (offer 1)
POST /api/offer/request/{requestId} (offer 2)

# Accept first offer
POST /api/offer/{offer1Id}/accept

# Check second offer
GET /api/offer/{offer2Id}
```
**Expected**: Offer 2 status is `Rejected`

---

## 📝 Summary

**All 9 offer operations** now properly:
1. ✅ **Check** that Request/Trip is in `Open` status before allowing operations
2. ✅ **Update** Request/Trip status to `InProgress` when offers are accepted
3. ✅ **Reject** other pending offers when one is accepted
4. ✅ **Enforce** business rules consistently across both offer types

**Status**: ✅ **COMPLETE - ALL VALIDATIONS IN PLACE**

---

**Updated By**: AI Assistant  
**Date**: November 5, 2025  
**Status**: ✅ **PRODUCTION READY**
