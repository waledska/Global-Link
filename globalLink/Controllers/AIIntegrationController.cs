using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AIIntegrationController : ControllerBase
    {
        private readonly IAIIntegrationService _aiService;

        public AIIntegrationController(IAIIntegrationService aiService)
        {
            _aiService = aiService;
        }

        // 1. Validate Identity Card - Check if it's a real Egyptian identity card
        [HttpPost("identity-card/validate")]
        public async Task<IActionResult> ValidateIdentityCard([FromBody] ValidateIdentityCardModel model)
        {
            try
            {
                var result = await _aiService.ValidateIdentityCardAsync(model.IdentityCardImageUrl, model.Country);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 2. Verify Face Match - Check if user photo matches the person in identity card
        [HttpPost("face/verify-match")]
        public async Task<IActionResult> VerifyFaceMatch([FromBody] VerifyFaceMatchModel model)
        {
            try
            {
                var result = await _aiService.VerifyFaceMatchAsync(model.UserPhotoUrl, model.IdentityCardImageUrl);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 3. Extract Data from Identity Card - Get name and other data from the card
        [HttpPost("identity-card/extract-data")]
        public async Task<IActionResult> ExtractDataFromIdentityCard([FromBody] ProcessDocumentModel model)
        {
            try
            {
                var result = await _aiService.ExtractDataFromIdentityCardAsync(model.DocumentImageUrl);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }

    // Model classes for the 3 AI functions
    public class ValidateIdentityCardModel
    {
        public string IdentityCardImageUrl { get; set; } = default!;
        public string Country { get; set; } = "Egypt";
    }

    public class VerifyFaceMatchModel
    {
        public string UserPhotoUrl { get; set; } = default!;
        public string IdentityCardImageUrl { get; set; } = default!;
    }

    public class ProcessDocumentModel
    {
        public string DocumentImageUrl { get; set; } = default!;
    }
}
