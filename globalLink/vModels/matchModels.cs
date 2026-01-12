using globalLink.DataAndContext.ModelsForProject;
using System.ComponentModel.DataAnnotations;

namespace globalLink.vModels
{
    public class MatchDetailsModel
    {
        public string Id { get; set; } = default!;
        
        // Support both match types
        public string? RequestId { get; set; }              // For traveler offer matches
        public string? TravelerTripId { get; set; }         // For buyer offer matches
        public string MatchType { get; set; } = default!;   // "TravelerOffer" or "BuyerOffer"
        public string Title { get; set; } = default!;       // Generic title (request or trip)
        
        public string TravelerId { get; set; } = default!;
        public string TravelerName { get; set; } = default!;
        public string BuyerId { get; set; } = default!;
        public string BuyerName { get; set; } = default!;
        public string OfferId { get; set; } = default!;
        public decimal AgreedPrice { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // OTP for delivery confirmation (buyer receives from traveler)
        public string? ReceiveOtpCode { get; set; }
        public DateTime? ReceiveOtpGeneratedAtUtc { get; set; }
        public DateTime? ReceiveOtpVerifiedAtUtc { get; set; }
        
        // Route information
        public string FromCountry { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public DateTime? ExpectedDeliveryDate { get; set; }
        
        // Related Data
        public RequestSummaryModel? Request { get; set; }   // For traveler offer matches
        public TripSummaryModel? Trip { get; set; }         // For buyer offer matches
        public OfferSummaryModel? Offer { get; set; }
        public EscrowTransactionModel? EscrowTransaction { get; set; }
        public IEnumerable<DisputeModel> Disputes { get; set; } = new List<DisputeModel>();
    }

    public class MatchSummaryModel
    {
        public string Id { get; set; } = default!;
        
        // Support both match types
        public string? RequestId { get; set; }              // For traveler offer matches
        public string? TravelerTripId { get; set; }         // For buyer offer matches
        public string MatchType { get; set; } = default!;   // "TravelerOffer" or "BuyerOffer"
        public string Title { get; set; } = default!;       // Generic title (request or trip)
        
        public string TravelerName { get; set; } = default!;
        public string BuyerName { get; set; } = default!;
        public decimal AgreedPrice { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string FromCountry { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public DateTime? ExpectedDeliveryDate { get; set; }
    }

    public class MatchAnalyticsModel
    {
        public int TotalMatches { get; set; }
        public int ActiveMatches { get; set; }
        public int CompletedMatches { get; set; }
        public int CancelledMatches { get; set; }
        public int DisputedMatches { get; set; }
        public decimal TotalValue { get; set; }
        public decimal AverageDeliveryTime { get; set; }
        public decimal SuccessRate { get; set; }
        public int TotalDisputes { get; set; }
        public int ResolvedDisputes { get; set; }
    }

    public class CreateDisputeModel
    {
        [Required]
        public string Reason { get; set; } = default!;
        [Required]
        public string Description { get; set; } = default!;
        public string? EvidenceUrl { get; set; }
    }

    public class DisputeModel
    {
        public string Id { get; set; } = default!;
        public string MatchId { get; set; } = default!;
        public string RaisedByUserId { get; set; } = default!;
        public string RaisedByName { get; set; } = default!;
        public string Reason { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string? EvidenceUrl { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? Resolution { get; set; }
    }

    public class ResolveDisputeModel
    {
        [Required]
        public string Resolution { get; set; } = default!;
        public string? Notes { get; set; }
    }

    public class EscrowTransactionModel
    {
        public string Id { get; set; } = default!;
        public string MatchId { get; set; } = default!;
        public string BuyerId { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        public decimal AgreedPrice { get; set; }
        public decimal PlatformFee { get; set; }
        public decimal TravelerAmount { get; set; }
        public string Status { get; set; } = default!;
        public string? PaymentIntentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    // Order tracking timeline model
    public class OrderTrackingModel
    {
        public string MatchId { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string CurrentStatus { get; set; } = default!;
        public decimal AgreedPrice { get; set; }
        public string BuyerName { get; set; } = default!;
        public string TravelerName { get; set; } = default!;
        public string FromCountry { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public List<OrderTimelineStep> Timeline { get; set; } = new List<OrderTimelineStep>();
    }

    public class OrderTimelineStep
    {
        public string Status { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public bool IsCompleted { get; set; }
        public bool IsCurrent { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    // Item Details Model for Match
    public class MatchItemDetailsModel
    {
        public string MatchId { get; set; } = default!;
        
        // Buyer and Traveler IDs
        public string BuyerId { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        
        // Buyer and Traveler names
        public string BuyerName { get; set; } = default!;
        public string TravelerName { get; set; } = default!;
        
        // Request Item Details (from BuyerRequest)
        public RequestItemDetailsModel? RequestItemDetails { get; set; }
        
        // Trip Item Details (from TravelerTrip)
        public TripItemDetailsModel? TripItemDetails { get; set; }
    }

    public class RequestItemDetailsModel
    {
        public string RequestId { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!;
        public decimal ItemValue { get; set; }  // Declared Value
        
        // Photos
        public string? MainImageUrl { get; set; }
        public List<ItemPhotoModel> Photos { get; set; } = new List<ItemPhotoModel>();
        
        // Packages (detailed items)
        public List<PackageItemModel> Packages { get; set; } = new List<PackageItemModel>();
        
        // Summary
        public int? TotalPackages { get; set; }
        public decimal? EstimatedTotalWeightKg { get; set; }
        public bool? IsFragile { get; set; }
        public string? BatteryType { get; set; }
    }

    public class TripItemDetailsModel
    {
        public string TripId { get; set; } = default!;
        public string Description { get; set; } = default!;  // Notes field from trip
        public string FromCountry { get; set; } = default!;
        public string FromCity { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public string ToCity { get; set; } = default!;
        public DateTime DepartureDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal CapacityKg { get; set; }
        public decimal AvailableCapacityKg { get; set; }
    }

    public class ItemPhotoModel
    {
        public string Id { get; set; } = default!;
        public string FileName { get; set; } = default!;
        public string FileUrl { get; set; } = default!;
        public string FileType { get; set; } = default!;
    }

    public class PackageItemModel
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal DeclaredValue { get; set; }  // USD value
        public string Dimensions { get; set; } = default!;  // "30cm x 20cm x 10cm" format
        public decimal? WeightKg { get; set; }
        public decimal? LengthCm { get; set; }
        public decimal? WidthCm { get; set; }
        public decimal? HeightCm { get; set; }
        public string? Category { get; set; }
        public bool? IsFragile { get; set; }
        public string? BatteryType { get; set; }
    }

    // Helper class for match status display
    public static class MatchStatusHelper
    {
        public static string GetStatusDisplayText(string status)
        {
            return status switch
            {
                "Created" => "Offer Accepted",
                "Paid" => "Buyer Paid",
                "ItemReceived" => "Traveler Received Item",
                "PlaneArrived" => "Plane Arrived at Destination",
                "Delivered" => "Item Delivered",
                "Completed" => "Money Sent to Traveler",
                "Cancelled" => "Order Cancelled",
                "Refunded" => "Payment Refunded",
                _ => status
            };
        }

        public static string GetStatusDescription(string status)
        {
            return status switch
            {
                "Created" => "The offer has been accepted and match created",
                "Paid" => "Payment has been processed and secured in escrow",
                "ItemReceived" => "Traveler confirmed they received the item",
                "PlaneArrived" => "Traveler's plane has arrived at destination",
                "Delivered" => "Item has been delivered to buyer (OTP verified)",
                "Completed" => "Payment has been transferred to traveler",
                "Cancelled" => "The order has been cancelled",
                "Refunded" => "Payment has been refunded to buyer",
                _ => status
            };
        }

        public static List<string> GetOrderedStatuses()
        {
            return new List<string>
            {
                "Created",        // Offer accepted
                "Paid",           // Buyer paid
                "ItemReceived",   // Traveler received item
                "PlaneArrived",   // Plane arrived
                "Delivered",      // Item delivered (OTP)
                "Completed"       // Money sent to traveler
            };
        }
    }
}
