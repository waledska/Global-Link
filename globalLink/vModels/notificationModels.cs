namespace globalLink.vModels
{
    public class CreateNotificationModel
    {
        public string Type { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Message { get; set; } = default!;
        public string? Data { get; set; }
        public string? ActionUrl { get; set; }
    }

    public class NotificationModel
    {
        public string Id { get; set; } = default!;
        public string UserId { get; set; } = default!;
        public string Type { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Message { get; set; } = default!;
        public string? Data { get; set; }
        public string? ActionUrl { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
    }

    public class NotificationAnalyticsModel
    {
        public int TotalNotifications { get; set; }
        public int UnreadNotifications { get; set; }
        public int ReadNotifications { get; set; }
        public int OfferNotifications { get; set; }
        public int MatchNotifications { get; set; }
        public int DeliveryNotifications { get; set; }
        public int PaymentNotifications { get; set; }
        public int DisputeNotifications { get; set; }
        public DateTime? LastNotificationAt { get; set; }
        public decimal ReadRate { get; set; }
    }

    public class NotificationSettingsModel
    {
        public bool EmailNotifications { get; set; } = true;
        public bool PushNotifications { get; set; } = true;
        public bool OfferNotifications { get; set; } = true;
        public bool MatchNotifications { get; set; } = true;
        public bool DeliveryNotifications { get; set; } = true;
        public bool PaymentNotifications { get; set; } = true;
        public bool DisputeNotifications { get; set; } = true;
    }
}
