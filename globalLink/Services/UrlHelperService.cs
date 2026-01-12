using Microsoft.Extensions.Configuration;

namespace globalLink.Services
{
    public class UrlHelperService : IUrlHelperService
    {
        private readonly string _baseUrl;

        public UrlHelperService(IConfiguration configuration)
        {
            _baseUrl = configuration["BaseUrl"] ?? string.Empty;
            
            // Remove trailing slash if present
            if (_baseUrl.EndsWith("/"))
            {
                _baseUrl = _baseUrl.TrimEnd('/');
            }
        }

        public string? GetFullUrl(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return null;

            // If it's already a full URL (starts with http:// or https://), return as is
            if (relativePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                relativePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return relativePath;
            }

            // If relativePath doesn't start with /, add it
            if (!relativePath.StartsWith("/"))
            {
                relativePath = "/" + relativePath;
            }

            // Concatenate base URL with relative path
            return $"{_baseUrl}{relativePath}";
        }

        public string ConvertToRelativePath(string fullPath, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                return fullPath;

            // If it's already a relative path (starts with /), return as is
            if (fullPath.StartsWith("/"))
            {
                return fullPath;
            }

            // If it's a full URL, extract the path part
            if (fullPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                fullPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                var uri = new Uri(fullPath);
                return uri.AbsolutePath;
            }

            // Extract filename from full path
            var fileName = Path.GetFileName(fullPath);
            
            // Return relative path like "/Images/filename.jpg" or "/Attachments/filename.pdf"
            return $"/{folderName}/{fileName}";
        }
    }
}

