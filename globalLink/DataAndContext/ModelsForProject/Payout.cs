using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class Payout : Entity
    {
        public Guid EscrowTransactionId { get; set; }
        public string TravelerId { get; set; } = default!;
        public decimal Amount { get; set; }
        public string? PayoutProcessorRef { get; set; }
        public string? BankAccountId { get; set; }
        public string? TransferId { get; set; }
        public string Status { get; set; } = "Pending"; // Pending/Processing/Sent/Failed
        public DateTime? CompletedAt { get; set; } // For services compatibility
        public DateTime? ProcessedAt { get; set; }
        public string? FailureReason { get; set; }
        
        // Navigation properties
        public EscrowTransaction EscrowTransaction { get; set; } = default!;
        public ApplicationUser Traveler { get; set; } = default!;
    }
}
