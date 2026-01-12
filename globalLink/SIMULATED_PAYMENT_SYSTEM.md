# Simulated Payment System - Graduation Project

## Overview
This is a **simulated payment system** for the Global Link graduation project. No real money is processed, and no payment gateway integration is required. The system simulates the payment flow using email notifications and stores payment method information for demonstration purposes only.

## ⚠️ Important Note
**This is NOT a production-ready payment system**. All payment methods are stored in plain text and are for simulation purposes only. In a real application:
- Never store CVV numbers
- Always tokenize card numbers through a payment gateway (Stripe, PayPal, etc.)
- Use PCI-DSS compliant infrastructure
- Encrypt sensitive payment data

## System Components

### 1. Payment Methods Management

Users can manage their payment methods (credit cards, bank accounts) through the following endpoints:

#### Add Payment Method
**Endpoint:** `POST /api/Payment/payment-methods`

**Request Body:**
```json
{
  "type": "Card",
  "cardholderName": "John Doe",
  "cardNumber": "4111111111111111",
  "expiryMonth": "12",
  "expiryYear": "2025",
  "cvv": "123",
  "cardBrand": "Visa",
  "isDefault": true
}
```

Or for bank account:
```json
{
  "type": "BankAccount",
  "bankName": "Bank of America",
  "accountNumber": "1234567890",
  "accountHolderName": "John Doe",
  "isDefault": false
}
```

#### Get All Payment Methods
**Endpoint:** `GET /api/Payment/payment-methods`

