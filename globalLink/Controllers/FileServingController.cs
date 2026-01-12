using Microsoft.AspNetCore.Mvc;
using globalLink.Services;
using System.Threading.Tasks;

namespace globalLink.Controllers
{
    /// <summary>
    /// Controller for serving files (images and attachments) stored in the database.
    /// These endpoints replace static file serving and allow retrieval of files stored in StoredFiles table.
    /// URLs like /Images/{fileName} and /Attachments/{fileName} are handled by this controller.
    /// </summary>
    [ApiController]
    public class FileServingController : ControllerBase
    {
        private readonly IStoredFileService _storedFileService;

        public FileServingController(IStoredFileService storedFileService)
        {
            _storedFileService = storedFileService;
        }

        /// <summary>
        /// Serves an image file from the database.
        /// GET /Images/{fileName}
        /// </summary>
        /// <param name="fileName">File name (e.g., "{guid}.jpg")</param>
        /// <returns>File content with appropriate MIME type</returns>
        [HttpGet("Images/{fileName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetImage(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("File name is required");

            var (bytes, contentType) = await _storedFileService.GetFileAsync("Images", fileName);

            if (bytes == null)
                return NotFound();

            return File(bytes, contentType ?? "application/octet-stream");
        }

        /// <summary>
        /// Serves an attachment file from the database.
        /// GET /Attachments/{fileName}
        /// </summary>
        /// <param name="fileName">File name (e.g., "{guid}.pdf")</param>
        /// <returns>File content with appropriate MIME type</returns>
        [HttpGet("Attachments/{fileName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAttachment(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("File name is required");

            var (bytes, contentType) = await _storedFileService.GetFileAsync("Attachments", fileName);

            if (bytes == null)
                return NotFound();

            return File(bytes, contentType ?? "application/octet-stream");
        }
    }
}
