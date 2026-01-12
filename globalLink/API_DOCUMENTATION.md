# GlobalLink API Documentation

## Overview
This document outlines the backend services and APIs created for the GlobalLink peer-to-peer delivery platform. The system allows users to switch between buyer and traveler modes, create requests, manage trips, handle offers, and process deliveries.

## Architecture

### Services Created
1. **UserProfileService** - Manages user profiles, mode switching, addresses, languages, and identity documents
2. **BuyerRequestService** - Handles buyer requests, CRUD operations, and request management
3. **TravelerTripService** - Manages traveler trips, capacity tracking, and trip analytics
4. **OfferService** - Handles offers, counter-offers, and negotiations

### Controllers Created
1. **UserProfileController** - User profile management APIs
2. **BuyerRequestController** - Buyer request management APIs
3. **TravelerTripController** - Traveler trip management APIs
4. **OfferController** - Offer and negotiation APIs

## API Endpoints

### User Profile APIs
- `GET /api/userprofile/profile` - Get user profile
- `PUT /api/userprofile/profile` - Update user profile
- `PUT /api/userprofile/avatar` - Update user avatar
- `POST /api/userprofile/switch-to-buyer` - Switch to buyer mode
- `POST /api/userprofile/switch-to-traveler` - Switch to traveler mode
- `GET /api/userprofile/current-mode` - Get current mode
- `POST /api/userprofile/addresses` - Add address
- `GET /api/userprofile/addresses` - Get user addresses
- `PUT /api/userprofile/addresses/{id}` - Update address
- `DELETE /api/userprofile/addresses/{id}` - Delete address
- `POST /api/userprofile/addresses/{id}/set-default` - Set default address
- `POST /api/userprofile/languages` - Add language
- `GET /api/userprofile/languages` - Get user languages
- `PUT /api/userprofile/languages/{id}` - Update language
- `DELETE /api/userprofile/languages/{id}` - Delete language
- `POST /api/userprofile/identity-documents` - Add identity document
- `GET /api/userprofile/identity-documents` - Get identity documents
- `PUT /api/userprofile/identity-documents/{id}` - Update identity document
- `DELETE /api/userprofile/identity-documents/{id}` - Delete identity document
- `GET /api/userprofile/stats` - Get user statistics
- `GET /api/userprofile/ratings` - Get user ratings

### Buyer Request APIs
- `POST /api/buyerrequest` - Create request
- `GET /api/buyerrequest/{id}` - Get request details
- `GET /api/buyerrequest/my-requests` - Get user requests
- `PUT /api/buyerrequest/{id}` - Update request
- `DELETE /api/buyerrequest/{id}` - Delete request
- `POST /api/buyerrequest/{id}/cancel` - Cancel request
- `POST /api/buyerrequest/{id}/complete` - Complete request
- `POST /api/buyerrequest/search` - Search requests
- `GET /api/buyerrequest/recommended` - Get recommended requests
- `POST /api/buyerrequest/{id}/attachments` - Add attachment
- `GET /api/buyerrequest/{id}/attachments` - Get attachments
- `DELETE /api/buyerrequest/{id}/attachments/{attachmentId}` - Delete attachment
- `POST /api/buyerrequest/{id}/packages` - Add package
- `GET /api/buyerrequest/{id}/packages` - Get packages
- `PUT /api/buyerrequest/{id}/packages/{packageId}` - Update package
- `DELETE /api/buyerrequest/{id}/packages/{packageId}` - Delete package
- `GET /api/buyerrequest/{id}/analytics` - Get request analytics

### Traveler Trip APIs
- `POST /api/travelertrip` - Create trip
- `GET /api/travelertrip/{id}` - Get trip details
- `GET /api/travelertrip/my-trips` - Get user trips
- `PUT /api/travelertrip/{id}` - Update trip
- `DELETE /api/travelertrip/{id}` - Delete trip
- `POST /api/travelertrip/{id}/start` - Start trip
- `POST /api/travelertrip/{id}/complete` - Complete trip
- `POST /api/travelertrip/{id}/cancel` - Cancel trip
- `POST /api/travelertrip/search` - Search trips
- `GET /api/travelertrip/available` - Get available trips
- `PUT /api/travelertrip/{id}/capacity` - Update trip capacity
- `GET /api/travelertrip/{id}/capacity` - Get trip capacity
- `GET /api/travelertrip/{id}/analytics` - Get trip analytics
- `GET /api/travelertrip/earnings` - Get trip earnings
- `GET /api/travelertrip/{id}/recommended-requests` - Get recommended requests

### Offer APIs
- `POST /api/offer` - Create offer
- `GET /api/offer/{id}` - Get offer details
- `GET /api/offer/my-offers` - Get user offers
- `GET /api/offer/request/{requestId}` - Get request offers
- `PUT /api/offer/{id}` - Update offer
- `DELETE /api/offer/{id}` - Delete offer
- `POST /api/offer/{id}/accept` - Accept offer
- `POST /api/offer/{id}/reject` - Reject offer
- `POST /api/offer/{id}/withdraw` - Withdraw offer
- `POST /api/offer/{id}/counter-offer` - Create counter offer
- `GET /api/offer/{id}/counter-offers` - Get counter offers
- `POST /api/offer/counter-offers/{id}/accept` - Accept counter offer
- `POST /api/offer/counter-offers/{id}/reject` - Reject counter offer
- `GET /api/offer/{id}/analytics` - Get offer analytics
- `GET /api/offer/recommended` - Get recommended offers
- `POST /api/offer/{id}/messages` - Send offer message
- `GET /api/offer/{id}/messages` - Get offer messages

