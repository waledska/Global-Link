using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class UserIdentityDoc : Entity
    {
        public string UserId { get; set; } = default!;
        public string DocumentType { get; set; } = default!;
        public string DocumentNumber { get; set; } = default!;
        public string FrontImageUrl { get; set; } = default!;
        public string? BackImageUrl { get; set; }
        public string Status { get; set; } = "Pending"; // Pending/Verified/Rejected
        public bool IsVerified { get; set; } = false; // For services compatibility
        public DateTime? VerifiedAt { get; set; }
        public string? Notes { get; set; }
    }
}
