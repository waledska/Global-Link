# Buyer Request Validation & File Upload Implementation

## Summary of Changes

This document outlines all the changes made to implement:
1. **Field validation** for BuyerRequest creation (required fields, min/max length, value ranges)
2. **File upload support** for attachments (instead of just URLs)
3. **Database schema updates** for country fields

---

## 1. Database Schema Changes

### Migration: `IncreaseCountryFieldLength`
- **File**: `Migrations/20251018192200_IncreaseCountryFieldLength.cs`
- **Changes**:
  - Increased `FromCountry` and `ToCountry` fields from 2 characters to 100 characters
  - Applied to both `BuyerRequests` and `TravelerTrips` tables
  - Allows full country names like "United States", "Egypt" instead of just "US", "EG"

### Migration: `FixPackageForeignKey`
- **File**: `Migrations/20251018192542_FixPackageForeignKey.cs`
- **Changes**:
  - Removed problematic `RequestId1` shadow property from `Packages` table
  - Fixed foreign key relationship between `Packages` and `BuyerRequests`

### Migration: `testttt`
- **File**: `Migrations/20251018184259_testttt.cs`
- **Changes**:
  - Removed duplicate `BuyerId1` foreign key from `BuyerRequests` table

---

## 2. Validation Implementation

### Updated Model: `CreateRequestModel`
**File**: `vModels/buyerRequestModels.cs`

#### Added Validation Attributes:

| Field | Validation Rules |
|-------|-----------------|
| `Title` | Required, Min 3 chars, Max 150 chars |
| `Description` | Required, Min 10 chars |
| `Category` | Required |
| `ItemValue` | Required, Must be > 0 |
| `FromCountry` | Required, Min 2 chars |
| `FromCity` | Required, Min 2 chars |
| `ToCountry` | Required, Min 2 chars |
| `ToCity` | Required, Min 2 chars |

#### Package Validation:

| Field | Validation Rules |
|-------|-----------------|
| `Title` | Required |
| `Quantity` | Min 1 |
| `WeightKg` | Required, > 0 |
| `LengthCm` | Required, > 0 |
| `WidthCm` | Required, > 0 |
| `HeightCm` | Required, > 0 |
| `DeclaredValue` | Required, > 0 |
| `Category` | Required |

---

## 3. File Upload Implementation

### Controller Changes: `BuyerRequestController.cs`

#### Create Request Endpoint
```csharp
[HttpPost]
[Consumes("multipart/form-data")]
public async Task<IActionResult> CreateRequest([FromForm] CreateRequestModel model)
```

**Changes:**
- Changed from `[FromBody]` to `[FromForm]`
- Added `[Consumes("multipart/form-data")]` attribute
- Added validation error handling
- Returns detailed validation errors if model state is invalid

#### Add Attachment Endpoint
```csharp
[HttpPost("{requestId}/attachments")]
[Consumes("multipart/form-data")]
public async Task<IActionResult> AddAttachment(string requestId, [FromForm] IFormFile file)
```

**Changes:**
- Now accepts `IFormFile` instead of `AddAttachmentModel`
- Validates that file is not null or empty
- File is stored on server and URL is saved to database

### Service Changes: `BuyerRequestService.cs`

**Added dependency:**
```csharp
private readonly ITransferPhotosToPathWithStoreService _fileService;
```

**File handling in `CreateRequestAsync`:**
1. Uploads files using `_fileService.GetPhotoPathAsync(file)`
2. Stores file metadata (filename, URL, type, size) in database
3. Supports multiple file attachments

**Package handling:**
- Packages are sent as JSON string in `PackagesJson` field
- Parsed and validated on the server side
- Supports complex nested package data

---

## 4. How to Use the New API

### Example: Create Buyer Request with File Upload

**Endpoint**: `POST /api/BuyerRequest`  
**Content-Type**: `multipart/form-data`

#### Using cURL:

```bash
curl -X 'POST' \
  'https://localhost:7101/api/BuyerRequest' \
  -H 'accept: */*' \
  -H 'Authorization: Bearer YOUR_TOKEN_HERE' \
  -F 'title=iPhone 15 Pro' \
  -F 'description=Need iPhone 15 Pro delivered from USA to Egypt' \
  -F 'category=Electronics' \
  -F 'itemValue=1200' \
  -F 'fromCountry=United States' \
  -F 'fromCity=New York' \
  -F 'toCountry=Egypt' \
  -F 'toCity=Cairo' \
  -F 'targetArrivalDate=2025-10-18T18:19:02.126Z' \
  -F 'budgetMax=150' \
  -F 'urgency=Normal' \
  -F 'totalPackages=1' \
  -F 'estimatedTotalWeightKg=0.5' \
  -F 'isFragile=true' \
  -F 'batteryType=Li-ion' \
  -F 'attachmentFiles=@/path/to/file1.jpg' \
  -F 'attachmentFiles=@/path/to/file2.pdf' \
  -F 'packagesJson=[{"title":"iPhone 15 Pro","description":"Black 256GB","quantity":1,"weightKg":0.5,"lengthCm":15,"widthCm":8,"heightCm":2,"declaredValue":1200,"category":"Electronics","batteryType":"Li-ion"}]'
```

