using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{

    public enum DeliveryEventType
    {
        InboundLabelCreated,
        InboundInTransit,
        InboundDelivered,     // delivered to traveler's receive address
        DepartedOrigin,       // traveler departed
        ArrivedDestination,   // traveler arrived destination country/city
        InTransit,            // in transit
        OutForDelivery,       // on the way to buyer
        Delivered,            // final delivery confirmed
        Completed,            // completed
        Issue                 // any problem
    }


    public class DeliveryEvent : Entity
    {
        public Guid MatchId { get; set; }                        // FK -> Match
        public DeliveryEventType Type { get; set; } = DeliveryEventType.InboundInTransit;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public string? Message { get; set; }                     // free text (e.g., "UPS left at door")
        public string? LocationText { get; set; }                // "Berlin, DE", "Cairo Airport", etc.
        public string? EvidenceUrl { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
