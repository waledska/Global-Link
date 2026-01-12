using System;

namespace globalLink.DataAndContext.ModelsForProject
{
    /// <summary>
    /// Represents a file stored in the database (VARBINARY).
    /// Replaces filesystem storage for Images and Attachments folders.
    /// </summary>
    public class StoredFile
    {
        /// <summary>
        /// Primary key
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Bucket name: "Images" or "Attachments"
        /// Used to categorize files and generate correct URLs
        /// </summary>
        public string Bucket { get; set; } = null!; // e.g., "Images" or "Attachments"

        /// <summary>
        /// Unique file name within the bucket (e.g., "{guid}.jpg")
        /// Together with Bucket, this forms the URL path: /{Bucket}/{FileName}
        /// </summary>
        public string FileName { get; set; } = null!;

        /// <summary>
        /// MIME type of the file (e.g., "image/jpeg", "application/pdf")
        /// </summary>
        public string ContentType { get; set; } = null!;

        /// <summary>
        /// File bytes stored in database (VARBINARY(MAX))
        /// </summary>
        public byte[] Bytes { get; set; } = null!;

        /// <summary>
        /// Timestamp when the file was uploaded
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
