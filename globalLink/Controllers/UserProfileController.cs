using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;
        private readonly IAuthService _authService;

        public UserProfileController(IUserProfileService userProfileService, IAuthService authService)
        {
            _userProfileService = userProfileService;
            _authService = authService;
        }

        [HttpPut("avatar")]
        public async Task<IActionResult> UpdateUserAvatar([FromForm] AvatarUploadModel model)
        {
            var userId = _authService.getUserId();
            var result = await _userProfileService.UpdateUserAvatarAsync(userId, model.Avatar);
            return string.IsNullOrEmpty(result)
                ? Ok(new { message = "Avatar updated successfully" })
                : BadRequest(new { message = result });
        }


        [HttpGet("current-mode")]
        public async Task<IActionResult> GetCurrentMode()
        {
            try
            {
                var userId = _authService.getUserId();
                var mode = await _userProfileService.GetCurrentModeAsync(userId);
                return Ok(new { mode });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("addresses")]
        public async Task<IActionResult> AddAddress([FromBody] AddAddressModel model)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(model.Country))
                    return BadRequest(new { message = "Country is required" });

                if (string.IsNullOrWhiteSpace(model.City))
                    return BadRequest(new { message = "City is required" });

                var userId = _authService.getUserId();
                var result = await _userProfileService.AddUserAddressAsync(userId, model);

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Address added successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("addresses")]
        public async Task<IActionResult> GetAddresses()
        {
            try
            {
                var userId = _authService.getUserId();
                var addresses = await _userProfileService.GetUserAddressesAsync(userId);
                return Ok(addresses);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("addresses/{addressId}")]
        public async Task<IActionResult> UpdateAddress(string addressId, [FromBody] UpdateAddressModel model)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(model.Country))
                    return BadRequest(new { message = "Country is required" });

                if (string.IsNullOrWhiteSpace(model.City))
                    return BadRequest(new { message = "City is required" });

                var userId = _authService.getUserId();
                var result = await _userProfileService.UpdateUserAddressAsync(userId, Guid.Parse(addressId), model);

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Address updated successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("addresses/{addressId}")]
        public async Task<IActionResult> DeleteAddress(string addressId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _userProfileService.DeleteUserAddressAsync(userId, Guid.Parse(addressId));

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Address deleted successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("addresses/{addressId}/set-default")]
        public async Task<IActionResult> SetDefaultAddress(string addressId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _userProfileService.SetDefaultAddressAsync(userId, Guid.Parse(addressId));

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Default address updated successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("languages")]
        public async Task<IActionResult> AddLanguage([FromBody] AddLanguageModel model)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(model.LanguageCode))
                    return BadRequest(new { message = "Language code is required" });

                if (string.IsNullOrWhiteSpace(model.Fluency))
                    return BadRequest(new { message = "Fluency is required" });

                // Validate length
                if (model.LanguageCode.Length > 10)
                    return BadRequest(new { message = "Language code must not exceed 10 characters" });

                if (model.Fluency.Length > 32)
                    return BadRequest(new { message = "Fluency must not exceed 32 characters" });

                var userId = _authService.getUserId();
                var result = await _userProfileService.AddUserLanguageAsync(userId, model);

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Language added successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("languages")]
        public async Task<IActionResult> GetLanguages()
        {
            try
            {
                var userId = _authService.getUserId();
                var languages = await _userProfileService.GetUserLanguagesAsync(userId);
                return Ok(languages);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("languages/{languageId}")]
        public async Task<IActionResult> UpdateLanguage(string languageId, [FromBody] UpdateLanguageModel model)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(model.LanguageCode))
                    return BadRequest(new { message = "Language code is required" });

                if (string.IsNullOrWhiteSpace(model.Fluency))
                    return BadRequest(new { message = "Fluency is required" });

                // Validate length
                if (model.LanguageCode.Length > 10)
                    return BadRequest(new { message = "Language code must not exceed 10 characters" });

                if (model.Fluency.Length > 32)
                    return BadRequest(new { message = "Fluency must not exceed 32 characters" });

                var userId = _authService.getUserId();
                var result = await _userProfileService.UpdateUserLanguageAsync(userId, Guid.Parse(languageId), model);

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Language updated successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("languages/{languageId}")]
        public async Task<IActionResult> DeleteLanguage(string languageId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _userProfileService.DeleteUserLanguageAsync(userId, Guid.Parse(languageId));

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Language deleted successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("identity-documents")]
        public async Task<IActionResult> AddIdentityDocument([FromForm] AddIdentityDocModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _userProfileService.AddIdentityDocumentAsync(userId, model);

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Identity document added successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("identity-documents")]
        public async Task<IActionResult> GetIdentityDocuments()
        {
            try
            {
                var userId = _authService.getUserId();
                var documents = await _userProfileService.GetUserIdentityDocsAsync(userId);
                return Ok(documents);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update identity document. For IdentityCard updates:
        /// - FrontImage and UserPhoto are required
        /// - AI will verify the identity card validity
        /// - AI will verify face match between UserPhoto and IdentityCard
        /// </summary>
        [HttpPut("identity-documents/{docId}")]
        public async Task<IActionResult> UpdateIdentityDocument(string docId, [FromForm] UpdateIdentityDocModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _userProfileService.UpdateIdentityDocumentAsync(userId, Guid.Parse(docId), model);

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Identity document updated successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Delete identity document.
        /// Note: Travelers cannot delete their IdentityCard - they can only update it.
        /// </summary>
        [HttpDelete("identity-documents/{docId}")]
        public async Task<IActionResult> DeleteIdentityDocument(string docId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _userProfileService.DeleteIdentityDocumentAsync(userId, Guid.Parse(docId));

                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Identity document deleted successfully" });

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetUserStats()
        {
            try
            {
                var userId = _authService.getUserId();
                var stats = await _userProfileService.GetUserStatsAsync(userId);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("ratings")]
        public async Task<IActionResult> GetUserRatings()
        {
            try
            {
                var userId = _authService.getUserId();
                var ratings = await _userProfileService.GetUserRatingsAsync(userId);
                return Ok(ratings);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class UpdateAvatarModel
    {
        public string AvatarUrl { get; set; } = default!;
    }
}
