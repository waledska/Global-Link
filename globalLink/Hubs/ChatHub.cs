using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using globalLink.Services;

namespace globalLink.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");
                await base.OnConnectedAsync();
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"User_{userId}");
                await base.OnDisconnectedAsync(exception);
            }
        }

        public async Task JoinConversation(string conversationId)
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Conversation_{conversationId}");
                
                // Check if user has access to this conversation
                var hasAccess = await _chatService.HasAccessToConversationAsync(conversationId, userId);
                if (hasAccess)
                {
                    await Clients.Group($"Conversation_{conversationId}").SendAsync("UserJoined", userId);
                }
            }
        }

        public async Task LeaveConversation(string conversationId)
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Conversation_{conversationId}");
                await Clients.Group($"Conversation_{conversationId}").SendAsync("UserLeft", userId);
            }
        }

        public async Task SendMessage(string conversationId, string message, string? messageType = "text")
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                // Force all user messages to be plain text (business rule: only text chat)
                var result = await _chatService.SendMessageAsync(conversationId, userId, message, "text");
                
                if (string.IsNullOrEmpty(result))
                {
                    await Clients.Group($"Conversation_{conversationId}").SendAsync("MessageReceived", new
                    {
                        ConversationId = conversationId,
                        FromUserId = userId,
                        Message = message,
                        MessageType = "text",
                        Timestamp = DateTime.UtcNow
                    });
                }
                else
                {
                    await Clients.Caller.SendAsync("Error", result);
                }
            }
        }

        public async Task Typing(string conversationId, bool isTyping)
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                await Clients.GroupExcept($"Conversation_{conversationId}", Context.ConnectionId)
                    .SendAsync("UserTyping", new { UserId = userId, IsTyping = isTyping });
            }
        }

        public async Task MarkAsRead(string conversationId, string messageId)
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                await _chatService.MarkMessageAsReadAsync(messageId, userId);
                await Clients.Group($"Conversation_{conversationId}").SendAsync("MessageRead", new
                {
                    MessageId = messageId,
                    ReadByUserId = userId,
                    ReadAt = DateTime.UtcNow
                });
            }
        }

        public async Task GetConversationHistory(string conversationId, int page = 1, int pageSize = 50)
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                var messages = await _chatService.GetConversationMessagesAsync(conversationId, userId, page, pageSize);
                await Clients.Caller.SendAsync("ConversationHistory", messages);
            }
        }

        private string? GetUserId()
        {
            return Context.User?.FindFirst("uid")?.Value;
        }
    }
}
