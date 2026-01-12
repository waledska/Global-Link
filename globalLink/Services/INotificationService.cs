using globalLink.vModels;

namespace globalLink.Services
{
    public interface INotificationService
    {
        // Notification Management
        Task<string> CreateNotificationAsync(string userId, CreateNotificationModel model);
        Task<IEnumerable<NotificationModel>> GetUserNotificationsAsync(string userId, bool? isRead = null);
        Task<string> MarkNotificationAsReadAsync(string notificationId, string userId);
        Task<string> MarkAllNotificationsAsReadAsync(string userId);
        Task<string> DeleteNotificationAsync(string notificationId, string userId);
        Task<string> DeleteAllNotificationsAsync(string userId);
        
        // Notification Types
        Task<string> SendOfferNotificationAsync(string travelerId, string requestId);
        Task<string> SendOfferAcceptedNotificationAsync(string buyerId, string offerId);
        Task<string> SendOfferRejectedNotificationAsync(string travelerId, string offerId);
        Task<string> SendMatchCreatedNotificationAsync(string buyerId, string travelerId, string matchId);
        Task<string> SendDeliveryStartedNotificationAsync(string buyerId, string matchId);
        Task<string> SendDeliveryCompletedNotificationAsync(string buyerId, string matchId);
        Task<string> SendPaymentNotificationAsync(string userId, string transactionId, string type);
        Task<string> SendDisputeNotificationAsync(string userId, string disputeId);
        
        // Notification Analytics
        Task<NotificationAnalyticsModel> GetNotificationAnalyticsAsync(string userId);
        Task<IEnumerable<NotificationModel>> GetUnreadNotificationsAsync(string userId);
        Task<int> GetUnreadNotificationCountAsync(string userId);
    }
}
