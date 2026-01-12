using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace globalLink.Services
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IStoredFileService _storedFileService;
        private readonly IUrlHelperService _urlHelper;

        public AttachmentService(IStoredFileService storedFileService, IUrlHelperService urlHelper)
        {
            _storedFileService = storedFileService;
            _urlHelper = urlHelper;

            // Note: Files are now stored in the database (StoredFiles table) instead of filesystem
        }

        public bool IsValidAttachmentType(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            // Check file size
            const long maxFileSizeBytes = 10 * 1024 * 1024; // 10 MB
            if (file.Length > maxFileSizeBytes)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            var blockedExtensions = new[]
            {
                ".mp4", ".avi", ".mov", ".wmv", ".flv", ".mkv", ".webm", ".m4v", ".mpg", ".mpeg"
            };

            var allowedExtensions = new[]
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

            // Check if it's a blocked video extension
            if (blockedExtensions.Contains(extension))
                return false;

            // Check if it's an allowed extension
            if (!allowedExtensions.Contains(extension))
                return false;

            // Additional content-type validation
            var contentType = file.ContentType.ToLowerInvariant();

            // Block video content types
            if (contentType.StartsWith("video/"))
                return false;

            return true;
        }

        public async Task<string> SaveAttachmentAsync(IFormFile file)
        {
            try
            {
                // Validate file type
                if (!IsValidAttachmentType(file))
                {
                    return "error, invalid file format or file too large (max 10MB)";
                }

                // Use StoredFileService to save to database
                return await _storedFileService.SaveFileAsync(file, "Attachments");
            }
            catch (Exception ex)
            {
                // Log the exception if you have logging configured
                return $"error, {ex.Message}";
            }
        }

        public async Task<bool> DeleteAttachmentAsync(string filePath)
        {
            try
            {
                // Use StoredFileService to delete from database
                return await _storedFileService.DeleteFileAsync(filePath);
            }
            catch
            {
                return false;
            }
        }
    }
}

