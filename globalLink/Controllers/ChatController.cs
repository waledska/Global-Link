using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly IAuthService _authService;

        public ChatController(IChatService chatService, IAuthService authService)
        {
            _chatService = chatService;
            _authService = authService;
        }

        /// <summary>
        /// Initialize a conversation between buyer and traveler for a paid request.
        /// This should be called when sending the first message.
        /// Validates:
        /// - Payment is completed for the given request
        /// - Current user is either buyer or traveler for that match
        /// Returns the conversationId to be used for further chat APIs.
        /// </summary>
        [HttpPost("conversations/init")]
        public async Task<IActionResult> InitConversation([FromBody] InitConversationModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.RequestId) || string.IsNullOrWhiteSpace(model.OtherUserId))
                    return BadRequest(new { message = "RequestId and OtherUserId are required." });

                var userId = _authService.getUserId();
                var (conversationId, error) = await _chatService.InitConversationAsync(model.RequestId, userId, model.OtherUserId);

                if (!string.IsNullOrEmpty(error))
                    return BadRequest(new { message = error });

                return Ok(new { conversationId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get all user conversations (with unread count)
        /// </summary>
        [HttpGet("conversations")]
        public async Task<IActionResult> GetUserConversations()
        {
            try
            {
                var userId = _authService.getUserId();
                var conversations = await _chatService.GetUserConversationsAsync(userId);
                return Ok(conversations);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Resolve an existing conversation id between the current user and another user for a given request.
        /// Does NOT create a new conversation; returns null if none exists.
        /// Also validates that chat is allowed (payment completed).
        /// </summary>
        [HttpGet("conversations/resolve")]
        public async Task<IActionResult> ResolveConversation([FromQuery] string? requestId, [FromQuery] string? otherUserId)
        {
            try
            {
                // Validate requestId
                if (string.IsNullOrWhiteSpace(requestId))
                    return BadRequest(new { message = "requestId is required and cannot be null or empty." });

                // Validate otherUserId
                if (string.IsNullOrWhiteSpace(otherUserId))
                    return BadRequest(new { message = "otherUserId is required and cannot be null or empty." });

                // Validate GUID format for requestId
                if (!Guid.TryParse(requestId, out _))
                    return BadRequest(new { message = "requestId must be a valid GUID format." });

                // Validate GUID format for otherUserId
                if (!Guid.TryParse(otherUserId, out _))
                    return BadRequest(new { message = "otherUserId must be a valid GUID format." });

                var userId = _authService.getUserId();
                
                // Validate current user is not the same as otherUserId
                if (userId == otherUserId)
                    return BadRequest(new { message = "otherUserId cannot be the same as the current user." });

                var (conversationId, error) = await _chatService.GetConversationIdAsync(requestId, userId, otherUserId);

                if (!string.IsNullOrEmpty(error))
                    return BadRequest(new { message = error });

                return Ok(new { conversationId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"An error occurred: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get conversation details with participant info
        /// </summary>
        [HttpGet("conversations/{conversationId}")]
        public async Task<IActionResult> GetConversationDetails(string conversationId)
        {
            try
            {
                var userId = _authService.getUserId();
                var conversation = await _chatService.GetConversationDetailsAsync(conversationId, userId);
                return Ok(conversation);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get messages in a conversation (paginated)
        /// </summary>
        [HttpGet("conversations/{conversationId}/messages")]
        public async Task<IActionResult> GetConversationMessages(string conversationId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            try
            {
                var userId = _authService.getUserId();
                var messages = await _chatService.GetConversationMessagesAsync(conversationId, userId, page, pageSize);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Send a text message (also available via SignalR for real-time)
        /// </summary>
        [HttpPost("conversations/{conversationId}/messages")]
        public async Task<IActionResult> SendMessage(string conversationId, [FromBody] SendMessageModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _chatService.SendMessageAsync(conversationId, userId, model.Message, "text");
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Message sent successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Mark all messages in a conversation as read
        /// </summary>
        [HttpPut("conversations/{conversationId}/mark-all-read")]
        public async Task<IActionResult> MarkAllMessagesAsRead(string conversationId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _chatService.MarkAllMessagesAsReadAsync(conversationId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "All messages marked as read" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get total unread message count for badge display
        /// </summary>
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadMessageCount()
        {
            try
            {
                var userId = _authService.getUserId();
                var count = await _chatService.GetUnreadMessageCountAsync(userId);
                return Ok(new { count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class SendMessageModel
    {
        public string Message { get; set; } = default!;
    }

    public class InitConversationModel
    {
        public string RequestId { get; set; } = default!;
        public string OtherUserId { get; set; } = default!;
    }
}
