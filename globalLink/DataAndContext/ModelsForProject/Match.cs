using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{

    public class Match : Entity
    {
        // For matches from traveler offers on buyer requests
        public Guid? RequestId { get; set; }                   // FK -> BuyerRequest (nullable)
        
        // For matches from buyer offers on traveler trips
        public Guid? TravelerTripId { get; set; }             // FK -> TravelerTrip (nullable)
        
        // Common fields - always set
        public string BuyerId { get; set; } = default!;        // FK -> ApplicationUser (buyer)
        public string TravelerId { get; set; } = default!;     // FK -> ApplicationUser (traveler)
        public Guid OfferId { get; set; }                      // FK -> Offer
        public string Status { get; set; } = "Created";        // Created/Paid/ItemReceived/PlaneArrived/Delivered/Completed/Cancelled

        // Order tracking timestamps
        public DateTime? PaidAt { get; set; }                  // When buyer paid
        public DateTime? ItemReceivedAt { get; set; }          // When traveler received item
        public DateTime? PlaneArrivedAt { get; set; }          // When plane arrived at destination
        public DateTime? DeliveredAt { get; set; }             // When item delivered to buyer
        public DateTime? CompletedAt { get; set; }             // When money sent to traveler

        // OTP for delivery confirmation (buyer receives from traveler)
        public string? ReceiveOtpCode { get; set; }            // 6-digit code
        public DateTime? ReceiveOtpGeneratedAtUtc { get; set; } // When OTP was generated
        public DateTime? ReceiveOtpVerifiedAtUtc { get; set; }  // When OTP was verified

        // Navigation properties
        public ICollection<Dispute> Disputes { get; set; } = new List<Dispute>();
        public BuyerRequest? Request { get; set; }                              // For traveler offer matches
        public TravelerTrip? Trip { get; set; }                                 // For buyer offer matches
        public ApplicationUser Buyer { get; set; } = default!;                  // Always set
        public ApplicationUser Traveler { get; set; } = default!;               // Always set
        public Offer Offer { get; set; } = default!;
        public ICollection<EscrowTransaction> EscrowTransactions { get; set; } = new List<EscrowTransaction>();
    }
}
