namespace globalLink.vModels
{
    public class ConversationDetailsModel
    {
        public string Id { get; set; } = default!;
        public string RequestId { get; set; } = default!;
        public string RequestTitle { get; set; } = default!;
        public string BuyerId { get; set; } = default!;
        public string BuyerName { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        public string TravelerName { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public int UnreadCount { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<MessageModel> RecentMessages { get; set; } = new List<MessageModel>();
    }

    public class ConversationSummaryModel
    {
        public string Id { get; set; } = default!;
        public string RequestTitle { get; set; } = default!;
        public string OtherUserId { get; set; } = default!;
        public string OtherUserName { get; set; } = default!;
        public string? OtherUserAvatarUrl { get; set; }
        public string? LastMessage { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public int UnreadCount { get; set; }
        public bool IsActive { get; set; }
    }

    public class MessageModel
    {
        public string Id { get; set; } = default!;
        public string ConversationId { get; set; } = default!;
        public string FromUserId { get; set; } = default!;
        public string FromUserName { get; set; } = default!;
        public string Message { get; set; } = default!;
        public string MessageType { get; set; } = default!; // text, image, file, system
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public long? FileSize { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class SendFileMessageModel
    {
        public string FileName { get; set; } = default!;
        public string FileUrl { get; set; } = default!;
        public string FileSize { get; set; } = default!;
        public string FileType { get; set; } = default!;
        public string? Message { get; set; }
    }

    public class FileMessageModel
    {
        public string Id { get; set; } = default!;
        public string FileName { get; set; } = default!;
        public string FileUrl { get; set; } = default!;
        public string FileSize { get; set; } = default!;
        public string FileType { get; set; } = default!;
        public string FromUserName { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }

    public class ConversationAnalyticsModel
    {
        public int TotalMessages { get; set; }
        public int UnreadMessages { get; set; }
        public int TextMessages { get; set; }
        public int FileMessages { get; set; }
        public int SystemMessages { get; set; }
        public DateTime? FirstMessageAt { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public TimeSpan ConversationDuration { get; set; }
        public decimal AverageMessagesPerDay { get; set; }
    }

    public class MessageSearchModel
    {
        public string Query { get; set; } = default!;
        public string? ConversationId { get; set; }
        public string? MessageType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class ReportMessageModel
    {
        public string Reason { get; set; } = default!;
        public string? Description { get; set; }
    }

    public class ChatSettingsModel
    {
        public bool EnableNotifications { get; set; } = true;
        public bool EnableTypingIndicators { get; set; } = true;
        public bool EnableReadReceipts { get; set; } = true;
        public bool EnableFileSharing { get; set; } = true;
        public int MessageRetentionDays { get; set; } = 365;
    }
}
