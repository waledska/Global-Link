using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;
        private readonly IAuthService _authService;

        public RatingController(IRatingService ratingService, IAuthService authService)
        {
            _ratingService = ratingService;
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRating([FromBody] CreateRatingRequestModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _ratingService.CreateRatingAsync(userId, model.ToUserId, model.RequestId, model.Rating);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Rating created successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{ratingId}")]
        public async Task<IActionResult> GetRatingDetails(string ratingId)
        {
            try
            {
                var userId = _authService.getUserId();
                var rating = await _ratingService.GetRatingDetailsAsync(ratingId, userId);
                return Ok(rating);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserRatings(string userId, [FromQuery] string? roleContext = null)
        {
            try
            {
                var ratings = await _ratingService.GetUserRatingsAsync(userId, roleContext);
                return Ok(ratings);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{ratingId}")]
        public async Task<IActionResult> UpdateRating(string ratingId, [FromBody] UpdateRatingModel model)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _ratingService.UpdateRatingAsync(ratingId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Rating updated successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{ratingId}")]
        public async Task<IActionResult> DeleteRating(string ratingId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _ratingService.DeleteRatingAsync(ratingId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Rating deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}/analytics")]
        public async Task<IActionResult> GetUserRatingAnalytics(string userId)
        {
            try
            {
                var analytics = await _ratingService.GetUserRatingAnalyticsAsync(userId);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}/summary")]
        public async Task<IActionResult> GetUserRatingSummary(string userId)
        {
            try
            {
                var summary = await _ratingService.GetUserRatingSummaryAsync(userId);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}/recent")]
        public async Task<IActionResult> GetRecentRatings(string userId, [FromQuery] int count = 10)
        {
            try
            {
                var ratings = await _ratingService.GetRecentRatingsAsync(userId, count);
                return Ok(ratings);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("can-rate")]
        public async Task<IActionResult> CanRateUser([FromQuery] string toUserId, [FromQuery] string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var canRate = await _ratingService.CanRateUserAsync(userId, toUserId, requestId);
                return Ok(new { canRate });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("has-rated")]
        public async Task<IActionResult> HasRatedUser([FromQuery] string toUserId, [FromQuery] string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var hasRated = await _ratingService.HasRatedUserAsync(userId, toUserId, requestId);
                return Ok(new { hasRated });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}/average")]
        public async Task<IActionResult> GetUserAverageRating(string userId, [FromQuery] string? roleContext = null)
        {
            try
            {
                var averageRating = await _ratingService.GetUserAverageRatingAsync(userId, roleContext);
                return Ok(new { averageRating });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}/count")]
        public async Task<IActionResult> GetUserRatingCount(string userId, [FromQuery] string? roleContext = null)
        {
            try
            {
                var count = await _ratingService.GetUserRatingCountAsync(userId, roleContext);
                return Ok(new { count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}/distribution")]
        public async Task<IActionResult> GetUserRatingDistribution(string userId)
        {
            try
            {
                var distribution = await _ratingService.GetUserRatingDistributionAsync(userId);
                return Ok(distribution);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class CreateRatingRequestModel
    {
        public string ToUserId { get; set; } = default!;
        public string RequestId { get; set; } = default!;
        public CreateRatingModel Rating { get; set; } = default!;
    }
}
