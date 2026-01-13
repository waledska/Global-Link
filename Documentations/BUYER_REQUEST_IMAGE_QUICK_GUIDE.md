# 🖼️ Buyer Request Image - Quick Reference

## 📸 Overview
Buyer requests now support image uploads! Each request can have one image that is displayed across all endpoints.

---

## 🚀 Quick Usage

### 1. **Create Request with Image** (Postman/API)

**Endpoint:** `POST /api/BuyerRequest`  
**Content-Type:** `multipart/form-data`

**Form Data:**
```
title: My Request
fromCountry: Egypt
fromCity: Cairo
toCountry: USA
toCity: New York
description: I need this product
category: Electronics
itemValue: 100
Image: [Select File]
```

**Response:**
```json
{
  "message": "Request created successfully"
}
```

---

### 2. **Update Request Image**

**Endpoint:** `PUT /api/BuyerRequest/{requestId}`  
**Content-Type:** `multipart/form-data`

**Form Data:**
```
title: Updated Request
fromCountry: Egypt
fromCity: Cairo
toCountry: USA
toCity: New York
Image: [Select New File]  ← Replaces old image
```

**Behavior:**
- Old image is automatically deleted
- New image is uploaded and saved

---

### 3. **Get Request Details**

**Endpoint:** `GET /api/BuyerRequest/{requestId}`

**Response:**
```json
{
  "id": "abc-123",
  "buyerId": "user-456",
  "buyerName": "John Doe",
  "title": "My Request",
  "imageUrl": "/images/attachments/request_image_20251111.jpg", ← Image URL
  "fromCountry": "Egypt",
  "toCountry": "USA",
  // ... other fields
}
```

---

### 4. **Get All Requests**

**Endpoint:** `GET /api/BuyerRequest/all`

**Response:**
```json
[
  {
    "id": "abc-123",
    "buyerId": "user-456",
    "buyerName": "John Doe",
    "buyerAvatarUrl": "/images/avatars/user.jpg",
    "buyerRating": 4.5,
    "title": "My Request",
    "imageUrl": "/images/attachments/request_image.jpg", ← Image URL
    "category": "Electronics",
    // ... other fields
  }
]
```

---

### 5. **Delete Request**

**Endpoint:** `DELETE /api/BuyerRequest/{requestId}`

**Behavior:**
- Request is marked as deleted
- Image file is automatically removed from storage ✓

---

## 📝 Important Notes

### Image Storage
- **Location:** `wwwroot/images/attachments/`
- **Format:** Original filename with timestamp
- **Auto-cleanup:** Images are deleted when request is deleted

### File Types Supported
- `.jpg`, `.jpeg`, `.png`, `.gif`, `.bmp`, `.webp`
- `.pdf`, `.doc`, `.docx`, `.txt`

### Optional Field
- Image is **optional** when creating/updating requests
- If no image is provided, `imageUrl` will be `null`

### Image Replacement
- When updating a request with a new image:
  1. Old image is deleted from storage
  2. New image is uploaded
  3. `imageUrl` is updated in database

---

## 🧪 Testing in Postman

### Create Request with Image

1. **Set Method:** POST
2. **URL:** `https://localhost:7101/api/BuyerRequest`
3. **Authorization:** Bearer Token
4. **Body:** Select "form-data"
5. **Add Fields:**
   - `title` (text): "Test Request"
   - `fromCountry` (text): "Egypt"
   - `fromCity` (text): "Cairo"
   - `toCountry` (text): "USA"
   - `toCity` (text): "New York"
   - `Image` (file): Select image file
6. **Click:** Send

### Update Request Image

1. **Set Method:** PUT
2. **URL:** `https://localhost:7101/api/BuyerRequest/{requestId}`
3. **Authorization:** Bearer Token
4. **Body:** Select "form-data"
5. **Add Fields:**
   - All required fields (title, countries, cities)
   - `Image` (file): Select new image file
6. **Click:** Send

### Verify Image in Response

1. **Set Method:** GET
2. **URL:** `https://localhost:7101/api/BuyerRequest/{requestId}`
3. **Authorization:** Bearer Token
4. **Click:** Send
5. **Check Response:** Look for `imageUrl` field

---

## ✅ Affected Endpoints

| Endpoint | Method | Image Support |
|----------|--------|---------------|
| `/api/BuyerRequest` | POST | ✅ Upload |
| `/api/BuyerRequest/{id}` | GET | ✅ Returns URL |
| `/api/BuyerRequest/{id}` | PUT | ✅ Update/Replace |
| `/api/BuyerRequest/{id}` | DELETE | ✅ Auto-delete |
| `/api/BuyerRequest/my-requests` | GET | ✅ Returns URL |
| `/api/BuyerRequest/all` | GET | ✅ Returns URL |

---

## 🎯 Key Features

✅ **Optional Upload** - Image is not required  
✅ **Auto-Cleanup** - Old images deleted automatically  
✅ **Storage Management** - Files stored in organized folder  
✅ **All Endpoints** - Image URL returned everywhere  
✅ **Validation** - File type validation included  
✅ **Update Support** - Easy image replacement  

---

**Status:** ✅ Fully Implemented  
**Last Updated:** November 11, 2025

