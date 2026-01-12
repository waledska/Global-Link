using globalLink.Services;
using globalLink.vModels;
using globalLink.DataAndContext.ModelsForProject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BuyerRequestController : ControllerBase
    {
        private readonly IBuyerRequestService _buyerRequestService;
        private readonly IAuthService _authService;

        public BuyerRequestController(IBuyerRequestService buyerRequestService, IAuthService authService)
        {
            _buyerRequestService = buyerRequestService;
            _authService = authService;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateRequest([FromForm] CreateRequestModel model)
        {
            try
            {
                // Validate model state
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(new { message = "Validation failed", errors });
                }

                var userId = _authService.getUserId();
                var result = await _buyerRequestService.CreateRequestAsync(userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Request created successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { 
                    message = ex.Message,
                    innerException = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("{requestId}")]
        public async Task<IActionResult> GetRequestDetails(string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var request = await _buyerRequestService.GetRequestDetailsAsync(requestId, userId);
                return Ok(request);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-requests")]
        public async Task<IActionResult> GetUserRequests([FromQuery] string? status = null)
        {
            try
            {
                var userId = _authService.getUserId();
                var requests = await _buyerRequestService.GetUserRequestsAsync(userId, 
                    string.IsNullOrEmpty(status) ? null : Enum.Parse<RequestStatus>(status));
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllRequests()
        {
            try
            {
                var requests = await _buyerRequestService.GetAllRequestsAsync();
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{requestId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateRequest(string requestId, [FromForm] UpdateRequestModel model)
        {
            try
            {
                // Validate model
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = _authService.getUserId();
                var result = await _buyerRequestService.UpdateRequestAsync(requestId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Request updated successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{requestId}")]
        public async Task<IActionResult> DeleteRequest(string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _buyerRequestService.DeleteRequestAsync(requestId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Request deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{requestId}/cancel")]
        public async Task<IActionResult> CancelRequest(string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _buyerRequestService.CancelRequestAsync(requestId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Request cancelled successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{requestId}/complete")]
        public async Task<IActionResult> CompleteRequest(string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _buyerRequestService.CompleteRequestAsync(requestId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Request completed successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("search")]
        public async Task<IActionResult> SearchRequests([FromBody] SearchRequestsModel model)
        {
            try
            {
                var requests = await _buyerRequestService.SearchRequestsAsync(model);
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("recommended")]
        public async Task<IActionResult> GetRecommendedRequests()
        {
            try
            {
                var userId = _authService.getUserId();
                var requests = await _buyerRequestService.GetRecommendedRequestsAsync(userId);
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{requestId}/attachments")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddAttachment(string requestId, [FromForm] AddAttachmentModel model)
        {
            try
            {
                // Validate model
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (model.File == null || model.File.Length == 0)
                    return BadRequest(new { message = "File is required" });

                var userId = _authService.getUserId();
                var result = await _buyerRequestService.AddRequestAttachmentAsync(requestId, userId, model.File);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Attachment added successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{requestId}/attachments")]
        public async Task<IActionResult> GetAttachments(string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var attachments = await _buyerRequestService.GetRequestAttachmentsAsync(requestId, userId);
                return Ok(attachments);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{requestId}/attachments/{attachmentId}")]
        public async Task<IActionResult> DeleteAttachment(string requestId, string attachmentId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _buyerRequestService.DeleteRequestAttachmentAsync(requestId, attachmentId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Attachment deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{requestId}/packages")]
        public async Task<IActionResult> AddPackage(string requestId, [FromBody] AddPackageModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _buyerRequestService.AddRequestPackageAsync(requestId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Package added successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{requestId}/packages")]
        public async Task<IActionResult> GetPackages(string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var packages = await _buyerRequestService.GetRequestPackagesAsync(requestId, userId);
                return Ok(packages);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{requestId}/packages/{packageId}")]
        public async Task<IActionResult> UpdatePackage(string requestId, string packageId, [FromBody] UpdatePackageModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _buyerRequestService.UpdateRequestPackageAsync(requestId, packageId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Package updated successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{requestId}/packages/{packageId}")]
        public async Task<IActionResult> DeletePackage(string requestId, string packageId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _buyerRequestService.DeleteRequestPackageAsync(requestId, packageId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Package deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{requestId}/analytics")]
        public async Task<IActionResult> GetRequestAnalytics(string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var analytics = await _buyerRequestService.GetRequestAnalyticsAsync(requestId, userId);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
