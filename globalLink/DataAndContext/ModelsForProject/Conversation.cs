using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class Conversation : Entity
    {
        public Guid RequestId { get; set; }
        public string BuyerId { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        
        // Individual deletion tracking
        public bool DeletedByBuyer { get; set; } = false;
        public bool DeletedByTraveler { get; set; } = false;
        public DateTime? DeletedByBuyerAt { get; set; }
        public DateTime? DeletedByTravelerAt { get; set; }
        
        // Navigation properties
        public BuyerRequest Request { get; set; } = default!;
        public ApplicationUser Buyer { get; set; } = default!;
        public ApplicationUser Traveler { get; set; } = default!;
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
