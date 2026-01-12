# Database Storage Migration - Testing & Verification Guide

## ✅ Pre-Deployment Checklist

### 1. Build Verification
```bash
cd globalLink
dotnet build  # Should show 0 errors
# Expected: Build succeeded with warnings only
```

### 2. Migration Created
- [x] Migration file: `DataAndContext/Migrations/20251231194409_AddStoredFilesTable.cs`
- [x] Creates `StoredFiles` table with all columns
- [x] Indexes created: (Bucket, FileName) unique + Bucket

### 3. Code Compilation
- [x] `StoredFile.cs` - New model
- [x] `IStoredFileService.cs` - New interface
- [x] `StoredFileService.cs` - New implementation
- [x] `FileServingController.cs` - New controller
- [x] `TransferPhotosToPathWithStoreService.cs` - Updated
- [x] `AttachmentService.cs` - Updated
- [x] `ApplicationDbContext.cs` - Added DbSet
- [x] `Program.cs` - Registered service & removed static file middleware

---

## 🧪 Testing Steps (Local/Staging)

### Step 1: Apply Migration
```bash
# Run migration (creates StoredFiles table)
dotnet ef database update

# Verify table was created
# SQL Server:
SELECT * FROM StoredFiles  -- Should be empty
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'StoredFiles'  -- Should return 1
```

### Step 2: Start Application
```bash
dotnet run
# Expected: Application starts on http://localhost:5000
# No errors about missing Images/Attachments folders
```

### Step 3: Test Image Upload
```bash
# Using Swagger UI or Postman
POST /api/Auth/register-traveler
Content-Type: multipart/form-data

Request body:
{
  "email": "test@example.com",
  "password": "TestPass123!",
  "firstName": "John",
  "lastName": "Doe",
  "phone": "+1234567890",
  "avatar": <upload image file>
}

Expected response:
{
  "isAuthenticated": true,
  "userData": {
    "id": "...",
    "avatarUrl": "/Images/550e8400-e29b-41d4-a716-446655440000.jpg",  // Relative path stored
    ...
  }
}

Verify in database:
SELECT * FROM StoredFiles 
WHERE Bucket = 'Images' 
AND FileName = '550e8400-e29b-41d4-a716-446655440000.jpg'
-- Should return 1 row with file bytes
```

### Step 4: Test Image Display
```bash
# The URL stored in DB is relative path: /Images/{fileName}
# UrlHelperService converts to full URL: https://domain.com/Images/{fileName}

# Direct browser test:
GET /Images/550e8400-e29b-41d4-a716-446655440000.jpg

Expected:
- HTTP 200 OK
- Content-Type: image/jpeg (or image/png)
- Body: File bytes (binary)
- Browser displays the image
```

### Step 5: Test Buyer Request with Attachments
```bash
POST /api/BuyerRequest
Content-Type: multipart/form-data

Request body:
{
  "title": "Looking for electronics",
  "description": "Need items shipped",
  "category": "Electronics",
  "fromCountry": "USA",
  "toCountry": "Egypt",
  "itemValue": 500,
  "budgetMax": 600,
  "targetArrivalDate": "2026-02-01T00:00:00Z",
  "urgency": "Normal",
  "image": <upload main image>,
  "attachments": [<upload pdf>, <upload doc>]
}

Expected response:
{
  "id": "...",
  "imageUrl": "/Images/550e8400-e29b-41d4-a716-446655440000.jpg",
  "attachments": [
    {
      "id": "...",
      "url": "/Attachments/550e8400-e29b-41d4-a716-446655440001.pdf",
      ...
    },
    ...
  ]
}

Verify in database:
SELECT * FROM StoredFiles 
WHERE Bucket IN ('Images', 'Attachments')
-- Should show multiple rows for each uploaded file
```

### Step 6: Test File Serving
```bash
# Image serving
GET /Images/550e8400-e29b-41d4-a716-446655440000.jpg
Expected: 200 OK + image bytes

# Attachment serving
GET /Attachments/550e8400-e29b-41d4-a716-446655440001.pdf
Expected: 200 OK + PDF bytes

# Non-existent file
GET /Images/nonexistent.jpg
Expected: 404 Not Found
```

### Step 7: Test File Deletion
```bash
# When deleting a BuyerRequest that has attachments
DELETE /api/BuyerRequest/{requestId}

Expected:
1. Request deleted from BuyerRequests table
2. Associated attachments deleted from RequestAttachments table
3. Files deleted from StoredFiles table (cascade delete or explicit)

Verify:
SELECT COUNT(*) FROM StoredFiles 
WHERE FileName = '550e8400-e29b-41d4-a716-446655440001.pdf'
-- Should return 0 after deletion
```

### Step 8: Test File Size Validation
```bash
# Try uploading file > 10 MB
POST /api/BuyerRequest with file > 10MB

Expected response:
{
  "error": "error, invalid file format or file too large (max 10MB)"
}

Verify:
SELECT COUNT(*) FROM StoredFiles
-- Should not increase (file was rejected)
```

