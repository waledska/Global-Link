using globalLink.DataAndContext.ModelsForProject;
using System.ComponentModel.DataAnnotations;

namespace globalLink.vModels
{
    public class CreateRequestModel
    {
        [Required(ErrorMessage = "Title is required")]
        [MinLength(1, ErrorMessage = "Title cannot be empty")]
        public string Title { get; set; } = default!;
        
        public string? Description { get; set; }
        
        public string? Category { get; set; }
        
        public decimal? ItemValue { get; set; }
        
        [Required(ErrorMessage = "From country is required")]
        [MinLength(1, ErrorMessage = "From country cannot be empty")]
        public string FromCountry { get; set; } = default!;
        
        [Required(ErrorMessage = "From city is required")]
        [MinLength(1, ErrorMessage = "From city cannot be empty")]
        public string FromCity { get; set; } = default!;
        
        [Required(ErrorMessage = "To country is required")]
        [MinLength(1, ErrorMessage = "To country cannot be empty")]
        public string ToCountry { get; set; } = default!;
        
        [Required(ErrorMessage = "To city is required")]
        [MinLength(1, ErrorMessage = "To city cannot be empty")]
        public string ToCity { get; set; } = default!;
        
        public DateTime? TargetArrivalDate { get; set; }
        public decimal? BudgetMax { get; set; }
        
        // Summary fields
        public decimal? EstimatedTotalWeightKg { get; set; }
        public bool? IsFragile { get; set; }
        
        // Image upload
        public IFormFile? Image { get; set; }
    }

    public class UpdateRequestModel
    {
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = default!;
        
        public string? Description { get; set; }
        public string? Category { get; set; }
        public decimal? ItemValue { get; set; }
        
        [Required(ErrorMessage = "FromCountry is required")]
        public string FromCountry { get; set; } = default!;
        
        [Required(ErrorMessage = "FromCity is required")]
        public string FromCity { get; set; } = default!;
        
        [Required(ErrorMessage = "ToCountry is required")]
        public string ToCountry { get; set; } = default!;
        
        [Required(ErrorMessage = "ToCity is required")]
        public string ToCity { get; set; } = default!;
        
        public DateTime? TargetArrivalDate { get; set; }
        public decimal? BudgetMax { get; set; }
        public string? Urgency { get; set; }
        
        // Summary fields
        public int? TotalPackages { get; set; }
        public decimal? EstimatedTotalWeightKg { get; set; }
        public bool? IsFragile { get; set; }
        public string? BatteryType { get; set; }
        
        // Image upload
        public IFormFile? Image { get; set; }
    }

