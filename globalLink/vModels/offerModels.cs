using globalLink.DataAndContext.ModelsForProject;
using System.ComponentModel.DataAnnotations;

namespace globalLink.vModels
{
    // For TRAVELERS to offer on BUYER REQUESTS (existing flow)
    public class CreateOfferModel
    {
        // RequestId comes from URL path, not body!
        
        [Required(ErrorMessage = "TravelerTripId is required. You must specify which trip you'll use to deliver this request.")]
        public string TravelerTripId { get; set; } = default!;
        
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        
        public string? Message { get; set; }
    }
    
    // For BUYERS to offer on TRAVELER TRIPS (NEW flow)
    public class CreateBuyerOfferModel
    {
        // TravelerTripId comes from URL path, not body!
        
        [Required(ErrorMessage = "RequestId is required. You must specify which request you want the traveler to ship.")]
        [System.Text.Json.Serialization.JsonPropertyName("requestId")]
        public string RequestId { get; set; } = default!;
        
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        
        public string? Message { get; set; }
    }

    public class UpdateOfferModel
    {
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        
        public string? Message { get; set; }
    }

    public class OfferDetailsModel
    {
        public string Id { get; set; } = default!;
        public OfferType Type { get; set; }  // TravelerOffer or BuyerOffer
        
        // For traveler offers
        public string? RequestId { get; set; }
        public string? RequestTitle { get; set; }
        public string? TravelerId { get; set; }
        public string? TravelerName { get; set; }
        
        // For buyer offers
        public string? TravelerTripId { get; set; }
        public string? BuyerId { get; set; }
        public string? BuyerName { get; set; }
        
        // Common fields
        public string? TripId { get; set; }  // Trip involved (either way)
        public decimal Price { get; set; }
        public string? Message { get; set; }
        public OfferStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Related data
        public IEnumerable<CounterOfferModel> CounterOffers { get; set; } = new List<CounterOfferModel>();
        public IEnumerable<OfferMessageModel> Messages { get; set; } = new List<OfferMessageModel>();
        public RequestSummaryModel? Request { get; set; }
        public TripSummaryModel? Trip { get; set; }
    }

    public class CreateCounterOfferModel
    {
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        
        public string? Message { get; set; }
    }

    public class CounterOfferModel
    {
        public string Id { get; set; } = default!;
        public string OfferId { get; set; } = default!;
        public string ByUserId { get; set; } = default!;
        public string ByUserName { get; set; } = default!;
        public decimal Price { get; set; }
        public string? Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public CounterOfferStatus Status { get; set; }
    }

    public class SendMessageModel
    {
        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; } = default!;
    }

    public class OfferMessageModel
    {
        public string Id { get; set; } = default!;
        public string OfferId { get; set; } = default!;
        public string FromUserId { get; set; } = default!;
        public string FromUserName { get; set; } = default!;
        public string Message { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }

    public class OfferAnalyticsModel
    {
        public int TotalOffers { get; set; }
        public int AcceptedOffers { get; set; }
        public int RejectedOffers { get; set; }
        public int PendingOffers { get; set; }
        public int WithdrawnOffers { get; set; }
        public decimal AverageOfferPrice { get; set; }
        public decimal HighestOfferPrice { get; set; }
        public decimal LowestOfferPrice { get; set; }
        public decimal TotalEarnings { get; set; }
        public TimeSpan AverageResponseTime { get; set; }
        public int CounterOfferCount { get; set; }
        public int AcceptedCounterOffers { get; set; }
        public int RejectedCounterOffers { get; set; }
        public int PendingCounterOffers { get; set; }
    }

    public class AcceptOfferResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public MatchSummaryModel? Match { get; set; }
        public string? OfferId { get; set; }  // Include offerId so buyer can get match later
        public string? BuyerId { get; set; }   // Include buyerId to indicate who should pay
    }
}
