using System;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class PaymentMethod : Entity
    {
        public string UserId { get; set; } = default!;
        public string CardNumber { get; set; } = default!; // Full card number (simulated - for demo only!)
        public string CardHolderName { get; set; } = default!;
        public string ExpirationMonth { get; set; } = default!; // MM
        public string ExpirationYear { get; set; } = default!; // YYYY
        public string Cvv { get; set; } = default!; // For simulation only
        public bool IsDefault { get; set; } = false;
        
        // Navigation
        public ApplicationUser User { get; set; } = default!;
    }
}