    public class RequestDetailsModel
    {
        public string Id { get; set; } = default!;
        public string BuyerId { get; set; } = default!;
        public string BuyerName { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!;
        public decimal ItemValue { get; set; }
        public string FromCountry { get; set; } = default!;
        public string FromCity { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public string ToCity { get; set; } = default!;
        public DateTime? TargetArrivalDate { get; set; }
        public decimal? BudgetMax { get; set; }
        public string Urgency { get; set; } = default!;
        public RequestStatus Status { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Summary fields
        public int? TotalPackages { get; set; }
        public decimal? EstimatedTotalWeightKg { get; set; }
        public bool? IsFragile { get; set; }
        public string? BatteryType { get; set; }
        
        // Related data
        public IEnumerable<AttachmentModel> Attachments { get; set; } = new List<AttachmentModel>();
        public IEnumerable<PackageModel> Packages { get; set; } = new List<PackageModel>();
        public IEnumerable<OfferSummaryModel> Offers { get; set; } = new List<OfferSummaryModel>();
        public MatchModel? Match { get; set; }
        
        // Photos array - combines main ImageUrl and image attachments for easy frontend access
        public List<ItemPhotoModel> Photos { get; set; } = new List<ItemPhotoModel>();
    }

    public class RequestSummaryModel
    {
        public string Id { get; set; } = default!;
        public string BuyerId { get; set; } = default!;
        public string BuyerName { get; set; } = default!;
        public string? BuyerAvatarUrl { get; set; }
        public decimal BuyerRating { get; set; }
        public string Title { get; set; } = default!;
        public string Category { get; set; } = default!;
        public decimal ItemValue { get; set; }
        public string? ImageUrl { get; set; }
        
        // Location fields - complete route information
        public string FromCountry { get; set; } = default!;
        public string FromCity { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public string ToCity { get; set; } = default!;
        
        // Request details
        public string Description { get; set; } = default!;
        public DateTime? TargetArrivalDate { get; set; }
        public decimal? BudgetMax { get; set; }
        public string Urgency { get; set; } = default!;
        
        // Package summary fields
        public int? TotalPackages { get; set; }
        public decimal? EstimatedTotalWeightKg { get; set; }
        public bool? IsFragile { get; set; }
        public string? BatteryType { get; set; }
        
        // Status and metadata
        public RequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int OfferCount { get; set; }
        public bool HasMatch { get; set; }
    }

    public class SearchRequestsModel
    {
        public string? FromCountry { get; set; }
        public string? ToCountry { get; set; }
        public string? Category { get; set; }
        public decimal? MinBudget { get; set; }
        public decimal? MaxBudget { get; set; }
        public string? Urgency { get; set; }
        public DateTime? MinDate { get; set; }
        public DateTime? MaxDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }

    public class AttachmentModel
    {
        public string Id { get; set; } = default!;
        public string FileName { get; set; } = default!;
        public string FileUrl { get; set; } = default!;
        public string FileType { get; set; } = default!;
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class AddAttachmentModel
    {
        [Required(ErrorMessage = "File is required")]
        public IFormFile File { get; set; } = default!;
    }

    public class PackageModel
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal WeightKg { get; set; }
        public decimal LengthCm { get; set; }
        public decimal WidthCm { get; set; }
        public decimal HeightCm { get; set; }
        public decimal DeclaredValue { get; set; }
        public string Category { get; set; } = default!;
        public string? BatteryType { get; set; }
    }

    public class AddPackageModel
    {
        public string Title { get; set; } = default!;
        
        public string Description { get; set; } = default!;
        
        public int Quantity { get; set; } = 1;
        
        public decimal WeightKg { get; set; }
        
        public decimal LengthCm { get; set; }
        
        public decimal WidthCm { get; set; }
        
        public decimal HeightCm { get; set; }
        
        public decimal DeclaredValue { get; set; }
        
        public string Category { get; set; } = default!;
        
        public string? BatteryType { get; set; }
    }

    public class UpdatePackageModel
    {
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal WeightKg { get; set; }
        public decimal LengthCm { get; set; }
        public decimal WidthCm { get; set; }
        public decimal HeightCm { get; set; }
        public decimal DeclaredValue { get; set; }
        public string Category { get; set; } = default!;
        public string? BatteryType { get; set; }
    }

    public class OfferSummaryModel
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
        
        // Common
        public decimal Price { get; set; }
        public string? Message { get; set; }
        public OfferStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CounterOfferCount { get; set; }
        
        // Related request details (for buyer offers on trips)
        public RequestSummaryModel? Request { get; set; }
        
        // Related trip details (for traveler offers on requests)
        public TripSummaryModel? Trip { get; set; }
    }

    public class MatchModel
    {
        public string Id { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        public string TravelerName { get; set; } = default!;
        public string OfferId { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? ReceiveOtpVerifiedAtUtc { get; set; }
        public DateTime? DeliveryOtpVerifiedAtUtc { get; set; }
    }

    public class RequestAnalyticsModel
    {
        public int TotalViews { get; set; }
        public int TotalOffers { get; set; }
        public int PendingOffers { get; set; }
        public int AcceptedOffers { get; set; }
        public int RejectedOffers { get; set; }
        public decimal AverageOfferPrice { get; set; }
        public decimal HighestOfferPrice { get; set; }
        public decimal LowestOfferPrice { get; set; }
        public TimeSpan AverageResponseTime { get; set; }
    }
}
