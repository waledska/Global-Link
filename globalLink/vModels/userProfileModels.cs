using System.ComponentModel.DataAnnotations;
using globalLink.DataAndContext.ModelsForProject;

namespace globalLink.vModels
{
    public class UserProfileModel
    {
        public string Id { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string? AvatarUrl { get; set; }
        public bool IsBuyerEnabled { get; set; }
        public bool IsTravelerEnabled { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public string ActiveMode { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public IEnumerable<UserAddressModel> Addresses { get; set; } = new List<UserAddressModel>();
        public IEnumerable<UserLanguageModel> Languages { get; set; } = new List<UserLanguageModel>();
        public IEnumerable<UserIdentityDocModel> IdentityDocs { get; set; } = new List<UserIdentityDocModel>();
    }

    public class UpdateUserProfileModel
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public IFormFile? Avatar { get; set; }
    }

    public class UserAddressModel
    {
        public string Id { get; set; } = default!;
        public string Label { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Line1 { get; set; } = default!;
        public string? Line2 { get; set; }
        public string? PostalCode { get; set; }
        public bool IsDefault { get; set; }
    }

    public class AddAddressModel
    {
        public string Label { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Line1 { get; set; } = default!;
        public string? Line2 { get; set; }
        public string? PostalCode { get; set; }
        public bool IsDefault { get; set; } = false;
    }

    public class UpdateAddressModel
    {
        public string Label { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Line1 { get; set; } = default!;
        public string? Line2 { get; set; }
        public string? PostalCode { get; set; }
        public bool IsDefault { get; set; }
    }

    public class UserLanguageModel
    {
        public string Id { get; set; } = default!;
        public string LanguageCode { get; set; } = default!;
        public string? Fluency { get; set; }
    }

    public class AddLanguageModel
    {
        [Required]
        [StringLength(10, ErrorMessage = "Language code must not exceed 10 characters")]
        public string LanguageCode { get; set; } = default!;
        
        [Required]
        [StringLength(32, ErrorMessage = "Fluency must not exceed 32 characters")]
        public string Fluency { get; set; } = default!;
    }

    public class UpdateLanguageModel
    {
        [Required]
        [StringLength(10, ErrorMessage = "Language code must not exceed 10 characters")]
        public string LanguageCode { get; set; } = default!;
        
        [Required]
        [StringLength(32, ErrorMessage = "Fluency must not exceed 32 characters")]
        public string Fluency { get; set; } = default!;
    }

    public class UserIdentityDocModel
    {
        public string Id { get; set; } = default!;
        public string DocumentType { get; set; } = default!;
        public string DocumentNumber { get; set; } = default!;
        public string FrontImageUrl { get; set; } = default!;
        public string? BackImageUrl { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }

    public class AddIdentityDocModel
    {
        public string DocumentType { get; set; } = default!;
        public string? DocumentNumber { get; set; }
        public IFormFile? FrontImage { get; set; } // 🆕
        public IFormFile? BackImage { get; set; }  // 🆕
    }

    public class UpdateIdentityDocModel
    {
        public string DocumentType { get; set; } = default!;
        public string? DocumentNumber { get; set; }
        public IFormFile? FrontImage { get; set; }
        public IFormFile? BackImage { get; set; }
        public IFormFile? UserPhoto { get; set; } // Required for IdentityCard verification
    }

    public class UserStatsModel
    {
        public int TotalRequests { get; set; }
        public int CompletedDeliveries { get; set; }
        public int ActiveTrips { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal AverageRating { get; set; }
        public int TotalRatings { get; set; }
    }

    public class UserRatingModel
    {
        public string Id { get; set; } = default!;
        public string FromUserName { get; set; } = default!;
        public string RoleContext { get; set; } = default!;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AvatarUploadModel
    {
        [Required]
        public IFormFile Avatar { get; set; } = default!;
    }
}
