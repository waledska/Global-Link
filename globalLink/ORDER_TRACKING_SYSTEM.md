# Order Tracking System

## Overview

The order tracking system provides a comprehensive timeline view of the order journey from offer acceptance to final payment release. Both buyers and travelers can track the order status through various stages.

## Order Status Flow

The order progresses through these stages:

1. **Offer Accepted (Created)** - When an offer is accepted and match is created
2. **Buyer Paid (Paid)** - When the buyer processes payment
3. **Traveler Received Item (ItemReceived)** - Traveler confirms they received the item from buyer
4. **Plane Arrived (PlaneArrived)** - Traveler confirms plane has arrived at destination
5. **Item Delivered (Delivered)** - Item delivered to buyer (OTP verification)
6. **Money Sent to Traveler (Completed)** - Payment automatically transferred to traveler

## Endpoints

### 1. Get Order Tracking

**Endpoint:** `GET /api/Match/{matchId}/tracking`

**Description:** Returns the complete order timeline showing all stages and their completion status. Available to both buyer and traveler.

**Response:**
```json
{
  "matchId": "guid",
  "title": "Product Title or Trip Description",
  "currentStatus": "Paid",
  "agreedPrice": 150.00,
  "buyerName": "John Doe",
  "travelerName": "Jane Smith",
  "fromCountry": "USA",
  "toCountry": "Egypt",
  "timeline": [
    {
      "status": "Created",
      "title": "Offer Accepted",
      "description": "The offer has been accepted and match created",
      "isCompleted": true,
      "isCurrent": false,
      "completedAt": "2024-01-01T10:00:00Z"
    },
    {
      "status": "Paid",
      "title": "Buyer Paid",
      "description": "Payment has been processed and secured in escrow",
      "isCompleted": true,
      "isCurrent": true,
      "completedAt": "2024-01-01T11:00:00Z"
    },
    {
      "status": "ItemReceived",
      "title": "Traveler Received Item",
      "description": "Traveler confirmed they received the item from buyer",
      "isCompleted": false,
      "isCurrent": false,
      "completedAt": null
    },
    {
      "status": "PlaneArrived",
      "title": "Plane Arrived",
      "description": "Traveler's plane has arrived at destination",
      "isCompleted": false,
      "isCurrent": false,
      "completedAt": null
    },
    {
      "status": "Delivered",
      "title": "Item Delivered",
      "description": "Item has been delivered to buyer (OTP verified)",
      "isCompleted": false,
      "isCurrent": false,
      "completedAt": null
    },
    {
      "status": "Completed",
      "title": "Money Sent to Traveler",
      "description": "Payment has been transferred to traveler",
      "isCompleted": false,
      "isCurrent": false,
      "completedAt": null
    }
  ]
}
```

### 2. Confirm Item Received

**Endpoint:** `POST /api/Match/{matchId}/confirm-item-received`

**Description:** Traveler confirms they have received the item from the buyer. Updates status from "Paid" to "ItemReceived".

**Authorization:** Only the traveler can call this endpoint.

**Prerequisites:** 
- Match must be in "Paid" status
- Only traveler can confirm

**Response:**
```json
{
  "message": "Item receipt confirmed successfully"
}
```

### 3. Confirm Plane Arrived

**Endpoint:** `POST /api/Match/{matchId}/confirm-plane-arrived`

**Description:** Traveler confirms the plane has arrived at the destination. Updates status from "ItemReceived" to "PlaneArrived".

**Authorization:** Only the traveler can call this endpoint.

**Prerequisites:**
- Match must be in "ItemReceived" status
- Only traveler can confirm

**Response:**
```json
{
  "message": "Plane arrival confirmed successfully"
}
```

### 4. Generate Delivery OTP

**Endpoint:** `POST /api/Match/{matchId}/generate-receive-otp`

**Description:** Buyer generates an OTP code to be shared with the traveler for delivery confirmation.

**Authorization:** Only the buyer can call this endpoint.

**Prerequisites:**
- Match must be in "PlaneArrived" status
- Only buyer can generate OTP

**Response:**
```json
"123456"  // 6-digit OTP code
```

### 5. Verify Delivery OTP

**Endpoint:** `POST /api/Match/{matchId}/verify-receive-otp`

**Description:** Traveler verifies the OTP received from buyer. This:
- Updates status from "PlaneArrived" to "Delivered"
- Automatically releases escrow payment
- Creates payout for traveler
- Processes payout (sends simulation email)
- Updates status to "Completed"

