using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class EscrowTransaction : Entity
    {
        public Guid MatchId { get; set; }
        public string BuyerId { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        public decimal AgreedPrice { get; set; }
        public decimal PlatformFee { get; set; }
        public string PaymentProcessor { get; set; } = "Card";
        public string? PaymentIntentId { get; set; }
        public string? PaymentMethodId { get; set; }
        public string Status { get; set; } = "Initialized"; // Initialized/Authorized/Held/Released/Refunded/Disputed
        public string? Notes { get; set; } // For services compatibility
        public DateTime? CompletedAt { get; set; } // For services compatibility
        public DateTime? ReleasedAt { get; set; }
        public DateTime? RefundedAt { get; set; }
        public string? RefundReason { get; set; }
        
        // Navigation properties
        public Match Match { get; set; } = default!;
        public ApplicationUser Buyer { get; set; } = default!;
        public ApplicationUser Traveler { get; set; } = default!;
    }
}
