using globalLink.DataAndContext.ModelsForProject;
using System.ComponentModel.DataAnnotations;

namespace globalLink.vModels
{
    public class CreateTripModel
    {
        [Required(ErrorMessage = "FromCountry is required")]
        public string FromCountry { get; set; } = default!;
        
        [Required(ErrorMessage = "FromCity is required")]
        public string FromCity { get; set; } = default!;
        
        [Required(ErrorMessage = "ToCountry is required")]
        public string ToCountry { get; set; } = default!;
        
        [Required(ErrorMessage = "ToCity is required")]
        public string ToCity { get; set; } = default!;
        
        public DateTime DepartureDate { get; set; }
        
        [Required(ErrorMessage = "ReturnDate is required")]
        public DateTime? ReturnDate { get; set; }
        
        public decimal CapacityKg { get; set; }
        public string? Notes { get; set; }
        
        // Package acceptance limits
        public decimal? MaxPackageWeightKg { get; set; }
        
        // Receive address and windows
        public Guid? ReceiveAddressId { get; set; }
        public DateTime? ReceiveWindowStartUtc { get; set; }
        public DateTime? ReceiveByDeadlineUtc { get; set; }
    }

    public class UpdateTripModel
    {
        [Required(ErrorMessage = "FromCountry is required")]
        public string FromCountry { get; set; } = default!;
        
        [Required(ErrorMessage = "FromCity is required")]
        public string FromCity { get; set; } = default!;
        
        [Required(ErrorMessage = "ToCountry is required")]
        public string ToCountry { get; set; } = default!;
        
        [Required(ErrorMessage = "ToCity is required")]
        public string ToCity { get; set; } = default!;
        
        public DateTime DepartureDate { get; set; }
        
        [Required(ErrorMessage = "ReturnDate is required")]
        public DateTime? ReturnDate { get; set; }
        
        public decimal CapacityKg { get; set; }
        public string? Notes { get; set; }
        
        // Package acceptance limits
        public decimal? MaxPackageWeightKg { get; set; }
        
        // Receive address and windows
        public Guid? ReceiveAddressId { get; set; }
        public DateTime? ReceiveWindowStartUtc { get; set; }
        public DateTime? ReceiveByDeadlineUtc { get; set; }
    }

    public class TripDetailsModel
    {
        public string Id { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        public string TravelerName { get; set; } = default!;
        public string FromCountry { get; set; } = default!;
        public string FromCity { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public string ToCity { get; set; } = default!;
        public DateTime DepartureDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal CapacityKg { get; set; }
        public decimal UsedCapacityKg { get; set; }
        public decimal AvailableCapacityKg { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Package acceptance limits
        public decimal? MaxPackageWeightKg { get; set; }
        
        // Receive address and windows
        public Guid? ReceiveAddressId { get; set; }
        public UserAddressModel? ReceiveAddress { get; set; }
        public DateTime? ReceiveWindowStartUtc { get; set; }
        public DateTime? ReceiveByDeadlineUtc { get; set; }
        
        // Related data
        public IEnumerable<OfferSummaryModel> Offers { get; set; } = new List<OfferSummaryModel>();
        public IEnumerable<MatchModel> Matches { get; set; } = new List<MatchModel>();
    }

    public class TripSummaryModel
    {
        public string Id { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        public string TravelerName { get; set; } = default!;
        public string? TravelerAvatarUrl { get; set; }
        public decimal TravelerRating { get; set; }
        public string FromCountry { get; set; } = default!;
        public string FromCity { get; set; } = default!;
        public string ToCountry { get; set; } = default!;
        public string ToCity { get; set; } = default!;
        public DateTime DepartureDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal CapacityKg { get; set; }
        public decimal UsedCapacityKg { get; set; }
        public decimal AvailableCapacityKg { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public int OfferCount { get; set; }
        public int MatchCount { get; set; }
    }

    public class SearchTripsModel
    {
        public string? FromCountry { get; set; }
        public string? ToCountry { get; set; }
        public DateTime? MinDepartureDate { get; set; }
        public DateTime? MaxDepartureDate { get; set; }
        public decimal? MinCapacity { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "DepartureDate";
        public string SortOrder { get; set; } = "asc";
    }

    public class UpdateCapacityModel
    {
        public decimal CapacityKg { get; set; }
        public decimal? MaxPackageWeightKg { get; set; }
    }

    public class CapacityModel
    {
        public decimal TotalCapacityKg { get; set; }
        public decimal UsedCapacityKg { get; set; }
        public decimal AvailableCapacityKg { get; set; }
        public decimal? MaxPackageWeightKg { get; set; }
        public IEnumerable<PackageCapacityModel> Packages { get; set; } = new List<PackageCapacityModel>();
    }

    public class PackageCapacityModel
    {
        public string PackageId { get; set; } = default!;
        public string PackageTitle { get; set; } = default!;
        public decimal WeightKg { get; set; }
        public decimal LengthCm { get; set; }
        public decimal WidthCm { get; set; }
        public decimal HeightCm { get; set; }
        public string Status { get; set; } = default!;
    }

    public class TripAnalyticsModel
    {
        public int TotalOffers { get; set; }
        public int AcceptedOffers { get; set; }
        public int RejectedOffers { get; set; }
        public int PendingOffers { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal AverageOfferPrice { get; set; }
        public decimal CapacityUtilization { get; set; }
        public int TotalPackages { get; set; }
        public int DeliveredPackages { get; set; }
        public int InTransitPackages { get; set; }
    }

    public class TripEarningsModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = default!;
        public decimal Earnings { get; set; }
        public int TripCount { get; set; }
        public int PackageCount { get; set; }
    }
}
