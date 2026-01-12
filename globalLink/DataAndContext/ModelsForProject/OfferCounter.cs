using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public enum CounterOfferStatus
    {
        Pending = 0,
        Accepted = 1,
        Rejected = 2
    }

    public class OfferCounter : Entity
    {
        public Guid OfferId { get; set; }
        public string ByUserId { get; set; } = default!;
        public decimal Price { get; set; }
        public string? Message { get; set; }
        public CounterOfferStatus Status { get; set; } = CounterOfferStatus.Pending;
        
        // Navigation properties
        public Offer Offer { get; set; } = default!;
        public ApplicationUser ByUser { get; set; } = default!;
    }
}
