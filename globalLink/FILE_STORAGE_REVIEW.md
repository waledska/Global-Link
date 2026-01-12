# File & Image Storage Review - Complete Verification

## ✅ Issues Fixed

1. **Fixed `TransferPhotosToPathWithStoreService.DeleteFileAsync`**: 
   - Removed incorrect handling of attachment paths (this service should only handle Images)
   - Improved path validation and error handling
   - Now properly validates that paths are within the Images folder

2. **Fixed `BuyerRequestService.DeleteRequestAttachmentAsync`**:
   - Changed from using `System.IO.File.Delete()` directly to using `_attachmentService.DeleteAttachmentAsync()`
   - Now properly handles relative paths like `/Attachments/filename.pdf`

## 📁 Storage Services Overview

### 1. TransferPhotosToPathWithStoreService (Images Only)
- **Purpose**: Handles user avatars, identity documents (Identity Card, Passport, User Photo)
- **Storage Location**: `/Images/` folder
- **Allowed Formats**: `.jpg`, `.jpeg`, `.png`, `.gif`
- **Max Size**: 10 MB
- **Returns**: Relative path like `/Images/{guid}.jpg`

### 2. AttachmentService (Attachments)
- **Purpose**: Handles buyer request images, PDFs, documents, spreadsheets
- **Storage Location**: `/Attachments/` folder
- **Allowed Formats**: 
  - Images: `.jpg`, `.jpeg`, `.png`, `.gif`, `.bmp`, `.webp`, `.svg`
  - Documents: `.pdf`, `.doc`, `.docx`, `.txt`, `.rtf`
  - Spreadsheets: `.xls`, `.xlsx`, `.csv`
  - Compressed: `.zip`, `.rar`
- **Blocked**: All video formats (`.mp4`, `.avi`, `.mov`, etc.)
- **Max Size**: 10 MB
- **Returns**: Relative path like `/Attachments/{guid}.pdf`

### 3. UrlHelperService
- **Purpose**: Converts relative paths to full URLs for API responses
- **Configuration**: Uses `BaseUrl` from `appsettings.json`
- **Method**: `GetFullUrl(relativePath)` → Returns full URL like `https://domain.com/Images/file.jpg`

## 🔧 Static File Serving Configuration

Both folders are configured in `Program.cs`:
- `/Images` → Serves files from `{ContentRootPath}/Images`
- `/Attachments` → Serves files from `{ContentRootPath}/Attachments`

Files can be accessed directly via:
- `https://your-domain.com/Images/{filename}`
- `https://your-domain.com/Attachments/{filename}`

## 📋 Complete Endpoint List

### Image Upload Endpoints

#### 1. **POST /api/Auth/register-traveler**
- **Purpose**: Register new traveler account
- **Files**: 3 images (Identity Card, Passport, User Photo)
- **Service**: `TransferPhotosToPathWithStoreService`
- **Storage**: `/Images/` folder
- **Returns**: Auth result with user profile

#### 2. **POST /api/Auth/switch-to-traveler**
- **Purpose**: Enable traveler mode for existing user
- **Files**: 3 images (Identity Card, Passport, User Photo)
- **Service**: `TransferPhotosToPathWithStoreService`
- **Storage**: `/Images/` folder
- **Returns**: Success message with identity documents

#### 3. **PUT /api/Auth/profile**
- **Purpose**: Update user profile
- **Files**: Optional avatar image
- **Service**: `TransferPhotosToPathWithStoreService`
- **Storage**: `/Images/` folder
- **Returns**: Success message

#### 4. **PUT /api/UserProfile/avatar**
- **Purpose**: Update user avatar
- **Files**: 1 image (avatar)
- **Service**: `TransferPhotosToPathWithStoreService`
- **Storage**: `/Images/` folder
- **Returns**: Success message

#### 5. **POST /api/UserProfile/identity-documents**
- **Purpose**: Add identity document
- **Files**: Front image (required), Back image (optional)
- **Service**: `TransferPhotosToPathWithStoreService`
- **Storage**: `/Images/` folder
- **Returns**: Success message

#### 6. **PUT /api/UserProfile/identity-documents/{docId}**
- **Purpose**: Update identity document
- **Files**: Front image (optional), Back image (optional), User Photo (required for IdentityCard)
- **Service**: `TransferPhotosToPathWithStoreService`
- **Storage**: `/Images/` folder
- **Returns**: Success message

#### 7. **POST /api/BuyerRequest**
- **Purpose**: Create buyer request
- **Files**: 1 image (main request image)
- **Service**: `AttachmentService`
- **Storage**: `/Attachments/` folder
- **Returns**: Success message

#### 8. **PUT /api/BuyerRequest/{requestId}**
- **Purpose**: Update buyer request
- **Files**: 1 image (optional, replaces existing)
- **Service**: `AttachmentService`
- **Storage**: `/Attachments/` folder
- **Returns**: Success message

#### 9. **POST /api/BuyerRequest/{requestId}/attachments**
- **Purpose**: Add attachment to request
- **Files**: 1 file (image, PDF, document - no videos)
- **Service**: `AttachmentService`
- **Storage**: `/Attachments/` folder
- **Returns**: Success message

### Image Retrieval Endpoints (Return Full URLs)

#### 1. **GET /api/Auth/profile**
- **Returns**: User profile with:
  - `AvatarUrl` (full URL)
  - `IdentityDocs[].FrontImageUrl` (full URL)
  - `IdentityDocs[].BackImageUrl` (full URL)

