using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class Dispute : Entity
    {
        public Guid MatchId { get; set; }
        public string RaisedByUserId { get; set; } = default!;
        public string Reason { get; set; } = default!;
        public string Details { get; set; } = default!;
        public string Description { get; set; } = default!; // For services compatibility
        public string EvidenceUrl { get; set; } = default!; // For services compatibility
        public string Status { get; set; } = "Open"; // Open/UnderReview/Resolved/Refunded/Rejected
        public string? Resolution { get; set; }
        public DateTime? ResolvedAt { get; set; }
        
        // Navigation properties
        public Match Match { get; set; } = default!;
        public ApplicationUser RaisedByUser { get; set; } = default!;
    }
}
