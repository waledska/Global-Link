# Attachment Service Implementation

## Overview
Created a new dedicated service for handling file attachments (documents, PDFs, images) separate from the image-only service, specifically for the BuyerRequest endpoint.

## Changes Made

### 1. New Service Files Created
- **`Services/IAttachmentService.cs`**: Interface defining attachment operations
- **`Services/AttachmentService.cs`**: Implementation with the following features:
  - Accepts images, PDFs, documents, spreadsheets, and compressed files
  - **Blocks video files** (.mp4, .avi, .mov, etc.)
  - Maximum file size: 10 MB
  - Stores files in a new `/Attachments` folder
  - Validates file types by extension and content-type

### 2. Updated Files

#### `Services/BuyerRequestService.cs`
- Replaced `ITransferPhotosToPathWithStoreService` with `IAttachmentService`
- Added file type validation before uploading
- Enhanced error handling with specific error messages for invalid file types or upload failures

#### `Services/IBuyerRequestService.cs`
- No changes needed (interface already updated in previous session)

#### `Program.cs`
- Registered `IAttachmentService` and `AttachmentService` in dependency injection
- Added static file serving for the `/Attachments` folder
- Also configured static file serving for `/Images` folder

### 3. Allowed File Types
**Accepted:**
- Images: .jpg, .jpeg, .png, .gif, .bmp, .webp, .svg
- Documents: .pdf, .doc, .docx, .txt, .rtf
- Spreadsheets: .xls, .xlsx, .csv
- Compressed: .zip, .rar

**Blocked:**
- Videos: .mp4, .avi, .mov, .wmv, .flv, .mkv, .webm, .m4v, .mpg, .mpeg

### 4. File Storage
- Files are stored in: `/Users/a/Desktop/GraduationProject/globalLinkProjectByCursor/globalLink/Attachments/`
- Each file gets a unique GUID-based filename (e.g., `a1b2c3d4-e5f6-7890-abcd-ef1234567890.pdf`)
- Files are stored with full absolute path (matching the Images service behavior)
- Database stores full path: `/Users/a/Desktop/.../globalLink/Attachments/{uniqueFileName}`

### 5. Error Handling
The service now returns specific error messages:
- `"Invalid file type for {fileName}. Only images, PDFs, and documents are allowed (no videos)."`
- `"Failed to upload {fileName}: {errorDetails}"`
- `"error, invalid file format or file too large (max 10MB)"`

## Testing

### With Postman or Swagger
1. Use `POST /api/BuyerRequest` with `multipart/form-data`
2. Add required fields:
   - `title`: string
   - `fromCountry`: string
   - `fromCity`: string
   - `toCountry`: string
   - `toCity`: string
   - `targetArrivalDate`: date
   - `budgetMax`: number
3. Add optional file(s):
   - Key: `AttachmentFiles`
   - Type: File
   - Select a PDF, image, or document (NOT a video)
4. Add optional packages:
   - Key: `PackagesJson`
   - Type: Text
   - Value: JSON array like:
   ```json
   [
     {
       "title": "Package 1",
       "description": "Test package",
       "quantity": 1,
       "weightKg": 2.5
     }
   ]
   ```

## Expected Results

### Success Response
```json
{
  "requestId": "...",
  "attachments": {
    "$values": [
      {
        "id": 123456,
        "fileName": "document.pdf",
        "fileUrl": "/Users/a/Desktop/GraduationProject/globalLinkProjectByCursor/globalLink/Attachments/a1b2c3d4-e5f6-7890-abcd-ef1234567890.pdf",
        "fileType": "application/pdf",
        "fileSize": 22651,
        "uploadedAt": "2025-10-19T12:00:00"
      }
    ]
  }
}
```

### Error Response (Video File)
```json
{
  "message": "Invalid file type for video.mp4. Only images, PDFs, and documents are allowed (no videos)."
}
```

### Error Response (File Too Large)
```json
{
  "message": "Failed to upload largefile.pdf: error, invalid file format or file too large (max 10MB)"
}
```

## Notes
- The `Attachments` folder will be created automatically on first upload
- The old `TransferPhotosToPathWithStoreService` remains unchanged for user profile images
- Static files are now properly configured and accessible via direct URLs
- All file validations happen before database operations to prevent partial saves

## Status
✅ Build successful with 0 errors  
✅ Dependency injection configured  
✅ Static file serving configured  
✅ Ready for testing  

