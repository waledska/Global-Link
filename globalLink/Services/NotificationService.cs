using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.EntityFrameworkCore;

namespace globalLink.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateNotificationAsync(string userId, CreateNotificationModel model)
        {
            var notification = new Notification
            {
                UserId = userId,
                Type = model.Type,
                Title = model.Title,
                Body = model.Message, // Use Body instead of Message
                Message = model.Message, // Keep for compatibility
                Data = model.Data,
                ActionUrl = model.ActionUrl,
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<NotificationModel>> GetUserNotificationsAsync(string userId, bool? isRead = null)
        {
            var query = _context.Notifications
                .Where(n => n.UserId == userId);

            if (isRead.HasValue)
                query = query.Where(n => n.IsRead == isRead.Value);

            return await query
                .Select(n => new NotificationModel
                {
                    Id = n.Id.ToString(),
                    UserId = n.UserId,
                    Type = n.Type,
                    Title = n.Title,
                    Message = n.Message,
                    Data = n.Data,
                    ActionUrl = n.ActionUrl,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    ReadAt = n.ReadAt
                })
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<string> MarkNotificationAsReadAsync(string notificationId, string userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id.ToString() == notificationId && n.UserId == userId);

            if (notification == null)
                return "Notification not found";

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> MarkAllNotificationsAsReadAsync(string userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteNotificationAsync(string notificationId, string userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id.ToString() == notificationId && n.UserId == userId);

            if (notification == null)
                return "Notification not found";

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteAllNotificationsAsync(string userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .ToListAsync();

            _context.Notifications.RemoveRange(notifications);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> SendOfferNotificationAsync(string travelerId, string requestId)
        {
            var request = await _context.BuyerRequests
                .Include(r => r.Buyer)
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId);

            if (request == null)
                return "Request not found";

            var notification = new Notification
            {
                UserId = travelerId,
                Type = "Offer",
                Title = "New Request Available",
                Message = $"A new request '{request.Title}' is available for your upcoming trip.",
                Data = $"{{\"requestId\":\"{requestId}\"}}",
                ActionUrl = $"/requests/{requestId}",
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> SendOfferAcceptedNotificationAsync(string buyerId, string offerId)
        {
            var offer = await _context.Offers
                .Include(o => o.Traveler)
                .Include(o => o.Request)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return "Offer not found";

            var notification = new Notification
            {
                UserId = buyerId,
                Type = "Offer",
                Title = "Offer Accepted",
                Message = $"Your offer from {offer.Traveler.FirstName} {offer.Traveler.LastName} has been accepted for '{offer.Request.Title}'.",
                Data = $"{{\"offerId\":\"{offerId}\"}}",
                ActionUrl = $"/offers/{offerId}",
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> SendOfferRejectedNotificationAsync(string travelerId, string offerId)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return "Offer not found";

            var notification = new Notification
            {
                UserId = travelerId,
                Type = "Offer",
                Title = "Offer Rejected",
                Message = $"Your offer for '{offer.Request.Title}' has been rejected.",
                Data = $"{{\"offerId\":\"{offerId}\"}}",
                ActionUrl = $"/offers/{offerId}",
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> SendMatchCreatedNotificationAsync(string buyerId, string travelerId, string matchId)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Match not found";

            // Notify buyer
            var buyerNotification = new Notification
            {
                UserId = buyerId,
                Type = "Match",
                Title = "Match Created",
                Message = $"You have been matched with {match.Traveler.FirstName} {match.Traveler.LastName} for '{match.Request.Title}'.",
                Data = $"{{\"matchId\":\"{matchId}\"}}",
                ActionUrl = $"/matches/{matchId}",
                IsRead = false
            };

            // Notify traveler
            var travelerNotification = new Notification
            {
                UserId = travelerId,
                Type = "Match",
                Title = "Match Created",
                Message = $"You have been matched for '{match.Request.Title}'. Please proceed with payment.",
                Data = $"{{\"matchId\":\"{matchId}\"}}",
                ActionUrl = $"/matches/{matchId}",
                IsRead = false
            };

            _context.Notifications.AddRange(buyerNotification, travelerNotification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> SendDeliveryStartedNotificationAsync(string buyerId, string matchId)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Match not found";

            var notification = new Notification
            {
                UserId = buyerId,
                Type = "Delivery",
                Title = "Delivery Started",
                Message = $"{match.Traveler.FirstName} {match.Traveler.LastName} has started delivering your package for '{match.Request.Title}'.",
                Data = $"{{\"matchId\":\"{matchId}\"}}",
                ActionUrl = $"/matches/{matchId}",
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> SendDeliveryCompletedNotificationAsync(string buyerId, string matchId)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Match not found";

            var notification = new Notification
            {
                UserId = buyerId,
                Type = "Delivery",
                Title = "Delivery Completed",
                Message = $"{match.Traveler.FirstName} {match.Traveler.LastName} has delivered your package for '{match.Request.Title}'. Please confirm receipt.",
                Data = $"{{\"matchId\":\"{matchId}\"}}",
                ActionUrl = $"/matches/{matchId}",
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> SendPaymentNotificationAsync(string userId, string transactionId, string type)
        {
            var title = type switch
            {
                "PaymentReceived" => "Payment Received",
                "PaymentProcessed" => "Payment Processed",
                "PayoutCompleted" => "Payout Completed",
                _ => "Payment Update"
            };

            var message = type switch
            {
                "PaymentReceived" => "Your payment has been received and is being processed.",
                "PaymentProcessed" => "Your payment has been processed successfully.",
                "PayoutCompleted" => "Your payout has been completed and transferred to your account.",
                _ => "Your payment status has been updated."
            };

            var notification = new Notification
            {
                UserId = userId,
                Type = "Payment",
                Title = title,
                Message = message,
                Data = $"{{\"transactionId\":\"{transactionId}\",\"type\":\"{type}\"}}",
                ActionUrl = $"/transactions/{transactionId}",
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> SendDisputeNotificationAsync(string userId, string disputeId)
        {
            var dispute = await _context.Disputes
                .Include(d => d.Match)
                .Include(d => d.RaisedByUser)
                .FirstOrDefaultAsync(d => d.Id.ToString() == disputeId);

            if (dispute == null)
                return "Dispute not found";

            var notification = new Notification
            {
                UserId = userId,
                Type = "Dispute",
                Title = "Dispute Created",
                Message = $"A dispute has been created by {dispute.RaisedByUser.FirstName} {dispute.RaisedByUser.LastName}.",
                Data = $"{{\"disputeId\":\"{disputeId}\"}}",
                ActionUrl = $"/disputes/{disputeId}",
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<NotificationAnalyticsModel> GetNotificationAnalyticsAsync(string userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .ToListAsync();

            var analytics = new NotificationAnalyticsModel
            {
                TotalNotifications = notifications.Count,
                UnreadNotifications = notifications.Count(n => !n.IsRead),
                ReadNotifications = notifications.Count(n => n.IsRead),
                OfferNotifications = notifications.Count(n => n.Type == "Offer"),
                MatchNotifications = notifications.Count(n => n.Type == "Match"),
                DeliveryNotifications = notifications.Count(n => n.Type == "Delivery"),
                PaymentNotifications = notifications.Count(n => n.Type == "Payment"),
                DisputeNotifications = notifications.Count(n => n.Type == "Dispute"),
                LastNotificationAt = notifications.Any() ? notifications.Max(n => n.CreatedAt) : null,
                ReadRate = notifications.Any() ? (decimal)notifications.Count(n => n.IsRead) / notifications.Count * 100 : 0
            };

            return analytics;
        }

        public async Task<IEnumerable<NotificationModel>> GetUnreadNotificationsAsync(string userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .Select(n => new NotificationModel
                {
                    Id = n.Id.ToString(),
                    UserId = n.UserId,
                    Type = n.Type,
                    Title = n.Title,
                    Message = n.Message,
                    Data = n.Data,
                    ActionUrl = n.ActionUrl,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    ReadAt = n.ReadAt
                })
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetUnreadNotificationCountAsync(string userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }
    }
}
