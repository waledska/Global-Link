using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class TravelerTrip : Entity
    {
        public string TravelerId { get; set; } = default!;
        public string FromCountry { get; set; } = default!;
        public string FromCity { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public string ToCity { get; set; } = default!;
        public DateTime DepartureDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal CapacityKg { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; } = "Open"; // Open/Closed
        public bool IsDeleted { get; set; } = false;

        // NEW — where the first-mile parcel will be delivered for the traveler
        public Guid? ReceiveAddressId { get; set; }    // FK -> UserAddress.Id (nullable if not set yet)

        // NEW — availability windows / deadline for receiving before flight
        public DateTime? ReceiveWindowStartUtc { get; set; }
        public DateTime? ReceiveByDeadlineUtc { get; set; }

        // NEW — package acceptance limits
        public decimal? MaxPackageWeightKg { get; set; }
        
        // Navigation properties
        public ApplicationUser Traveler { get; set; } = default!;
        public UserAddress? ReceiveAddress { get; set; }
        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
        public ICollection<Match> Matches { get; set; } = new List<Match>();
    }
}
