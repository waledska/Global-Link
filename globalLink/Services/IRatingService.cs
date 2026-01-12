using globalLink.vModels;

namespace globalLink.Services
{
    public interface IRatingService
    {
        // Rating Management
        Task<string> CreateRatingAsync(string fromUserId, string toUserId, string requestId, CreateRatingModel model);
        Task<RatingDetailsModel> GetRatingDetailsAsync(string ratingId, string userId);
        Task<IEnumerable<RatingModel>> GetUserRatingsAsync(string userId, string? roleContext = null);
        Task<string> UpdateRatingAsync(string ratingId, string userId, UpdateRatingModel model);
        Task<string> DeleteRatingAsync(string ratingId, string userId);
        
        // Rating Analytics
        Task<RatingAnalyticsModel> GetUserRatingAnalyticsAsync(string userId);
        Task<RatingSummaryModel> GetUserRatingSummaryAsync(string userId);
        Task<IEnumerable<RatingModel>> GetRecentRatingsAsync(string userId, int count = 10);
        
        // Rating Validation
        Task<bool> CanRateUserAsync(string fromUserId, string toUserId, string requestId);
        Task<bool> HasRatedUserAsync(string fromUserId, string toUserId, string requestId);
        
        // Rating Statistics
        Task<decimal> GetUserAverageRatingAsync(string userId, string? roleContext = null);
        Task<int> GetUserRatingCountAsync(string userId, string? roleContext = null);
        Task<IEnumerable<RatingDistributionModel>> GetUserRatingDistributionAsync(string userId);
    }
}
