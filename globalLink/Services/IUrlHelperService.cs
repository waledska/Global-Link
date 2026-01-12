namespace globalLink.Services
{
    public interface IUrlHelperService
    {
        /// <summary>
        /// Gets the full URL by concatenating base URL from appsettings with the relative path
        /// </summary>
        /// <param name="relativePath">Relative path like "/Images/filename.jpg" or "/Attachments/filename.pdf"</param>
        /// <returns>Full URL like "https://domain.com/Images/filename.jpg" or null if relativePath is null/empty</returns>
        string? GetFullUrl(string? relativePath);

        /// <summary>
        /// Converts a full path to a relative path for storage in database
        /// </summary>
        /// <param name="fullPath">Full path like "/Users/.../Images/filename.jpg"</param>
        /// <param name="folderName">Folder name like "Images" or "Attachments"</param>
        /// <returns>Relative path like "/Images/filename.jpg" or original path if conversion fails</returns>
        string ConvertToRelativePath(string fullPath, string folderName);
    }
}

