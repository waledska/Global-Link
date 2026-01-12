namespace globalLink.Services
{
    public interface IAttachmentService
    {
        /// <summary>
        /// Asynchronously stores an attachment file (images, PDFs, documents) in the Attachments folder
        /// </summary>
        /// <param name="file">The file to upload</param>
        /// <returns>The URL/path where the file is stored</returns>
        Task<string> SaveAttachmentAsync(IFormFile file);

        /// <summary>
        /// Asynchronously deletes an attachment file
        /// </summary>
        /// <param name="filePath">The path of the file to delete</param>
        /// <returns>True if deleted successfully, false otherwise</returns>
        Task<bool> DeleteAttachmentAsync(string filePath);

        /// <summary>
        /// Validates if the file type is allowed for attachments
        /// </summary>
        /// <param name="file">The file to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        bool IsValidAttachmentType(IFormFile file);
    }
}