## Key Features Implemented

### User Management
- Single account with dual buyer/traveler capabilities
- Profile management with avatar support
- Address management with default address support
- Language preferences
- Identity document management
- User statistics and ratings

### Request Management
- Create detailed requests with packages and attachments
- Search and filter requests by various criteria
- Request status management (Open, InProgress, Completed, Cancelled)
- Analytics for request performance
- Support for fragile items and battery types

### Trip Management
- Create trips with capacity limits
- Package acceptance limits (weight, dimensions)
- Receive address and time windows
- Trip status management (Open, InProgress, Completed, Cancelled)
- Capacity tracking and analytics
- Earnings tracking by month/year

### Offer System
- Create offers for requests
- Counter-offer negotiations
- Offer status management (Pending, Accepted, Rejected, Withdrawn)
- Real-time messaging between buyers and travelers
- Offer analytics and recommendations

## Database Models

### Core Models
- **ApplicationUser** - Extended Identity user with buyer/traveler capabilities
- **BuyerRequest** - Buyer requests with packages and attachments
- **TravelerTrip** - Traveler trips with capacity management
- **Offer** - Offers with counter-offer support
- **Match** - Matches between buyers and travelers
- **Package** - Detailed package information
- **UserAddress** - User addresses
- **UserLanguage** - User language preferences
- **UserIdentityDoc** - Identity documents
- **OfferMessage** - Real-time messaging
- **OfferCounter** - Counter offers

### Supporting Models
- **RequestAttachment** - Request file attachments
- **DeliveryEvent** - Delivery tracking events
- **EscrowTransaction** - Payment processing
- **Payout** - Traveler earnings
- **Rating** - User ratings and reviews
- **Notification** - User notifications
- **Conversation** - Chat conversations
- **Message** - Chat messages
- **Dispute** - Dispute management
- **AuditLog** - System audit trail

## Security Features

### JWT Authentication
- All APIs protected with JWT authentication
- Token-based user identification
- Role-based access control
- Token blacklisting for logout

### Authorization
- User can only access their own data
- Buyers can only manage their requests
- Travelers can only manage their trips
- Proper access control for offers and matches

## Workflow

### Buyer Workflow
1. User registers and switches to buyer mode
2. Creates request with packages and attachments
3. Receives offers from travelers
4. Negotiates through counter-offers
5. Accepts offer and creates match
6. Processes payment through escrow
7. Tracks delivery and confirms receipt
8. Rates traveler

### Traveler Workflow
1. User enables traveler mode
2. Creates trip with capacity and limits
3. Browses available requests
4. Makes offers on matching requests
5. Negotiates through counter-offers
6. Gets offer accepted and creates match
7. Receives payment through escrow
8. Delivers package and confirms delivery
9. Receives payout and gets rated

## AI Integration Points

### Planned AI Features
1. **Identity Verification** - AI model to verify user photos against ID documents
2. **Document Processing** - AI to extract data from ID documents
3. **Chat Moderation** - AI to prevent contact info sharing before payment
4. **Recommendations** - AI to suggest best traveler-buyer matches

### Integration Strategy
- AI services will be called through dedicated service interfaces
- Image processing for identity verification
- Text analysis for chat moderation
- Machine learning for recommendation engine

## Next Steps

### Remaining Services to Implement
1. **MatchService** - Match management and delivery tracking
2. **ChatService** - SignalR real-time messaging
3. **NotificationService** - User notifications
4. **RatingService** - Rating and review system
5. **PaymentService** - Escrow and payout processing
6. **AIIntegrationService** - AI module integration

### Additional Features
- Real-time notifications
- Advanced search and filtering
- Payment processing integration
- Mobile app support
- Admin dashboard
- Analytics and reporting

## Configuration

### Required App Settings
```json
{
  "ConnectionStrings": {
    "defaultConnection": "your-connection-string"
  },
  "JWT": {
    "Key": "your-jwt-key",
    "Issuer": "GlobalLink",
    "Audience": "GlobalLink-Users",
    "DurationInDays": 7
  },
  "usedDataForEmailSender": {
    "Email": "your-email",
    "Password": "your-password"
  }
}
```

### Database Migration
Run the following command to create/update the database:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Testing

### API Testing
- Use Swagger UI for API testing
- All endpoints require JWT authentication
- Test with different user roles (buyer/traveler)
- Verify proper access control

### Database Testing
- Verify all relationships are properly configured
- Test soft delete functionality
- Validate data constraints
- Test performance with large datasets

This implementation provides a solid foundation for the GlobalLink platform with comprehensive user management, request handling, trip management, and offer negotiation capabilities.