**Response:**
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "type": "Card",
    "cardholderName": "John Doe",
    "lastFourDigits": "1111",
    "cardBrand": "Visa",
    "expiryMonth": "12",
    "expiryYear": "2025",
    "isDefault": true,
    "createdAt": "2025-11-23T12:00:00Z"
  }
]
```

#### Update Payment Method
**Endpoint:** `PUT /api/Payment/payment-methods/{methodId}`

#### Delete Payment Method
**Endpoint:** `DELETE /api/Payment/payment-methods/{methodId}`

#### Set Default Payment Method
**Endpoint:** `POST /api/Payment/payment-methods/{methodId}/set-default`

### 2. Payment Flow

#### Step 1: Buyer Accepts Offer
When a buyer accepts an offer, a match is created:
```
POST /api/Offer/{offerId}/accept
```

Response includes the match ID needed for payment:
```json
{
  "message": "Offer accepted successfully. Match created.",
  "match": {
    "id": "match-id-here",
    "agreedPrice": 150.00,
    ...
  }
}
```

#### Step 2: Create Escrow Transaction
```
POST /api/Payment/escrow
```

```json
{
  "matchId": "match-id-from-step-1",
  "escrow": {
    "agreedPrice": 150.00,
    "paymentMethodId": "payment-method-id",
    "notes": "Optional notes"
  }
}
```

#### Step 3: Process Payment (SIMULATED)
```
POST /api/Payment/escrow/{transactionId}/process
```

```json
{
  "paymentMethodId": "payment-method-id"
}
```

**What Happens:**
1. Transaction status changes from "Pending" to "Paid"
2. Match status changes to "Paid"
3. A simulated payment intent ID is generated
4. **Email sent to buyer:**
   ```
   Subject: Payment Confirmation - Global Link
   
   Dear [Buyer Name],
   
   You have successfully paid $150.00 for [Order Title] on Global Link.
   
   Payment method: your Visa ending in 1111
   Transaction ID: xxx
   
   Your order is now being processed.
   
   Note: This is a simulated payment for educational purposes.
   No real money has been charged.
   ```

### 3. Payout Flow (Traveler Receives Money)

#### When Item is Delivered
After the buyer receives the item and verifies delivery (OTP confirmation), the payment is automatically released to the traveler.

#### Create Payout
```
POST /api/Payment/payout
```

```json
{
  "transactionId": "escrow-transaction-id"
}
```

#### Process Payout (SIMULATED)
```
POST /api/Payment/payout/{payoutId}/process
```

**What Happens:**
1. Payout status changes from "Pending" to "Completed"
2. A simulated transfer ID is generated
3. **Email sent to traveler:**
   ```
   Subject: Payout Received - Global Link
   
   Dear [Traveler Name],
   
   You have received $142.50 in your bank account from Global Link.
   
   Order: [Order Title]
   Transaction ID: xxx
   Transfer ID: xxx
   
   The funds have been transferred to your registered bank account.
   
   Note: This is a simulated payout for educational purposes.
   No real money has been transferred.
   ```

## Database Schema

### PaymentMethod Table
```sql
CREATE TABLE PaymentMethods (
    Id uniqueidentifier PRIMARY KEY,
    UserId nvarchar(450) NOT NULL,
    Type nvarchar(32) NOT NULL,
    
    -- Card fields
    CardholderName nvarchar(100),
    CardNumber nvarchar(20),
    ExpiryMonth nvarchar(2),
    ExpiryYear nvarchar(4),
    CVV nvarchar(4),
    CardBrand nvarchar(32),
    
    -- Bank account fields
    BankName nvarchar(100),
    AccountNumber nvarchar(20),
    AccountHolderName nvarchar(100),
    
    IsDefault bit DEFAULT 0,
    IsDeleted bit DEFAULT 0,
    CreatedAt datetime2 NOT NULL,
    UpdatedAt datetime2,
    
    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id)
)
```

## Complete Payment Workflow Example

### Scenario: Buyer wants to order iPhone from USA to Egypt

1. **Traveler posts trip:**
   - From: USA
   - To: Egypt
   - Capacity: 5kg

2. **Buyer creates request:**
   - Item: iPhone 15 Pro Max
   - Budget: $150

3. **Traveler makes offer:**
   - Price: $150
   - POST `/api/Offer/request/{requestId}`

4. **Buyer accepts offer:**
   - POST `/api/Offer/{offerId}/accept`
   - Gets back `matchId`

5. **Buyer adds payment method (if not exists):**
   - POST `/api/Payment/payment-methods`
   - Saves Visa card details (simulated)

6. **Buyer creates escrow:**
   - POST `/api/Payment/escrow`
   - Money held in escrow

7. **Buyer processes payment:**
   - POST `/api/Payment/escrow/{transactionId}/process`
   - ✅ **Email sent to buyer confirming payment**
   - Match status → "Paid"

8. **Traveler picks up item in USA**
   - Match status → "ProductReceived"

9. **Traveler travels and delivers to Egypt**
   - Buyer verifies with OTP
   - Match status → "Delivered"

10. **Payment automatically released to traveler**
    - Escrow status → "Released"

11. **Traveler requests payout:**
    - POST `/api/Payment/payout`

12. **System processes payout:**
    - POST `/api/Payment/payout/{payoutId}/process`
    - ✅ **Email sent to traveler confirming payout**
    - Payout status → "Completed"

## Platform Fee Calculation

The platform takes a 5% fee from each transaction:
- Buyer pays: $150.00
- Platform fee: $7.50 (5%)
- Traveler receives: $142.50 (95%)

## Email Templates

### Payment Confirmation Email (to Buyer)
- Confirms payment amount
- Shows order details
- Displays payment method used
- Includes disclaimer that it's simulated

### Payout Confirmation Email (to Traveler)
- Confirms payout amount
- Shows order details
- Displays transfer ID
- Includes disclaimer that it's simulated

## Security Notes for Graduation Project

This system is designed for **demonstration purposes only**. Key simplifications:

1. ✅ **What we do:**
   - Store payment methods in database
   - Simulate payment processing
   - Send email notifications
   - Track transaction history
   - Calculate platform fees

2. ❌ **What we DON'T do (intentionally for demo):**
   - Integrate with real payment gateways
   - Process real money
   - Tokenize card numbers
   - Encrypt payment data
   - Comply with PCI-DSS
   - Validate card numbers (Luhn algorithm)
   - Check card expiry dates
   - Verify CVV codes

3. 📝 **For Real Production:**
   - Use Stripe/PayPal/Square
   - Never store CVV
   - Only store tokenized card references
   - Use HTTPS only
   - Implement 3D Secure
   - Add fraud detection
   - Comply with PCI-DSS standards
   - Add webhooks for payment status
   - Implement proper error handling
   - Add transaction logging
   - Implement refund handling

## Testing the System

### Test Card Numbers (for simulation)
Use these for testing:
- Visa: 4111111111111111
- Mastercard: 5555555555554444
- Amex: 378282246310005

### Sample Test Flow
```bash
# 1. Add payment method
curl -X POST https://localhost:7101/api/Payment/payment-methods \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "type": "Card",
    "cardholderName": "Test User",
    "cardNumber": "4111111111111111",
    "expiryMonth": "12",
    "expiryYear": "2025",
    "cvv": "123",
    "cardBrand": "Visa",
    "isDefault": true
  }'

# 2. Create escrow (after accepting offer)
curl -X POST https://localhost:7101/api/Payment/escrow \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "matchId": "your-match-id",
    "escrow": {
      "agreedPrice": 150.00,
      "paymentMethodId": "payment-method-id"
    }
  }'

# 3. Process payment
curl -X POST https://localhost:7101/api/Payment/escrow/{transactionId}/process \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "paymentMethodId": "payment-method-id"
  }'
```

## Migration Applied

**Migration:** `20251123125128_AddPaymentMethodTable`

Adds the `PaymentMethods` table to store simulated payment information.

## Files Modified/Created

1. **New Files:**
   - `DataAndContext/ModelsForProject/PaymentMethod.cs` - Entity model
   - `SIMULATED_PAYMENT_SYSTEM.md` - This documentation

2. **Modified Files:**
   - `DataAndContext/ApplicationDbContext.cs` - Added PaymentMethods DbSet and configuration
   - `Services/PaymentService.cs` - Implemented payment methods and email notifications
   - `vModels/paymentModels.cs` - Updated models for payment methods

3. **Database:**
   - New table: `PaymentMethods`

## Summary

This simulated payment system provides a complete demonstration of payment flow without requiring real payment gateway integration. It's perfect for a graduation project, showing understanding of:
- Payment processing workflows
- Escrow systems
- Email notifications
- Database design for payments
- User payment method management
- Transaction history tracking

The system is intentionally simplified for educational purposes while still demonstrating professional software development practices.

