using System.ComponentModel.DataAnnotations;

namespace globalLink.vModels
{
    // Enhanced registration models for GlobalLink
    public class RegisterBuyerModel
    {
        [Required]
        public string FirstName { get; set; } = default!;

        [Required]
        public string LastName { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = default!;

        [Required]
        public string ConfirmPassword { get; set; } = default!;

        [Required]
        public string OtpForEmailConfirmation { get; set; } = default!;

        // Buyer-specific data
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        
        [Required]
        public string City { get; set; } = default!;
        
        [Required]
        public string Country { get; set; } = default!;
    }

    public class RegisterTravelerModel
    {
        [Required]
        public string FirstName { get; set; } = default!;

        [Required]
        public string LastName { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = default!;

        [Required]
        public string ConfirmPassword { get; set; } = default!;

        [Required]
        public string OtpForEmailConfirmation { get; set; } = default!;

        // Buyer data (inherited)
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        
        [Required]
        public string City { get; set; } = default!;
        
        [Required]
        public string Country { get; set; } = default!;

        // Traveler-specific data - Images for future AI verification
        [Required]
        public IFormFile IdentityCardImage { get; set; } = default!;

        [Required]
        public IFormFile PassportImage { get; set; } = default!;

        [Required]
        public IFormFile UserPhoto { get; set; } = default!;

        // Note: AI verification will be implemented in the future
        // The system will automatically verify:
        // - Identity card validity
        // - Face match between user photo and identity card
        // - Extract data from identity documents
    }

    public class SwitchToTravelerModel
    {
        [Required]
        public IFormFile IdentityCardImage { get; set; } = default!;

        [Required]
        public IFormFile PassportImage { get; set; } = default!;

        [Required]
        public IFormFile UserPhoto { get; set; } = default!;

        // Note: AI verification will be implemented in the future
    }

    public class SendOtpModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;
    }

    public class VerifyOtpModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string Otp { get; set; } = default!;
    }

    public class ResetPasswordModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string Otp { get; set; } = default!;

        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; } = default!;

        [Required]
        public string ConfirmNewPassword { get; set; } = default!;
    }

    public class LoginModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string Password { get; set; } = default!;
    }

    public class AuthResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = default!;
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public UserProfileModel? User { get; set; }
        public string[]? Errors { get; set; }
    }

    public class OtpResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = default!;
        public string? Otp { get; set; } // For testing purposes only
        public DateTime ExpiresAt { get; set; }
    }


    public class SwitchModeModel
    {
        [Required]
        public string Mode { get; set; } = default!; // "Buyer" or "Traveler"
    }

    public class SwitchModeResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = default!;
        public string? NewMode { get; set; }
        public bool RequiresAdditionalData { get; set; }
        public string[]? RequiredFields { get; set; }
    }
}
