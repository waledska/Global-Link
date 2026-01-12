using globalLink.vModels;

namespace globalLink.Services
{
    public interface ITravelerTripService
    {
        // Trip CRUD Operations
        Task<string> CreateTripAsync(string travelerId, CreateTripModel model);
        Task<TripDetailsModel> GetTripDetailsAsync(string tripId, string userId);
        Task<IEnumerable<TripSummaryModel>> GetUserTripsAsync(string userId, string? status = null);
        Task<string> UpdateTripAsync(string tripId, string userId, UpdateTripModel model);
        Task<string> DeleteTripAsync(string tripId, string userId);
        
        // Trip Status Management
        Task<string> StartTripAsync(string tripId, string userId);
        Task<string> CompleteTripAsync(string tripId, string userId);
        Task<string> CancelTripAsync(string tripId, string userId);
        
        // Trip Search and Filtering
        Task<IEnumerable<TripSummaryModel>> SearchTripsAsync(SearchTripsModel model);
        Task<IEnumerable<TripSummaryModel>> GetAvailableTripsAsync(string? fromCountry, string? toCountry, DateTime? departureDate);
        
        // Trip Capacity Management
        Task<string> UpdateTripCapacityAsync(string tripId, string userId, UpdateCapacityModel model);
        Task<CapacityModel> GetTripCapacityAsync(string tripId, string userId);
        
        // Trip Analytics
        Task<TripAnalyticsModel> GetTripAnalyticsAsync(string tripId, string userId);
        Task<IEnumerable<TripEarningsModel>> GetTripEarningsAsync(string userId, int? year = null, int? month = null);
        
        // Trip Recommendations
        Task<IEnumerable<RequestSummaryModel>> GetRecommendedRequestsForTripAsync(string tripId, string userId);
    }
}
