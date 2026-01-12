using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{

    // Enums as strings in DB for readability
    public enum RequestStatus { Draft, Open, Negotiating, Assigned, InProgress, InTransit, Delivered, Completed, Cancelled, Disputed }
    public enum MatchStatus { AwaitingPayment, Paid, ReadyForPickup, InTransit, Arrived, Delivered, Completed, Disputed, Cancelled }
    public enum OfferStatus { Pending, BuyerCountered, TravelerCountered, Accepted, Rejected, Withdrawn, Expired }


    // Common base (optional)
    public abstract class Entity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
