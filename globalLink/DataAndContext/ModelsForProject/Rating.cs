using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class Rating : Entity
    {
        public string FromUserId { get; set; } = default!;
        public string ToUserId { get; set; } = default!;
        public string RoleContext { get; set; } = default!; // BuyerRatesTraveler / TravelerRatesBuyer
        public Guid? RequestId { get; set; }
        public int Score { get; set; } // 1..5 (overall rating)
        public int Communication { get; set; }
        public int ItemCondition { get; set; }
        public int Timeliness { get; set; }
        public int Professionalism { get; set; }
        public string? Comment { get; set; }
        public BuyerRequest? Request { get; set; }
        
        // Navigation properties
        public ApplicationUser FromUser { get; set; } = default!;
        public ApplicationUser ToUser { get; set; } = default!;
    }
}
