using globalLink.vModels;

namespace globalLink.Services
{
    public interface IMatchService
    {
        // Match Management
        Task<MatchDetailsModel> GetMatchDetailsAsync(string matchId, string userId);
        Task<IEnumerable<MatchSummaryModel>> GetUserMatchesAsync(string userId, string? status = null);
        Task<string?> GetMatchByOfferIdAsync(string offerId, string userId);
        
        // Order Tracking
        Task<OrderTrackingModel> GetOrderTrackingAsync(string matchId, string userId);
        
        // Delivery Tracking (Traveler updates)
        Task<string> ConfirmItemReceivedAsync(string matchId, string userId);  // Traveler confirms item received
        Task<string> ConfirmPlaneArrivedAsync(string matchId, string userId);  // Traveler confirms plane arrived
        
        // OTP Management (Buyer confirms receipt from Traveler)
        Task<string> GenerateReceiveOtpAsync(string matchId, string userId);
        Task<string> VerifyReceiveOtpAsync(string matchId, string userId, string otp);
        
        // Match Analytics
        Task<MatchAnalyticsModel> GetMatchAnalyticsAsync(string matchId, string userId);
        Task<IEnumerable<MatchSummaryModel>> GetActiveMatchesAsync(string userId);
        
        // Dispute Management
        Task<string> CreateDisputeAsync(string matchId, string userId, CreateDisputeModel model);
        Task<IEnumerable<DisputeModel>> GetMatchDisputesAsync(string matchId, string userId);
        Task<string> ResolveDisputeAsync(string disputeId, string userId, ResolveDisputeModel model);
        
        // Item Details
        Task<MatchItemDetailsModel> GetMatchItemDetailsAsync(string matchId, string userId);
    }
}
