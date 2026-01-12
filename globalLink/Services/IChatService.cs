using globalLink.vModels;

namespace globalLink.Services
{
    public interface IChatService
    {
        // Conversation Management
        Task<string> CreateConversationAsync(string requestId, string buyerId, string travelerId);
        Task<(string? ConversationId, string? ErrorMessage)> InitConversationAsync(string requestId, string currentUserId, string otherUserId);
        Task<(string? ConversationId, string? ErrorMessage)> GetConversationIdAsync(string requestId, string currentUserId, string otherUserId);
        Task<ConversationDetailsModel> GetConversationDetailsAsync(string conversationId, string userId);
        Task<IEnumerable<ConversationSummaryModel>> GetUserConversationsAsync(string userId);
        Task<string> DeleteConversationAsync(string conversationId, string userId);
        
        // Message Management
        Task<string> SendMessageAsync(string conversationId, string userId, string message, string? messageType = "text");
        Task<IEnumerable<MessageModel>> GetConversationMessagesAsync(string conversationId, string userId, int page = 1, int pageSize = 50);
        Task<string> MarkMessageAsReadAsync(string messageId, string userId);
        Task<string> MarkAllMessagesAsReadAsync(string conversationId, string userId);
        Task<string> DeleteMessageAsync(string messageId, string userId);
        
        // Message Search
        Task<IEnumerable<MessageModel>> SearchMessagesAsync(string userId, string query, int page = 1, int pageSize = 20);
        Task<IEnumerable<MessageModel>> GetUnreadMessagesAsync(string userId);
        
        // Conversation Analytics
        Task<ConversationAnalyticsModel> GetConversationAnalyticsAsync(string conversationId, string userId);
        Task<int> GetUnreadMessageCountAsync(string userId);
        
        // Access Control
        Task<bool> HasAccessToConversationAsync(string conversationId, string userId);
        Task<bool> CanSendMessageAsync(string conversationId, string userId);
        
        // File Sharing
        Task<string> SendFileMessageAsync(string conversationId, string userId, SendFileMessageModel model);
        Task<IEnumerable<FileMessageModel>> GetConversationFilesAsync(string conversationId, string userId);
        
        // Message Moderation
        Task<bool> IsMessageAllowedAsync(string message, string userId);
        Task<string> ReportMessageAsync(string messageId, string userId, string reason);
    }
}
