using globalLink.DataAndContext.ModelsForProject;
using Microsoft.AspNetCore.Identity;

namespace globalLink.DataAndContext.ModelsForIdentity
{
    public class ApplicationUser : IdentityUser
    {
        // modify in the properties for the user here!
        // Profile
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string? AvatarUrl { get; set; }

        // Role toggles (single account can act as Buyer or Traveler)
        public bool IsBuyerEnabled { get; set; } = true;
        public bool IsTravelerEnabled { get; set; } = false;

        // Lifecycle / moderation
        public string Status { get; set; } = "Active"; // Active/Suspended
        public string? ActiveMode { get; set; } = "Buyer";   // UI choice, optional .... it is like which active is buyer or traveler
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Your requested field (note: Identity has a built-in token system via UserManager; 
        // this property is optional, but kept per your spec)
        public string? TokenForResettingPass { get; set; }

        // Navigation
        public ICollection<UserAddress> Addresses { get; set; } = new List<UserAddress>();
        public ICollection<UserLanguage> Languages { get; set; } = new List<UserLanguage>();
    }
}
