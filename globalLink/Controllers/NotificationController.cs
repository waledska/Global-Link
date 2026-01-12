using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly IAuthService _authService;

        public NotificationController(INotificationService notificationService, IAuthService authService)
        {
            _notificationService = notificationService;
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification([FromBody] CreateNotificationModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _notificationService.CreateNotificationAsync(userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Notification created successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUserNotifications([FromQuery] bool? isRead = null)
        {
            try
            {
                var userId = _authService.getUserId();
                var notifications = await _notificationService.GetUserNotificationsAsync(userId, isRead);
                return Ok(notifications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{notificationId}/read")]
        public async Task<IActionResult> MarkNotificationAsRead(string notificationId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _notificationService.MarkNotificationAsReadAsync(notificationId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Notification marked as read" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("mark-all-read")]
        public async Task<IActionResult> MarkAllNotificationsAsRead()
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _notificationService.MarkAllNotificationsAsReadAsync(userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "All notifications marked as read" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{notificationId}")]
        public async Task<IActionResult> DeleteNotification(string notificationId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _notificationService.DeleteNotificationAsync(notificationId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Notification deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("delete-all")]
        public async Task<IActionResult> DeleteAllNotifications()
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _notificationService.DeleteAllNotificationsAsync(userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "All notifications deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("unread")]
        public async Task<IActionResult> GetUnreadNotifications()
        {
            try
            {
                var userId = _authService.getUserId();
                var notifications = await _notificationService.GetUnreadNotificationsAsync(userId);
                return Ok(notifications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadNotificationCount()
        {
            try
            {
                var userId = _authService.getUserId();
                var count = await _notificationService.GetUnreadNotificationCountAsync(userId);
                return Ok(new { count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("analytics")]
        public async Task<IActionResult> GetNotificationAnalytics()
        {
            try
            {
                var userId = _authService.getUserId();
                var analytics = await _notificationService.GetNotificationAnalyticsAsync(userId);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
