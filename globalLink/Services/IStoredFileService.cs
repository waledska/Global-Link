using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace globalLink.Services
{
    /// <summary>
    /// Service for storing and retrieving files from the database instead of filesystem.
    /// Replaces filesystem storage for Images and Attachments folders.
    /// </summary>
    public interface IStoredFileService
    {
        /// <summary>
        /// Saves a file to the database and returns the relative URL path.
        /// </summary>
        /// <param name="file">The file to save</param>
        /// <param name="bucket">Bucket name: "Images" or "Attachments"</param>
        /// <returns>Relative path like "/Images/{fileName}" or error message starting with "error,"</returns>
        Task<string> SaveFileAsync(IFormFile file, string bucket);

        /// <summary>
        /// Retrieves a file from the database by bucket and filename.
        /// </summary>
        /// <param name="bucket">Bucket name: "Images" or "Attachments"</param>
        /// <param name="fileName">File name (e.g., "{guid}.jpg")</param>
        /// <returns>Tuple of (bytes, contentType) or (null, null) if not found</returns>
        Task<(byte[]? Bytes, string? ContentType)> GetFileAsync(string bucket, string fileName);

        /// <summary>
        /// Deletes a file from the database.
        /// Supports relative paths (/Images/filename), full URLs, and absolute paths.
        /// </summary>
        /// <param name="path">File path (relative, full URL, or absolute path)</param>
        /// <returns>True if file was deleted, false otherwise</returns>
        Task<bool> DeleteFileAsync(string path);

        /// <summary>
        /// Extracts bucket and fileName from a path (relative, full URL, or absolute).
        /// </summary>
        /// <param name="path">File path</param>
        /// <param name="bucket">Extracted bucket name (null if invalid)</param>
        /// <param name="fileName">Extracted file name (null if invalid)</param>
        /// <returns>True if path was valid and extraction succeeded</returns>
        bool TryExtractBucketAndFileName(string path, out string? bucket, out string? fileName);
    }
}
