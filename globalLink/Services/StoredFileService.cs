using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace globalLink.Services
{
    /// <summary>
    /// Manages file storage in the database (VARBINARY) instead of filesystem.
    /// Replaces filesystem storage for Images and Attachments folders.
    /// </summary>
    public class StoredFileService : IStoredFileService
    {
        private readonly ApplicationDbContext _context;

        // File type validation
        private readonly string[] _imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg" };
        private readonly string[] _allowedAttachmentExtensions = new[]
        {
            // Images
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg",
            // Documents
            ".pdf", ".doc", ".docx", ".txt", ".rtf",
            // Spreadsheets
            ".xls", ".xlsx", ".csv",
            // Other
            ".zip", ".rar"
        };
        private readonly string[] _blockedExtensions = new[]
        {
            ".mp4", ".avi", ".mov", ".wmv", ".flv", ".mkv", ".webm", ".m4v", ".mpg", ".mpeg"
        };

        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

        public StoredFileService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Saves a file to the database and returns the relative URL path.
        /// </summary>
        public async Task<string> SaveFileAsync(IFormFile file, string bucket)
        {
            if (file == null || file.Length == 0)
                return "error, file can't be empty";

            if (string.IsNullOrWhiteSpace(bucket))
                return "error, invalid bucket";

            // Normalize bucket name
            bucket = bucket.Trim();
            if (bucket != "Images" && bucket != "Attachments")
                return "error, bucket must be 'Images' or 'Attachments'";

            // Validate file type
            if (!IsValidFileForBucket(file, bucket))
                return "error, invalid file format or file too large (max 10MB)";

            // Generate unique filename
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";

            try
            {
                // Read file bytes
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                // Check if file with same bucket+filename already exists (shouldn't happen with Guid, but be safe)
                var existingFile = await _context.StoredFiles
                    .FirstOrDefaultAsync(f => f.Bucket == bucket && f.FileName == uniqueFileName);

                if (existingFile != null)
                {
                    // Very unlikely due to Guid, but delete old one if it exists
                    _context.StoredFiles.Remove(existingFile);
                }

                // Create and save StoredFile entity
                var storedFile = new StoredFile
                {
                    Id = Guid.NewGuid(),
                    Bucket = bucket,
                    FileName = uniqueFileName,
                    ContentType = file.ContentType ?? "application/octet-stream",
                    Bytes = fileBytes,
                    CreatedAt = DateTime.UtcNow
                };

                _context.StoredFiles.Add(storedFile);
                await _context.SaveChangesAsync();

                // Return relative path for database storage: "/Images/{filename}" or "/Attachments/{filename}"
                return $"/{bucket}/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                return $"error, failed to save file: {ex.Message}";
            }
        }

        /// <summary>
        /// Retrieves a file from the database by bucket and filename.
        /// </summary>
        public async Task<(byte[]? Bytes, string? ContentType)> GetFileAsync(string bucket, string fileName)
        {
            if (string.IsNullOrWhiteSpace(bucket) || string.IsNullOrWhiteSpace(fileName))
                return (null, null);

            try
            {
                var storedFile = await _context.StoredFiles
                    .FirstOrDefaultAsync(f => f.Bucket == bucket && f.FileName == fileName);

                if (storedFile == null)
                    return (null, null);

                return (storedFile.Bytes, storedFile.ContentType);
            }
            catch
            {
                return (null, null);
            }
        }

        /// <summary>
        /// Deletes a file from the database.
        /// </summary>
        public async Task<bool> DeleteFileAsync(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            if (!TryExtractBucketAndFileName(path, out var bucket, out var fileName))
                return false;

            try
            {
                var storedFile = await _context.StoredFiles
                    .FirstOrDefaultAsync(f => f.Bucket == bucket && f.FileName == fileName);

                if (storedFile == null)
                    return false;

                _context.StoredFiles.Remove(storedFile);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Extracts bucket and fileName from a path (relative, full URL, or absolute).
        /// </summary>
        public bool TryExtractBucketAndFileName(string path, out string? bucket, out string? fileName)
        {
            bucket = null;
            fileName = null;

            if (string.IsNullOrWhiteSpace(path))
                return false;

            // Case 1: Relative path like "/Images/filename.jpg" or "/Attachments/filename.pdf"
            if (path.StartsWith("/Images/"))
            {
                bucket = "Images";
                fileName = Path.GetFileName(path);
                return !string.IsNullOrWhiteSpace(fileName);
            }

            if (path.StartsWith("/Attachments/"))
            {
                bucket = "Attachments";
                fileName = Path.GetFileName(path);
                return !string.IsNullOrWhiteSpace(fileName);
            }

            // Case 2: Full URL like "https://domain.com/Images/filename.jpg"
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var uri = new Uri(path);
                    var absPath = uri.AbsolutePath;

                    if (absPath.StartsWith("/Images/", StringComparison.OrdinalIgnoreCase))
                    {
                        bucket = "Images";
                        fileName = Path.GetFileName(absPath);
                        return !string.IsNullOrWhiteSpace(fileName);
                    }

                    if (absPath.StartsWith("/Attachments/", StringComparison.OrdinalIgnoreCase))
                    {
                        bucket = "Attachments";
                        fileName = Path.GetFileName(absPath);
                        return !string.IsNullOrWhiteSpace(fileName);
                    }
                }
                catch
                {
                    return false;
                }
            }

            // Case 3: Absolute filesystem path (extract filename and determine bucket from path)
            if (Path.IsPathRooted(path))
            {
                fileName = Path.GetFileName(path);
                if (string.IsNullOrWhiteSpace(fileName))
                    return false;

                // Try to determine bucket from path structure
                if (path.Contains("Images", StringComparison.OrdinalIgnoreCase))
                {
                    bucket = "Images";
                    return true;
                }

                if (path.Contains("Attachments", StringComparison.OrdinalIgnoreCase))
                {
                    bucket = "Attachments";
                    return true;
                }

                return false;
            }

            return false;
        }

        /// <summary>
        /// Validates file type and size for a specific bucket.
        /// </summary>
        private bool IsValidFileForBucket(IFormFile file, string bucket)
        {
            // Check file size
            if (file.Length > MaxFileSizeBytes)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var contentType = file.ContentType?.ToLowerInvariant() ?? "";

            // Block video content types
            if (contentType.StartsWith("video/"))
                return false;

            // Block blocked extensions
            if (Array.Exists(_blockedExtensions, e => e.Equals(extension, StringComparison.OrdinalIgnoreCase)))
                return false;

            if (bucket == "Images")
            {
                // For Images bucket, allow image extensions
                return Array.Exists(_imageExtensions, e => e.Equals(extension, StringComparison.OrdinalIgnoreCase));
            }

            if (bucket == "Attachments")
            {
                // For Attachments bucket, allow wider range of extensions
                return Array.Exists(_allowedAttachmentExtensions, e => e.Equals(extension, StringComparison.OrdinalIgnoreCase));
            }

            return false;
        }
    }
}
