using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserProfileService _userProfileService;
        private readonly IAIIntegrationService _aiService;

        public AuthController(IAuthService authService, IUserProfileService userProfileService, IAIIntegrationService aiService)
        {
            _authService = authService;
            _userProfileService = userProfileService;
            _aiService = aiService;
        }

        // ---------------- LOGIN ----------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
                    return BadRequest(new { message = "Email and password are required" });

                var result = await _authService.LoginAsync(model);
                return result.IsSuccess ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- LOGOUT ----------------
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var result = await _authService.LogoutAsync();
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- OTP REGISTRATION ----------------
        [HttpPost("send-otp-registration")]
        public async Task<IActionResult> SendOtpForRegistration([FromBody] SendOtpModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Email))
                    return BadRequest(new { message = "Email is required" });

                var result = await _authService.SendOtpForRegistrationAsync(model);
                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        isSuccess = true,
                        message = result.Message,
                        otp = "xxxxxx",
                        expiresAt = result.ExpiresAt
                    });
                }

                return BadRequest(new { isSuccess = false, message = result.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- REGISTER BUYER ----------------
        [HttpPost("register-buyer")]
        public async Task<IActionResult> RegisterBuyer([FromBody] RegisterBuyerModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Invalid request body" });

                // Validate required fields
                if (string.IsNullOrWhiteSpace(model.Country))
                    return BadRequest(new { message = "Country is required" });

                if (string.IsNullOrWhiteSpace(model.City))
                    return BadRequest(new { message = "City is required" });

                var result = await _authService.RegisterBuyerAsync(model);
                return result.IsSuccess ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- REGISTER TRAVELER ----------------
        [HttpPost("register-traveler")]
        public async Task<IActionResult> RegisterTraveler([FromForm] RegisterTravelerModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Invalid request body" });

                // Validate required fields
                if (string.IsNullOrWhiteSpace(model.Country))
                    return BadRequest(new { message = "Country is required" });

                if (string.IsNullOrWhiteSpace(model.City))
                    return BadRequest(new { message = "City is required" });

                var result = await _authService.RegisterTravelerAsync(model);
                return result.IsSuccess ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- PASSWORD RESET ----------------
        [HttpPost("send-otp-password-reset")]
        public async Task<IActionResult> SendOtpForPasswordReset([FromBody] SendOtpModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Email))
                    return BadRequest(new { message = "Email is required" });

                var result = await _authService.SendOtpForPasswordResetAsync(model);
                return result.IsSuccess ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Email))
                    return BadRequest(new { message = "Invalid request data" });

                var result = await _authService.ResetPasswordAsync(model);
                return string.IsNullOrEmpty(result)
                    ? Ok(new { message = "Password reset successfully" })
                    : BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- MODE SWITCHING ----------------
        [HttpPost("switch-to-buyer")]
        [Authorize]
        public async Task<IActionResult> SwitchToBuyerMode()
        {
            try
            {
                var userId = _authService.getUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated" });

                var result = await _userProfileService.SwitchToBuyerModeAsync(userId);
                return string.IsNullOrEmpty(result)
                    ? Ok(new { message = "Switched to buyer mode successfully", newMode = "Buyer" })
                    : BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("switch-to-traveler")]
        [Authorize]
        public async Task<IActionResult> SwitchToTravelerMode([FromForm] SwitchToTravelerModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated" });

                var result = await _userProfileService.SwitchToTravelerModeAsync(userId, model);

                if (string.IsNullOrEmpty(result))
                {
                    // Fetch user profile with identity documents to return image URLs
                    var userProfile = await _userProfileService.GetUserProfileAsync(userId);
                    return Ok(new
                    {
                        message = "Switched to traveler mode successfully",
                        newMode = "Traveler",
                        identityDocuments = userProfile.IdentityDocs
                    });
                }

                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- PROFILE ----------------
        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetUserProfile()
        {
            try
            {
                var userId = _authService.getUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated" });

                var profile = await _userProfileService.GetUserProfileAsync(userId);
                return Ok(profile);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateUserProfile([FromForm] UpdateUserProfileModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated" });

                var result = await _userProfileService.UpdateUserProfileAsync(userId, model);
                return string.IsNullOrEmpty(result)
                    ? Ok(new { message = "Profile updated successfully" })
                    : BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- AI INTEGRATION ----------------
        [HttpPost("validate-identity-card")]
        [Authorize]
        public async Task<IActionResult> ValidateIdentityCard([FromBody] ValidateIdentityCardModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.IdentityCardImageUrl))
                    return BadRequest(new { message = "Identity card image is required" });

                var result = await _aiService.ValidateIdentityCardAsync(model.IdentityCardImageUrl, model.Country);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("verify-face-match")]
        [Authorize]
        public async Task<IActionResult> VerifyFaceMatch([FromBody] VerifyFaceMatchModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.UserPhotoUrl) || string.IsNullOrWhiteSpace(model.IdentityCardImageUrl))
                    return BadRequest(new { message = "Photo and ID are required" });

                var result = await _aiService.VerifyFaceMatchAsync(model.UserPhotoUrl, model.IdentityCardImageUrl);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("extract-identity-data")]
        [Authorize]
        public async Task<IActionResult> ExtractIdentityData([FromBody] ProcessDocumentModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.DocumentImageUrl))
                    return BadRequest(new { message = "Document image is required" });

                var result = await _aiService.ExtractDataFromIdentityCardAsync(model.DocumentImageUrl);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- ROLE MANAGEMENT ----------------
        [HttpPost("add-admin-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddAdminRole([FromBody] AddRoleModel model)
        {
            try
            {
                var result = await _authService.AddRoleAdminToUserAsync(model.Email);
                return string.IsNullOrEmpty(result)
                    ? Ok(new { message = "Admin role added successfully" })
                    : BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("remove-admin-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveAdminRole([FromBody] AddRoleModel model)
        {
            try
            {
                var result = await _authService.RemoveRoleAdminFromUserAsync(model.Email);
                return string.IsNullOrEmpty(result)
                    ? Ok(new { message = "Admin role removed successfully" })
                    : BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user-roles")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserRoles([FromQuery] string email)
        {
            try
            {
                var roles = await _authService.GetUserRolesAsync(email);
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class AddRoleModel
    {
        public string Email { get; set; } = default!;
    }
}