#### Using Postman:

1. Select **POST** method
2. Enter URL: `https://localhost:7101/api/BuyerRequest`
3. Go to **Headers**, add: `Authorization: Bearer YOUR_TOKEN`
4. Go to **Body**, select **form-data**
5. Add the following keys:

| Key | Type | Value |
|-----|------|-------|
| title | text | iPhone 15 Pro |
| description | text | Need iPhone delivered |
| category | text | Electronics |
| itemValue | text | 1200 |
| fromCountry | text | United States |
| fromCity | text | New York |
| toCountry | text | Egypt |
| toCity | text | Cairo |
| attachmentFiles | file | (select file) |
| attachmentFiles | file | (select another file) |
| packagesJson | text | `[{"title":"iPhone 15 Pro",...}]` |

### Example: Add Attachment to Existing Request

**Endpoint**: `POST /api/BuyerRequest/{requestId}/attachments`  
**Content-Type**: `multipart/form-data`

```bash
curl -X 'POST' \
  'https://localhost:7101/api/BuyerRequest/YOUR_REQUEST_ID/attachments' \
  -H 'accept: */*' \
  -H 'Authorization: Bearer YOUR_TOKEN_HERE' \
  -F 'file=@/path/to/attachment.jpg'
```

---

## 5. Validation Error Responses

When validation fails, the API returns a structured error response:

```json
{
  "message": "Validation failed",
  "errors": [
    "Title is required",
    "From country must be at least 2 characters",
    "Item value must be greater than 0"
  ]
}
```

---

## 6. Files Modified

### Models
- ✅ `vModels/buyerRequestModels.cs` - Added validation attributes, changed to support file uploads

### Controllers
- ✅ `Controllers/BuyerRequestController.cs` - Updated to handle multipart/form-data, added validation

### Services
- ✅ `Services/BuyerRequestService.cs` - Added file upload handling
- ✅ `Services/IBuyerRequestService.cs` - Updated interface signatures

### Database
- ✅ `DataAndContext/ApplicationDbContext.cs` - Updated country field lengths, fixed Package FK
- ✅ `Migrations/20251018192200_IncreaseCountryFieldLength.cs` - New migration
- ✅ `Migrations/20251018192542_FixPackageForeignKey.cs` - New migration
- ✅ `Migrations/20251018184259_testttt.cs` - Fixed (removed stray character)

---

## 7. Database Migration Steps

**The migrations will be applied automatically** when you restart the application (thanks to `db.Database.Migrate()` in `Program.cs`).

To manually apply migrations:
```bash
cd globalLink
dotnet ef database update
```

---

## 8. Testing Checklist

- ✅ Empty fields are rejected (validation)
- ✅ Short titles/descriptions are rejected
- ✅ File uploads work correctly
- ✅ Multiple files can be uploaded
- ✅ Files are stored and URLs saved to database
- ✅ Country names (both 2-letter codes and full names) work
- ✅ Package data as JSON is parsed correctly
- ✅ Foreign key relationships are fixed

---

## 9. Important Notes

1. **File Storage**: Files are stored in the `Images/` directory by default (configured in `TransferPhotosToPathWithStoreService`)

2. **Packages as JSON**: Since we're using `multipart/form-data`, complex nested objects like packages must be sent as JSON strings

3. **Country Format**: You can now use either:
   - 2-letter ISO codes: "US", "EG", "UK"
   - Full names: "United States", "Egypt", "United Kingdom"

4. **File Size Limits**: Configure max file size in `appsettings.json` or web server settings if needed

5. **Validation**: All validation happens server-side. Client-side validation should mirror these rules for better UX

---

## 10. Next Steps

- Consider adding file type validation (e.g., only images, PDFs)
- Add file size limits
- Implement file deletion when attachments are removed
- Add progress tracking for large file uploads
- Consider using cloud storage (Azure Blob, AWS S3) instead of local storage

---

**Date**: October 18, 2025  
**Version**: 1.0

