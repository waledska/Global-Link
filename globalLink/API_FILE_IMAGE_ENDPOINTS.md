# File & Image Storage API - Frontend Documentation

## Quick Reference
All endpoints require Authorization: Bearer {token} header except registration.

---

## UPLOAD ENDPOINTS

### 1. Register Traveler
POST /api/Auth/register-traveler
Content-Type: multipart/form-data

Request:
- Email: string
- Password: string
- ConfirmPassword: string
- FirstName: string
- LastName: string
- Country: string
- City: string
- PhoneNumber: string
- OtpForEmailConfirmation: string
- IdentityCardImage: file (required)
- PassportImage: file (required)
- UserPhoto: file (required)

Response:
{
  "isSuccess": true,
  "message": "Traveler registration successful",
  "token": "jwt_token",
  "user": {
    "avatarUrl": "https://domain.com/Images/guid.jpg"
  }
}

---

### 2. Switch to Traveler Mode
POST /api/Auth/switch-to-traveler
Auth: Required

Request: multipart/form-data
- IdentityCardImage: file (required)
- PassportImage: file (required)
- UserPhoto: file (required)

Response:
{
  "message": "Switched to traveler mode successfully",
  "newMode": "Traveler"
}

---

### 3. Update Avatar
PUT /api/UserProfile/avatar
Auth: Required

Request: multipart/form-data
- Avatar: file

Response:
{
  "message": "Avatar updated successfully"
}

---

### 4. Update Profile
PUT /api/Auth/profile
Auth: Required

Request: multipart/form-data
- FirstName: string
- LastName: string
- Avatar: file (optional)

Response:
{
  "message": "Profile updated successfully"
}

---

### 5. Add Identity Document
POST /api/UserProfile/identity-documents
Auth: Required

Request: multipart/form-data
- DocumentType: string
- DocumentNumber: string
- FrontImage: file (required)
- BackImage: file (optional)

Response:
{
  "message": "Identity document added successfully"
}

---

### 6. Update Identity Document
PUT /api/UserProfile/identity-documents/{docId}
Auth: Required

Request: multipart/form-data
- DocumentType: string
- FrontImage: file (optional)
- BackImage: file (optional)
- UserPhoto: file (required if IdentityCard)

Response:
{
  "message": "Identity document updated successfully"
}

---

### 7. Create Buyer Request
POST /api/BuyerRequest
Auth: Required

Request: multipart/form-data
- Title: string
- Description: string
- Category: string
- FromCountry: string
- FromCity: string
- ToCountry: string
- ToCity: string
- TargetArrivalDate: string (ISO date)
- BudgetMax: number
- Image: file (optional)

Response:
{
  "message": "Request created successfully"
}

---

### 8. Update Buyer Request
PUT /api/BuyerRequest/{requestId}
Auth: Required

Request: multipart/form-data
- Title: string
- Image: file (optional, replaces existing)

Response:
{
  "message": "Request updated successfully"
}

---

### 9. Add Attachment
POST /api/BuyerRequest/{requestId}/attachments
Auth: Required

Request: multipart/form-data
- File: file (image, PDF, document, max 10MB, no videos)

Response:
{
  "message": "Attachment added successfully"
}

---

## RETRIEVE ENDPOINTS (Return URLs)

### 1. Get User Profile
GET /api/Auth/profile
Auth: Required

Response:
{
  "id": "user-id",
  "firstName": "John",
  "lastName": "Doe",
  "avatarUrl": "https://domain.com/Images/guid.jpg",
  "identityDocs": [
    {
      "id": "doc-id",
      "frontImageUrl": "https://domain.com/Images/guid.jpg",
      "backImageUrl": "https://domain.com/Images/guid.jpg"
    }
  ]
}

---

### 2. Get Identity Documents
GET /api/UserProfile/identity-documents
Auth: Required

Response:
[
  {
    "id": "doc-id",
    "documentType": "Passport",
    "frontImageUrl": "https://domain.com/Images/guid.jpg",
    "backImageUrl": "https://domain.com/Images/guid.jpg"
  }
]

---

### 3. Get Request Details
GET /api/BuyerRequest/{requestId}
Auth: Required

Response:
{
  "id": "request-id",
  "imageUrl": "https://domain.com/Attachments/guid.jpg",
  "photos": [
    {
      "id": "main",
      "fileUrl": "https://domain.com/Attachments/guid.jpg"
    }
  ],
  "attachments": [
    {
      "id": "attachment-id",
      "fileName": "document.pdf",
      "fileUrl": "https://domain.com/Attachments/guid.pdf"
    }
  ]
}

---

### 4. Get Attachments
GET /api/BuyerRequest/{requestId}/attachments
Auth: Required

Response:
[
  {
    "id": "attachment-id",
    "fileName": "document.pdf",
    "fileUrl": "https://domain.com/Attachments/guid.pdf"
  }
]

---

## FILE SPECS

Images:
- Formats: .jpg, .jpeg, .png, .gif
- Max: 10 MB
- Storage: /Images/
- Returns: https://domain.com/Images/{guid}.jpg

Attachments:
- Formats: Images, PDFs, Documents
- Max: 10 MB
- Storage: /Attachments/
- Returns: https://domain.com/Attachments/{guid}.pdf
- Blocked: Videos (.mp4, .avi, etc.)

---

## URL FORMAT

All URLs in responses are full URLs:
- https://your-domain.com/Images/{filename}
- https://your-domain.com/Attachments/{filename}

---

## NOTES

- Use multipart/form-data for uploads
- Files get unique GUID names automatically
- Old files deleted when updating
- CORS enabled