### Step 9: Test Video Blocking
```bash
# Try uploading .mp4 file in Attachments
POST /api/BuyerRequest/{id}/attachments with .mp4 file

Expected response:
{
  "error": "error, invalid file format or file too large (max 10MB)"
}

SELECT COUNT(*) FROM StoredFiles
-- Should not increase (video was blocked)
```

### Step 10: Test Update with Replacement
```bash
# Update BuyerRequest with new image
PUT /api/BuyerRequest/{id}
{
  "image": <new image>
}

Expected:
1. Old image file record deleted from StoredFiles
2. New image file record added to StoredFiles
3. Response contains new image URL

Verify:
SELECT * FROM StoredFiles 
WHERE Bucket = 'Images'
-- Should only have the new file, old one is gone
```

---

## 📊 Database Verification Queries

### Count Files by Bucket
```sql
SELECT 
  Bucket, 
  COUNT(*) AS FileCount,
  SUM(DATALENGTH(Bytes)) / (1024*1024) AS TotalSizeMB
FROM StoredFiles
GROUP BY Bucket
```

### Find Large Files
```sql
SELECT 
  Id, 
  Bucket, 
  FileName, 
  ContentType,
  DATALENGTH(Bytes) / (1024*1024) AS SizeMB,
  CreatedAt
FROM StoredFiles
WHERE DATALENGTH(Bytes) > 1024*1024  -- Files > 1 MB
ORDER BY DATALENGTH(Bytes) DESC
```

### Find Duplicates (by Bucket+FileName)
```sql
SELECT 
  Bucket, 
  FileName, 
  COUNT(*) AS Duplicates
FROM StoredFiles
GROUP BY Bucket, FileName
HAVING COUNT(*) > 1
-- Should return 0 rows (unique index prevents duplicates)
```

### Check Index Usage
```sql
SELECT 
  OBJECT_NAME(s.object_id) AS TableName,
  i.name AS IndexName,
  s.user_updates,
  s.user_seeks,
  s.user_scans,
  s.user_lookups
FROM sys.dm_db_index_usage_stats s
INNER JOIN sys.indexes i ON s.object_id = i.object_id
WHERE OBJECT_NAME(s.object_id) = 'StoredFiles'
```

---

## 🔍 Troubleshooting

### Problem: "StoredFiles table not found"
**Solution**: Run migration
```bash
dotnet ef database update
```

### Problem: Image returns 404 not found
**Check**:
1. File exists in StoredFiles table:
   ```sql
   SELECT * FROM StoredFiles WHERE FileName = 'xxx.jpg'
   ```
2. Controller endpoint is registered:
   - Check `FileServingController` is compiled
   - Check route attributes: `[HttpGet("Images/{fileName}")]`

### Problem: File upload fails silently
**Check**:
1. Service is registered in `Program.cs`:
   ```csharp
   builder.Services.AddScoped<IStoredFileService, StoredFileService>();
   ```
2. Database context has DbSet:
   ```csharp
   public DbSet<StoredFile> StoredFiles => Set<StoredFile>();
   ```
3. Error logs for exception details

### Problem: Old filesystem files still exist
**Action**: Archive old files after confirming migration works
```bash
# On server
mv /var/www/Images /var/www/Images_backup_$(date +%Y%m%d)
mv /var/www/Attachments /var/www/Attachments_backup_$(date +%Y%m%d)
```

---

## 📋 Rollback Plan (If Needed)

### Step 1: Restore Database
```bash
# Restore from backup taken before migration
RESTORE DATABASE [globalLink] FROM DISK = 'C:\Backups\globalLink_backup.bak'
```

### Step 2: Restore Code
```bash
# Revert to previous version
git checkout HEAD~1 -- globalLink/Services/StoredFileService.cs
git checkout HEAD~1 -- globalLink/Controllers/FileServingController.cs
# etc...
```

### Step 3: Remove Migration
```bash
dotnet ef migrations remove
```

### Step 4: Restore Filesystem Files
```bash
# Restore from archived backup
cp -r /var/www/Images_backup_*/ /var/www/Images/
cp -r /var/www/Attachments_backup_*/ /var/www/Attachments/
```

---

## ✅ Final Sign-Off Checklist

- [ ] Build succeeds with no errors
- [ ] Migration created successfully
- [ ] Application starts without file system errors
- [ ] Image upload creates entry in StoredFiles table
- [ ] Image display works via GET /Images/{fileName}
- [ ] Attachment upload and download work
- [ ] File validation enforced (size, type, videos blocked)
- [ ] File deletion removes from database
- [ ] Database queries return expected results
- [ ] No references to filesystem paths in code

---

## 🚀 Deployment Steps

1. Backup production database
2. Deploy code (has migration)
3. Run: `dotnet ef database update` on server
4. Test file operations against production
5. Monitor logs for any errors
6. Archive old filesystem files (optional, keep for 30 days)
7. Document completion in deployment log