**Authorization:** Only the traveler can call this endpoint.

**Prerequisites:**
- Match must be in "PlaneArrived" status
- OTP must have been generated
- OTP must not be expired (15 minutes validity)
- Only traveler can verify

**Request Body:**
```json
{
  "otp": "123456"
}
```

**Response:**
```json
{
  "message": "OTP verified successfully. Payment released to traveler."
}
```

## Status Transitions

Each status can only transition to the next valid status:

```
Created → Paid → ItemReceived → PlaneArrived → Delivered → Completed
```

### Status Details

#### 1. Created (Offer Accepted)
- **Triggered by:** Accepting an offer in `OfferController`
- **Timestamp:** `Match.CreatedAt`
- **Actions:** Match is created with initial status

#### 2. Paid (Buyer Paid)
- **Triggered by:** Processing payment in `PaymentService.ProcessPaymentAsync`
- **Timestamp:** `Match.PaidAt`
- **Actions:** 
  - Payment secured in escrow
  - Email sent to buyer confirming payment
  - Chat becomes available

#### 3. ItemReceived (Traveler Received Item)
- **Triggered by:** Traveler calling `/confirm-item-received` endpoint
- **Timestamp:** `Match.ItemReceivedAt`
- **Actions:** Status updated, timeline progresses

#### 4. PlaneArrived (Plane Arrived)
- **Triggered by:** Traveler calling `/confirm-plane-arrived` endpoint
- **Timestamp:** `Match.PlaneArrivedAt`
- **Actions:** Status updated, buyer can now generate OTP

#### 5. Delivered (Item Delivered)
- **Triggered by:** Traveler verifying OTP
- **Timestamp:** `Match.DeliveredAt`
- **Actions:** 
  - OTP verification succeeds
  - Escrow payment released
  - Payout created for traveler

#### 6. Completed (Money Sent to Traveler)
- **Triggered by:** Automatic payout processing after delivery
- **Timestamp:** `Match.CompletedAt`
- **Actions:**
  - Payout processed (simulation)
  - Email sent to traveler confirming payout
  - Order fully completed

## Database Schema Updates

### Match Entity

New timestamp fields added to track each status:

```csharp
public DateTime? PaidAt { get; set; }              // When buyer paid
public DateTime? ItemReceivedAt { get; set; }      // When traveler received item
public DateTime? PlaneArrivedAt { get; set; }      // When plane arrived at destination
public DateTime? DeliveredAt { get; set; }         // When item delivered to buyer
public DateTime? CompletedAt { get; set; }         // When money sent to traveler
```

## Key Features

1. **Transparency:** Both parties can see the exact status of their order
2. **Timeline View:** Visual representation of order progress
3. **Automatic Payout:** Payment is automatically released when delivery is confirmed
4. **Email Notifications:** Both parties receive email confirmations at key stages
5. **Security:** OTP verification ensures secure delivery confirmation
6. **Access Control:** Each action is restricted to the appropriate party

## Use Cases

### For Buyer:
1. Accept an offer
2. Pay for the order (status: Paid)
3. Track when traveler receives item (status: ItemReceived)
4. Track when plane arrives (status: PlaneArrived)
5. Generate OTP when ready to receive item
6. Share OTP with traveler
7. Receive item and traveler verifies OTP (status: Delivered → Completed)

### For Traveler:
1. Create offer and get it accepted
2. Wait for buyer payment (status: Paid)
3. Confirm item receipt from buyer (status: ItemReceived)
4. Travel with item
5. Confirm plane arrival (status: PlaneArrived)
6. Meet buyer and get OTP
7. Verify OTP to complete delivery (status: Delivered → Completed)
8. Receive payment automatically

## Integration Points

### Payment Integration
- `PaymentService.ProcessPaymentAsync` sets `Match.PaidAt`
- Updates status to "Paid"

### Chat Integration
- Chat only available after payment (status: "Paid" or later)

### Email Integration
- Payment confirmation email sent to buyer
- Payout confirmation email sent to traveler

### Offer Acceptance
- `OfferService.AcceptOfferAsync` creates match with "Created" status
- Returns match object with ID for immediate payment

## Notes

- OTP expires after 15 minutes
- Both buyer and traveler can view order tracking
- Payment is simulated for graduation project purposes
- All transitions are recorded with precise timestamps

