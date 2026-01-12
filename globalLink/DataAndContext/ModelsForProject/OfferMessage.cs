using System;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class OfferMessage : Entity
    {
        public Guid OfferId { get; set; }
        public string FromUserId { get; set; } = default!;
        public string Message { get; set; } = default!;
        public bool IsRead { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        
        // Navigation properties
        public Offer Offer { get; set; } = default!;
        public ApplicationUser FromUser { get; set; } = default!;
    }
}
