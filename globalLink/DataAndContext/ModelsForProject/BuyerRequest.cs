using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class BuyerRequest : Entity
    {
        public string BuyerId { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!; // Electronics, Documents, Apparel, Books, Art, Fragile...

        public decimal ItemValue { get; set; }            // declared value
        public string FromCountry { get; set; } = default!;
        public string FromCity { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public string ToCity { get; set; } = default!;
        public DateTime? TargetArrivalDate { get; set; }
        public decimal? BudgetMax { get; set; }
        public string Urgency { get; set; } = "Normal";
        public RequestStatus Status { get; set; } = RequestStatus.Open;
        public string? ImageUrl { get; set; } // Image URL for the request
        public bool IsDeleted { get; set; } = false;

        // NEW — quick summary fields (even if you also add detailed Packages)
        public int? TotalPackages { get; set; }                 // quick count for matching/filters
        public decimal? EstimatedTotalWeightKg { get; set; }    // rough total for matching
        public bool? IsFragile { get; set; }                    // overall flag
        public string? BatteryType { get; set; }                // None/Li-ion/etc. (string for flexibility)

        public ICollection<RequestAttachment> Attachments { get; set; } = new List<RequestAttachment>();

        // NEW — if you add the detailed Package entity (below)
        public ICollection<Package> Packages { get; set; } = new List<Package>();
        
        // Navigation properties
        public ApplicationUser Buyer { get; set; } = default!;
        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
        public ICollection<Match> Matches { get; set; } = new List<Match>();
    }
}
