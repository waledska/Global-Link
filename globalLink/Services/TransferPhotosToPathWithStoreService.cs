using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.PixelFormats;
using Microsoft.AspNetCore.Hosting;

namespace globalLink.Services
{
    public class TransferPhotosToPathWithStoreService : ITransferPhotosToPathWithStoreService
    {
        private readonly IUrlHelperService _urlHelper;
        private readonly IStoredFileService _storedFileService;

        public TransferPhotosToPathWithStoreService(IUrlHelperService urlHelper, IStoredFileService storedFileService, IWebHostEnvironment environment)
        {
            _urlHelper = urlHelper;
            _storedFileService = storedFileService;

            // Note: IWebHostEnvironment is still injected for compatibility, but not used for storage
            // Files are now stored in the database (StoredFiles table) instead of filesystem
        }

        // Upload a single image
        /// <inheritdoc />
        public async Task<string> GetPhotoPathAsync(IFormFile model)
        {
            if (model == null || model.Length == 0)
                return "error, IFormFile model can't be empty";

            // Use StoredFileService to save to database
            return await _storedFileService.SaveFileAsync(model, "Images");
        }

        // Upload multiple images
        /// <inheritdoc />
        public async Task<List<string>> GetPhotosPathAsync(List<IFormFile> model)
        {
            var resultPaths = new List<string>();
            if (model == null || !model.Any())
            {
                resultPaths.Add("error, no files provided");
                return resultPaths;
            }

            foreach (var file in model)
            {
                if (file == null || file.Length == 0)
                {
                    resultPaths.Add("error, empty file");
                    continue;
                }

                // Use StoredFileService to save each image to database
                var result = await _storedFileService.SaveFileAsync(file, "Images");
                resultPaths.Add(result);
            }

            return resultPaths;
        }

        // Delete a file
        /// <inheritdoc />
        public async Task<bool> DeleteFileAsync(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            // Use StoredFileService to delete from database
            return await _storedFileService.DeleteFileAsync(path);
        }
    }
}
