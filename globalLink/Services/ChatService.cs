using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace globalLink.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<Hubs.ChatHub> _hubContext;
        private readonly IUrlHelperService _urlHelper;

        public ChatService(ApplicationDbContext context, IHubContext<Hubs.ChatHub> hubContext, IUrlHelperService urlHelper)
        {
            _context = context;
            _hubContext = hubContext;
            _urlHelper = urlHelper;
        }

        public async Task<string> CreateConversationAsync(string requestId, string buyerId, string travelerId)
        {
            // Check if conversation already exists
            var existingConversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.RequestId.ToString() == requestId);

            if (existingConversation != null)
                return "Conversation already exists for this request";

            // Check if there's a paid match for this request (chat only allowed after payment)
            // EscrowTransaction.Status is set to "Paid" when payment is processed (see PaymentService.cs line 175)
            var paidMatch = await _context.Matches
                .Include(m => m.EscrowTransactions)
                .FirstOrDefaultAsync(m => m.RequestId.ToString() == requestId &&
                                         (m.Status == "Paid" || m.Status == "InTransit" || m.Status == "Delivered" || m.Status == "Completed") &&
                                         m.EscrowTransactions.Any(e => e.Status == "Paid" || e.Status == "Released"));

            if (paidMatch == null)
                return "Chat is only available after payment is completed";

            var conversation = new Conversation
            {
                RequestId = Guid.Parse(requestId),
                BuyerId = buyerId,
                TravelerId = travelerId
            };

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();

            // Send system message
            var systemMessage = new Message
            {
                ConversationId = conversation.Id,
                FromUserId = buyerId,
                Body = "Conversation started - Payment confirmed",
                MessageType = "system",
                FileName = "",
                FileSize = ""
            };

            _context.Messages.Add(systemMessage);
            await _context.SaveChangesAsync();

            return "";
        }

        /// <summary>
        /// Initialize a conversation between the paid match buyer and traveler for a given request.
        /// Ensures:
        /// - There is a paid/active match with escrow
        /// - Current user is either buyer or traveler
        /// - Conversation is unique per (requestId, buyerId, travelerId)
        /// Returns existing conversationId if already created.
        /// </summary>
        public async Task<(string? ConversationId, string? ErrorMessage)> InitConversationAsync(string requestId, string currentUserId, string otherUserId)
        {
            // Find paid match for this request where the two users are buyer & traveler
            // EscrowTransaction.Status is set to "Paid" when payment is processed (see PaymentService.cs line 175)
            var paidMatch = await _context.Matches
                .Include(m => m.EscrowTransactions)
                .FirstOrDefaultAsync(m =>
                    m.RequestId.ToString() == requestId &&
                    (m.Status == "Paid" || m.Status == "InTransit" || m.Status == "Delivered" || m.Status == "Completed") &&
                    m.EscrowTransactions.Any(e => e.Status == "Paid" || e.Status == "Released") &&
                    (
                        (m.BuyerId == currentUserId && m.TravelerId == otherUserId) ||
                        (m.TravelerId == currentUserId && m.BuyerId == otherUserId)
                    ));

            if (paidMatch == null)
            {
                // More detailed error message for debugging
                var match = await _context.Matches
                    .Include(m => m.EscrowTransactions)
                    .FirstOrDefaultAsync(m => m.RequestId.ToString() == requestId);

                if (match == null)
                    return (null, "No match found for this request.");

                if (match.BuyerId != currentUserId && match.TravelerId != currentUserId &&
                    match.BuyerId != otherUserId && match.TravelerId != otherUserId)
                    return (null, "You are not part of this match.");

                if (match.Status != "Paid" && match.Status != "InTransit" && match.Status != "Delivered" && match.Status != "Completed")
                    return (null, $"Match status is '{match.Status}'. Chat is only available after payment (status must be Paid or later).");

                if (!match.EscrowTransactions.Any(e => e.Status == "Paid" || e.Status == "Released"))
                    return (null, "Payment escrow not found or not in valid state (Paid/Released).");

                return (null, "Chat is only available after payment is completed for this request.");
            }

            var buyerId = paidMatch.BuyerId;
            var travelerId = paidMatch.TravelerId;

            // Check if conversation already exists for this request and these two users
            var existingConversation = await _context.Conversations
                .FirstOrDefaultAsync(c =>
                    c.RequestId == paidMatch.RequestId &&
                    c.BuyerId == buyerId &&
                    c.TravelerId == travelerId);

            if (existingConversation != null)
                return (existingConversation.Id.ToString(), null);

            // Create new conversation
            var conversation = new Conversation
            {
                RequestId = paidMatch.RequestId!.Value,
                BuyerId = buyerId,
                TravelerId = travelerId
            };

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();

            // Add a system message to mark start of conversation
            var systemMessage = new Message
            {
                ConversationId = conversation.Id,
                FromUserId = buyerId,
                Body = "Conversation started - Payment confirmed",
                MessageType = "system",
                FileName = "",
                FileSize = ""
            };

            _context.Messages.Add(systemMessage);
            await _context.SaveChangesAsync();

            return (conversation.Id.ToString(), null);
        }

        /// <summary>
        /// Resolve conversation id for a given request and other user, without creating a new conversation.
        /// Validates:
        /// - There is a paid/active match with escrow
        /// - Current user is either buyer or traveler
        /// Returns null if no conversation exists yet.
        /// </summary>
        public async Task<(string? ConversationId, string? ErrorMessage)> GetConversationIdAsync(string requestId, string currentUserId, string otherUserId)
        {
            // Find paid match for this request where the two users are buyer & traveler
            // EscrowTransaction.Status is set to "Paid" when payment is processed (see PaymentService.cs line 175)
            var paidMatch = await _context.Matches
                .Include(m => m.EscrowTransactions)
                .FirstOrDefaultAsync(m =>
                    m.RequestId.ToString() == requestId &&
                    (m.Status == "Paid" || m.Status == "InTransit" || m.Status == "Delivered" || m.Status == "Completed") &&
                    m.EscrowTransactions.Any(e => e.Status == "Paid" || e.Status == "Released") &&
                    (
                        (m.BuyerId == currentUserId && m.TravelerId == otherUserId) ||
                        (m.TravelerId == currentUserId && m.BuyerId == otherUserId)
                    ));

            if (paidMatch == null)
                return (null, "Chat is only available after payment is completed for this request.");

            var buyerId = paidMatch.BuyerId;
            var travelerId = paidMatch.TravelerId;

            var existingConversation = await _context.Conversations
                .FirstOrDefaultAsync(c =>
                    c.RequestId == paidMatch.RequestId &&
                    c.BuyerId == buyerId &&
                    c.TravelerId == travelerId);

            if (existingConversation == null)
                return (null, null);

            return (existingConversation.Id.ToString(), null);
        }

        public async Task<ConversationDetailsModel> GetConversationDetailsAsync(string conversationId, string userId)
        {
            var conversation = await _context.Conversations
                .Include(c => c.Request)
                .Include(c => c.Buyer)
                .Include(c => c.Traveler)
                .FirstOrDefaultAsync(c => c.Id.ToString() == conversationId);

            if (conversation == null)
                throw new ArgumentException("Conversation not found");

            // Check if user has access to this conversation
            if (conversation.BuyerId != userId && conversation.TravelerId != userId)
                throw new UnauthorizedAccessException("Access denied");

            var unreadCount = await _context.Messages
                .CountAsync(m => m.ConversationId.ToString() == conversationId &&
                                m.FromUserId != userId &&
                                !m.IsRead);

            var recentMessages = await _context.Messages
                .Where(m => m.ConversationId.ToString() == conversationId && !m.IsDeleted)
                .Include(m => m.FromUser)
                .OrderByDescending(m => m.CreatedAt)
                .Take(10)
                .Select(m => new MessageModel
                {
                    Id = m.Id.ToString(),
                    ConversationId = m.ConversationId.ToString(),
                    FromUserId = m.FromUserId,
                    FromUserName = $"{m.FromUser.FirstName} {m.FromUser.LastName}",
                    Message = m.Body,
                    MessageType = m.MessageType,
                    FileUrl = _urlHelper.GetFullUrl(m.FileUrl),
                    FileName = m.FileName,
                    FileSize = null,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt,
                    ReadAt = m.ReadAt,
                    IsDeleted = m.IsDeleted
                })
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();

            var lastMessage = await _context.Messages
                .Where(m => m.ConversationId.ToString() == conversationId && !m.IsDeleted)
                .OrderByDescending(m => m.CreatedAt)
                .FirstOrDefaultAsync();

            return new ConversationDetailsModel
            {
                Id = conversation.Id.ToString(),
                RequestId = conversation.RequestId.ToString(),
                RequestTitle = conversation.Request.Title,
                BuyerId = conversation.BuyerId,
                BuyerName = $"{conversation.Buyer.FirstName} {conversation.Buyer.LastName}",
                TravelerId = conversation.TravelerId,
                TravelerName = $"{conversation.Traveler.FirstName} {conversation.Traveler.LastName}",
                CreatedAt = conversation.CreatedAt,
                LastMessageAt = lastMessage?.CreatedAt,
                UnreadCount = unreadCount,
                IsActive = true,
                RecentMessages = recentMessages
            };
        }

        public async Task<IEnumerable<ConversationSummaryModel>> GetUserConversationsAsync(string userId)
        {
            var conversations = await _context.Conversations
                .Include(c => c.Request)
                .Include(c => c.Buyer)
                .Include(c => c.Traveler)
                .Where(c => (c.BuyerId == userId && !c.DeletedByBuyer) ||
                           (c.TravelerId == userId && !c.DeletedByTraveler))
                .ToListAsync();

            var result = new List<ConversationSummaryModel>();

            foreach (var conversation in conversations)
            {
                var otherUser = conversation.BuyerId == userId ? conversation.Traveler : conversation.Buyer;

                // Skip if other user is null (shouldn't happen, but safety check)
                if (otherUser == null)
                    continue;

                var unreadCount = await _context.Messages
                    .CountAsync(m => m.ConversationId == conversation.Id &&
                                    m.FromUserId != userId &&
                                    !m.IsRead);

                var lastMessage = await _context.Messages
                    .Where(m => m.ConversationId == conversation.Id && !m.IsDeleted)
                    .OrderByDescending(m => m.CreatedAt)
                    .FirstOrDefaultAsync();

                // Compute avatar URL for the other user. If missing, try UserPhoto identity doc as fallback.
                var otherAvatarFullUrl = _urlHelper.GetFullUrl(otherUser.AvatarUrl);
                if (string.IsNullOrWhiteSpace(otherAvatarFullUrl))
                {
                    var fallbackPath = await _context.UserIdentityDocs
                        .AsNoTracking()
                        .Where(d => d.UserId == otherUser.Id && d.DocumentType == "UserPhoto")
                        .Select(d => d.FrontImageUrl)
                        .FirstOrDefaultAsync();

                    otherAvatarFullUrl = _urlHelper.GetFullUrl(fallbackPath);
                }

                result.Add(new ConversationSummaryModel
                {
                    Id = conversation.Id.ToString(),
                    OtherUserId = otherUser.Id,
                    RequestTitle = conversation.Request?.Title ?? "Unknown Request",
                    OtherUserName = $"{otherUser.FirstName} {otherUser.LastName}",
                    OtherUserAvatarUrl = otherAvatarFullUrl,
                    LastMessage = lastMessage?.Body,
                    LastMessageAt = lastMessage?.CreatedAt,
                    UnreadCount = unreadCount,
                    IsActive = true
                });
            }

            return result.OrderByDescending(c => c.LastMessageAt);
        }

        public async Task<string> DeleteConversationAsync(string conversationId, string userId)
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id.ToString() == conversationId);

            if (conversation == null)
                return "Conversation not found";

            // Check if user has access to this conversation
            if (conversation.BuyerId != userId && conversation.TravelerId != userId)
                return "Access denied";

            // Individual conversation deletion - mark as deleted for this specific user
            if (conversation.BuyerId == userId)
            {
                conversation.DeletedByBuyer = true;
                conversation.DeletedByBuyerAt = DateTime.UtcNow;
            }
            else if (conversation.TravelerId == userId)
            {
                conversation.DeletedByTraveler = true;
                conversation.DeletedByTravelerAt = DateTime.UtcNow;
            }

            // Create a system message indicating user left the conversation
            var systemMessage = new Message
            {
                ConversationId = Guid.Parse(conversationId),
                FromUserId = userId,
                Body = "User left the conversation",
                MessageType = "system",
                FileName = "",
                FileSize = ""
            };

            _context.Messages.Add(systemMessage);
            await _context.SaveChangesAsync();

            return "";
        }

        public async Task<string> SendMessageAsync(string conversationId, string userId, string message, string? messageType = "text")
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id.ToString() == conversationId);

            if (conversation == null)
                return "Conversation not found";

            // Check if user has access to this conversation
            if (conversation.BuyerId != userId && conversation.TravelerId != userId)
                return "Access denied";

            // Check if user can send messages (not blocked, and payment completed)
            if (!await CanSendMessageAsync(conversationId, userId))
                return "Cannot send message at this time";

            // Business rule: only text messages from users (no files via chat)
            // Normalize message type to "text" and run basic moderation
            if (!await IsMessageAllowedAsync(message, userId))
                return "Message content is not allowed";

            var newMessage = new Message
            {
                ConversationId = Guid.Parse(conversationId),
                FromUserId = userId,
                Body = message,
                MessageType = "text",
                FileName = "",
                FileSize = ""
            };

            _context.Messages.Add(newMessage);
            await _context.SaveChangesAsync();

            // Send real-time notification
            await _hubContext.Clients.Group($"Conversation_{conversationId}")
                .SendAsync("MessageReceived", new
                {
                    ConversationId = Guid.Parse(conversationId),
                    FromUserId = userId,
                    Message = message,
                    MessageType = "text",
                    Timestamp = DateTime.UtcNow
                });

            return "";
        }

        public async Task<IEnumerable<MessageModel>> GetConversationMessagesAsync(string conversationId, string userId, int page = 1, int pageSize = 50)
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id.ToString() == conversationId);

            if (conversation == null)
                throw new ArgumentException("Conversation not found");

            // Check if user has access to this conversation
            if (conversation.BuyerId != userId && conversation.TravelerId != userId)
                throw new UnauthorizedAccessException("Access denied");

            var skip = (page - 1) * pageSize;

            return await _context.Messages
                .Where(m => m.ConversationId.ToString() == conversationId && !m.IsDeleted)
                .Include(m => m.FromUser)
                .OrderByDescending(m => m.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .Select(m => new MessageModel
                {
                    Id = m.Id.ToString(),
                    ConversationId = m.ConversationId.ToString(),
                    FromUserId = m.FromUserId,
                    FromUserName = $"{m.FromUser.FirstName} {m.FromUser.LastName}",
                    Message = m.Body,
                    MessageType = m.MessageType,
                    FileUrl = _urlHelper.GetFullUrl(m.FileUrl),
                    FileName = m.FileName,
                    FileSize = null,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt,
                    ReadAt = m.ReadAt,
                    IsDeleted = m.IsDeleted
                })
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<string> MarkMessageAsReadAsync(string messageId, string userId)
        {
            var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id.ToString() == messageId);

            if (message == null)
                return "Message not found";

            // Check if user has access to this message
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id == message.ConversationId);

            if (conversation == null || (conversation.BuyerId != userId && conversation.TravelerId != userId))
                return "Access denied";

            if (message.FromUserId != userId) // Don't mark own messages as read
            {
                message.IsRead = true;
                message.ReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            return "";
        }

        public async Task<string> MarkAllMessagesAsReadAsync(string conversationId, string userId)
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id.ToString() == conversationId);

            if (conversation == null)
                return "Conversation not found";

            // Check if user has access to this conversation
            if (conversation.BuyerId != userId && conversation.TravelerId != userId)
                return "Access denied";

            var messages = await _context.Messages
                .Where(m => m.ConversationId.ToString() == conversationId &&
                           m.FromUserId != userId &&
                           !m.IsRead)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
                message.ReadAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteMessageAsync(string messageId, string userId)
        {
            var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id.ToString() == messageId);

            if (message == null)
                return "Message not found";

            // Check if user has access to this message
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id == message.ConversationId);

            if (conversation == null || (conversation.BuyerId != userId && conversation.TravelerId != userId))
                return "Access denied";

            message.IsDeleted = true;
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<MessageModel>> SearchMessagesAsync(string userId, string query, int page = 1, int pageSize = 20)
        {
            var userConversations = await _context.Conversations
                .Where(c => c.BuyerId == userId || c.TravelerId == userId)
                .Select(c => c.Id)
                .ToListAsync();

            var skip = (page - 1) * pageSize;

            return await _context.Messages
                .Where(m => userConversations.Contains(m.ConversationId) &&
                           !m.IsDeleted &&
                           m.Body.Contains(query))
                .Include(m => m.FromUser)
                .OrderByDescending(m => m.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .Select(m => new MessageModel
                {
                    Id = m.Id.ToString(),
                    ConversationId = m.ConversationId.ToString(),
                    FromUserId = m.FromUserId,
                    FromUserName = $"{m.FromUser.FirstName} {m.FromUser.LastName}",
                    Message = m.Body,
                    MessageType = m.MessageType,
                    FileUrl = _urlHelper.GetFullUrl(m.FileUrl),
                    FileName = m.FileName,
                    FileSize = null,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt,
                    ReadAt = m.ReadAt,
                    IsDeleted = m.IsDeleted
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<MessageModel>> GetUnreadMessagesAsync(string userId)
        {
            var userConversations = await _context.Conversations
                .Where(c => c.BuyerId == userId || c.TravelerId == userId)
                .Select(c => c.Id)
                .ToListAsync();

            return await _context.Messages
                .Where(m => userConversations.Contains(m.ConversationId) &&
                           m.FromUserId != userId &&
                           !m.IsRead &&
                           !m.IsDeleted)
                .Include(m => m.FromUser)
                .OrderByDescending(m => m.CreatedAt)
                .Select(m => new MessageModel
                {
                    Id = m.Id.ToString(),
                    ConversationId = m.ConversationId.ToString(),
                    FromUserId = m.FromUserId,
                    FromUserName = $"{m.FromUser.FirstName} {m.FromUser.LastName}",
                    Message = m.Body,
                    MessageType = m.MessageType,
                    FileUrl = _urlHelper.GetFullUrl(m.FileUrl),
                    FileName = m.FileName,
                    FileSize = null,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt,
                    ReadAt = m.ReadAt,
                    IsDeleted = m.IsDeleted
                })
                .ToListAsync();
        }

        public async Task<ConversationAnalyticsModel> GetConversationAnalyticsAsync(string conversationId, string userId)
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id.ToString() == conversationId);

            if (conversation == null)
                throw new ArgumentException("Conversation not found");

            // Check if user has access to this conversation
            if (conversation.BuyerId != userId && conversation.TravelerId != userId)
                throw new UnauthorizedAccessException("Access denied");

            var messages = await _context.Messages
                .Where(m => m.ConversationId.ToString() == conversationId && !m.IsDeleted)
                .ToListAsync();

            var firstMessage = messages.OrderBy(m => m.CreatedAt).FirstOrDefault();
            var lastMessage = messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault();

            var analytics = new ConversationAnalyticsModel
            {
                TotalMessages = messages.Count(),
                UnreadMessages = messages.Count(m => m.FromUserId != userId && !m.IsRead),
                TextMessages = messages.Count(m => m.MessageType == "text"),
                FileMessages = messages.Count(m => m.MessageType == "file"),
                SystemMessages = messages.Count(m => m.MessageType == "system"),
                FirstMessageAt = firstMessage?.CreatedAt,
                LastMessageAt = lastMessage?.CreatedAt,
                ConversationDuration = lastMessage?.CreatedAt - firstMessage?.CreatedAt ?? TimeSpan.Zero,
                AverageMessagesPerDay = messages.Any() ? (decimal)messages.Count() / Math.Max(1, (lastMessage?.CreatedAt - firstMessage?.CreatedAt)?.Days ?? 1) : 0
            };

            return analytics;
        }

        public async Task<int> GetUnreadMessageCountAsync(string userId)
        {
            var userConversations = await _context.Conversations
                .Where(c => c.BuyerId == userId || c.TravelerId == userId)
                .Select(c => c.Id)
                .ToListAsync();

            return await _context.Messages
                .CountAsync(m => userConversations.Contains(m.ConversationId) &&
                               m.FromUserId != userId &&
                               !m.IsRead &&
                               !m.IsDeleted);
        }

        public async Task<bool> HasAccessToConversationAsync(string conversationId, string userId)
        {
            return await _context.Conversations
                .AnyAsync(c => c.Id.ToString() == conversationId &&
                              (c.BuyerId == userId || c.TravelerId == userId));
        }

        public async Task<bool> CanSendMessageAsync(string conversationId, string userId)
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id.ToString() == conversationId);

            if (conversation == null)
                return false;

            // Check if user has access
            if (conversation.BuyerId != userId && conversation.TravelerId != userId)
                return false;

            // Check if payment is completed for this conversation's request
            // EscrowTransaction.Status is set to "Paid" when payment is processed (see PaymentService.cs line 175)
            var paidMatch = await _context.Matches
                .Include(m => m.EscrowTransactions)
                .FirstOrDefaultAsync(m => m.RequestId == conversation.RequestId &&
                                         (m.Status == "Paid" || m.Status == "InTransit" || m.Status == "Delivered" || m.Status == "Completed") &&
                                         m.EscrowTransactions.Any(e => e.Status == "Paid" || e.Status == "Released"));

            if (paidMatch == null)
                return false;

            return true;
        }

        public async Task<string> SendFileMessageAsync(string conversationId, string userId, SendFileMessageModel model)
        {
            // Business rule: file messages are disabled – chat supports text only
            return "File messages are not supported. Chat is text-only.";
        }

        public async Task<IEnumerable<FileMessageModel>> GetConversationFilesAsync(string conversationId, string userId)
        {
            // Business rule: file messages are disabled – return empty list
            return new List<FileMessageModel>();
        }

        public async Task<bool> IsMessageAllowedAsync(string message, string userId)
        {
            // This would integrate with AI moderation service
            // For now, we'll do basic checks
            if (string.IsNullOrWhiteSpace(message))
                return false;

            if (message.Length > 4000)
                return false;

            // Add more checks here (profanity, spam, etc.)
            return true;
        }

        public async Task<string> ReportMessageAsync(string messageId, string userId, string reason)
        {
            var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id.ToString() == messageId);

            if (message == null)
                return "Message not found";

            // Check if user has access to this message
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Id == message.ConversationId);

            if (conversation == null || (conversation.BuyerId != userId && conversation.TravelerId != userId))
                return "Access denied";

            // Create a report (you might want to add a MessageReport entity)
            // For now, we'll just return success
            return "";
        }
    }
}
