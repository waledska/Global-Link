# Add Attachment Endpoint - Implementation Summary

## Endpoint Details

**URL:** `POST /api/BuyerRequest/{requestId}/attachments`

**Method:** POST

**Content-Type:** `multipart/form-data`

**Authorization:** Required (Bearer Token)

---

## Implementation Status: ✅ COMPLETE

### 1. Controller (`BuyerRequestController.cs`)
✅ Endpoint: `[HttpPost("{requestId}/attachments")]`
✅ Consumes: `multipart/form-data`
✅ Parameter: `[FromForm] IFormFile file`
✅ Validation: Returns "File is required" if file is null or empty
✅ Authorization: Requires authenticated user

### 2. Service (`BuyerRequestService.cs`)
✅ Method: `AddRequestAttachmentAsync(requestId, userId, file)`
✅ Uses: `AttachmentService` (NOT the old image service)
✅ File Type Validation: Accepts images, PDFs, documents - blocks videos
✅ File Size Limit: 10 MB maximum
✅ Storage: Saves to `/Attachments/` folder with GUID filename
✅ Database: Stores full absolute path

### 3. Attachment Service (`AttachmentService.cs`)
✅ Validates file types by extension and content-type
✅ Blocks video files (.mp4, .avi, .mov, etc.)
✅ Returns full absolute path (e.g., `/Users/.../Attachments/{guid}.pdf`)
✅ Error handling with descriptive messages

### 4. Configuration (`Program.cs`)
✅ Service registered: `IAttachmentService` → `AttachmentService`
✅ Static files served: `/Attachments` folder accessible
✅ Enum serialization: Enums return as strings (e.g., "Cancelled" not 8)

---

## How to Test

### Using Postman

1. **Create Request:**
   - Method: `POST`
   - URL: `https://localhost:7101/api/BuyerRequest/{requestId}/attachments`
   - Replace `{requestId}` with actual request ID

2. **Add Headers:**
   - `Authorization: Bearer {your-jwt-token}`

3. **Add Body:**
   - Type: `form-data`
   - Key: `file`
   - Type: **File** (select from dropdown)
   - Value: Select a PDF, image, or document

4. **Send Request**

### Using cURL

```bash
curl -X POST 'https://localhost:7101/api/BuyerRequest/{requestId}/attachments' \
  -H 'Authorization: Bearer YOUR_TOKEN_HERE' \
  -F 'file=@/path/to/your/document.pdf'
```

---

## Expected Responses

### ✅ Success (200 OK)
```json
{
  "message": "Attachment added successfully"
}
```

### ❌ No File Provided (400 Bad Request)
```json
{
  "message": "File is required"
}
```

### ❌ Invalid File Type (400 Bad Request)
```json
{
  "message": "Invalid file type. Only images, PDFs, and documents are allowed (no videos, max 10MB)."
}
```

### ❌ File Too Large (400 Bad Request)
```json
{
  "message": "Failed to upload file: error, invalid file format or file too large (max 10MB)"
}
```

### ❌ Video File Blocked (400 Bad Request)
```json
{
  "message": "Invalid file type. Only images, PDFs, and documents are allowed (no videos, max 10MB)."
}
```

### ❌ Request Not Found (400 Bad Request)
```json
{
  "message": "Request not found"
}
```

---

## Allowed File Types

### ✅ Accepted
- **Images:** .jpg, .jpeg, .png, .gif, .bmp, .webp, .svg
- **Documents:** .pdf, .doc, .docx, .txt, .rtf
- **Spreadsheets:** .xls, .xlsx, .csv
- **Compressed:** .zip, .rar

### ❌ Blocked
- **Videos:** .mp4, .avi, .mov, .wmv, .flv, .mkv, .webm, .m4v, .mpg, .mpeg

---

## Database Storage

After successful upload, the attachment is stored in the `RequestAttachments` table:

```
Id: (Auto-generated)
RequestId: {requestId from URL}
FileName: "original-filename.pdf"
Url: "/Users/a/Desktop/GraduationProject/globalLinkProjectByCursor/globalLink/Attachments/{guid}.pdf"
FileType: "application/pdf"
FileSize: "123456" (bytes as string)
UploadedAt: "2025-10-20T12:00:00Z"
```

---

## Build Status

✅ **Build Successful**
- 0 Errors
- 0 Warnings
- Ready for testing

---

## Notes

1. The `Attachments` folder is created automatically if it doesn't exist
2. Each file gets a unique GUID-based filename to prevent conflicts
3. The full absolute path is stored in the database (same as Images service)
4. Static file serving is configured, so files can be accessed via URL
5. All request status enums now return as strings (e.g., "Cancelled", "Open")

