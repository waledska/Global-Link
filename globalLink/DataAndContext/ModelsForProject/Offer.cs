using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class Offer : Entity
    {
        // For Traveler Offers on Buyer Requests
        public Guid? RequestId { get; set; }                    // Nullable - set when traveler offers on buyer request
        public string? TravelerId { get; set; }                 // Nullable - set when traveler makes offer
        
        // For Buyer Offers on Traveler Trips
        public Guid? TravelerTripId { get; set; }              // Nullable - set when buyer offers on traveler trip
                                                                 // ALSO used when traveler links their trip to a request offer
        public string? BuyerId { get; set; }                    // Nullable - set when buyer makes offer
        
        // Common fields
        public decimal Price { get; set; }
        public string? Message { get; set; }
        public OfferStatus Status { get; set; } = OfferStatus.Pending;
        public OfferType Type { get; set; }                     // TravelerOffer or BuyerOffer

        public ICollection<OfferCounter> Counters { get; set; } = new List<OfferCounter>();
        
        // Navigation properties
        public BuyerRequest? Request { get; set; }              // For traveler offers
        public ApplicationUser? Traveler { get; set; }          // For traveler offers
        public TravelerTrip? Trip { get; set; }                 // The trip involved (either traveler's trip OR target trip)
        public ApplicationUser? Buyer { get; set; }             // For buyer offers
    }
    
    public enum OfferType
    {
        TravelerOffer = 0,  // Traveler offering to fulfill buyer request
        BuyerOffer = 1      // Buyer offering to purchase from traveler trip
    }
}