#### 2. **GET /api/UserProfile/identity-documents**
- **Returns**: List of identity documents with:
  - `FrontImageUrl` (full URL)
  - `BackImageUrl` (full URL)

#### 3. **GET /api/BuyerRequest/{requestId}**
- **Returns**: Request details with:
  - `ImageUrl` (full URL)
  - `Photos[]` array with:
    - `FileUrl` (full URL) for main image
    - `FileUrl` (full URL) for each image attachment

#### 4. **GET /api/BuyerRequest/{requestId}/attachments**
- **Returns**: List of attachments with:
  - `FileUrl` (full URL) for each attachment

#### 5. **GET /api/BuyerRequest/my-requests**
- **Returns**: List of requests with:
  - `ImageUrl` (full URL)
  - `BuyerAvatarUrl` (full URL)

#### 6. **GET /api/BuyerRequest/recommended**
- **Returns**: Recommended requests with:
  - `ImageUrl` (full URL)
  - `BuyerAvatarUrl` (full URL)

#### 7. **GET /api/BuyerRequest/search**
- **Returns**: Search results with:
  - `ImageUrl` (full URL)
  - `BuyerAvatarUrl` (full URL)

### File Deletion Endpoints

#### 1. **DELETE /api/UserProfile/identity-documents/{docId}**
- **Deletes**: Front and back images from `/Images/` folder
- **Service**: `TransferPhotosToPathWithStoreService.DeleteFileAsync()`

#### 2. **DELETE /api/BuyerRequest/{requestId}**
- **Deletes**: Main request image from `/Attachments/` folder
- **Service**: `AttachmentService.DeleteAttachmentAsync()`

#### 3. **DELETE /api/BuyerRequest/{requestId}/attachments/{attachmentId}**
- **Deletes**: Attachment file from `/Attachments/` folder
- **Service**: `AttachmentService.DeleteAttachmentAsync()`

## ✅ Verification Checklist

### Storage
- ✅ All images stored in `/Images/` folder
- ✅ All attachments stored in `/Attachments/` folder
- ✅ Unique GUID-based filenames prevent conflicts
- ✅ Relative paths stored in database (`/Images/...` or `/Attachments/...`)

### URL Conversion
- ✅ All endpoints use `UrlHelperService.GetFullUrl()` to convert relative paths to full URLs
- ✅ BaseUrl configured in `appsettings.json`
- ✅ Full URLs returned in all API responses

### File Deletion
- ✅ Old files deleted when updating/replacing
- ✅ Files deleted when entities are deleted
- ✅ Proper error handling for deletion failures

### Static File Serving
- ✅ `/Images` folder configured in `Program.cs`
- ✅ `/Attachments` folder configured in `Program.cs`
- ✅ Files accessible via direct URL access

### Validation
- ✅ File type validation (extensions and content-type)
- ✅ File size validation (10 MB max)
- ✅ Video files blocked for attachments
- ✅ Image-only validation for avatar/identity documents

## 🧪 Testing Recommendations

### Test Image Upload
1. **Avatar Upload**: `PUT /api/UserProfile/avatar`
   - Upload `.jpg` file
   - Verify file saved in `/Images/` folder
   - Verify response contains full URL

2. **Identity Document**: `POST /api/UserProfile/identity-documents`
   - Upload front and back images
   - Verify files saved in `/Images/` folder
   - Verify URLs returned in response

3. **Buyer Request**: `POST /api/BuyerRequest`
   - Upload main image
   - Verify file saved in `/Attachments/` folder
   - Verify URL returned in request details

4. **Request Attachment**: `POST /api/BuyerRequest/{requestId}/attachments`
   - Upload PDF or image
   - Verify file saved in `/Attachments/` folder
   - Verify URL returned in attachments list

### Test Image Retrieval
1. **Get Profile**: `GET /api/Auth/profile`
   - Verify `AvatarUrl` is full URL
   - Verify identity document URLs are full URLs

2. **Get Request**: `GET /api/BuyerRequest/{requestId}`
   - Verify `ImageUrl` is full URL
   - Verify `Photos[]` contains full URLs

### Test File Deletion
1. **Update Avatar**: `PUT /api/UserProfile/avatar`
   - Upload new avatar
   - Verify old avatar file deleted from `/Images/` folder

2. **Delete Attachment**: `DELETE /api/BuyerRequest/{requestId}/attachments/{attachmentId}`
   - Delete attachment
   - Verify file deleted from `/Attachments/` folder

### Test Direct File Access
1. Access image via: `https://your-domain.com/Images/{filename}`
2. Access attachment via: `https://your-domain.com/Attachments/{filename}`

## 🔍 Key Implementation Details

1. **Path Storage**: All services store relative paths (`/Images/...` or `/Attachments/...`) in database
2. **URL Conversion**: `UrlHelperService` converts relative paths to full URLs using `BaseUrl` from config
3. **File Deletion**: Services handle both relative paths and full URLs when deleting files
4. **Error Handling**: All upload operations have proper error handling and rollback
5. **Validation**: File type and size validation before storage

## 📝 Notes

- Images folder: Used for user-related images (avatars, identity documents)
- Attachments folder: Used for request-related files (images, PDFs, documents)
- Both folders are created automatically if they don't exist
- Static file serving allows direct access to files via URLs
- CORS is configured to allow frontend access to all endpoints

