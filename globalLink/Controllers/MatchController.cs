using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MatchController : ControllerBase
    {
        private readonly IMatchService _matchService;
        private readonly IAuthService _authService;

        public MatchController(IMatchService matchService, IAuthService authService)
        {
            _matchService = matchService;
            _authService = authService;
        }


        [HttpGet("{matchId}")]
        public async Task<IActionResult> GetMatchDetails(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var match = await _matchService.GetMatchDetailsAsync(matchId, userId);
                return Ok(match);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-matches")]
        public async Task<IActionResult> GetUserMatches([FromQuery] string? status = null)
        {
            try
            {
                var userId = _authService.getUserId();
                var matches = await _matchService.GetUserMatchesAsync(userId, status);
                return Ok(matches);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get match ID by offer ID - Works for both buyers and travelers
        /// </summary>
        /// <param name="offerId">The offer ID</param>
        /// <returns>Match ID if user is authorized (buyer or traveler related to the offer)</returns>
        /// <remarks>
        /// Access validation:
        /// - For TravelerOffer: User must be the traveler who made the offer OR the buyer who owns the request
        /// - For BuyerOffer: User must be the buyer who made the offer OR the traveler who owns the trip
        /// 
        /// Returns only the matchId for payment processing.
        /// </remarks>
        [HttpGet("by-offer/{offerId}")]
        public async Task<IActionResult> GetMatchByOfferId(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var matchId = await _matchService.GetMatchByOfferIdAsync(offerId, userId);
                
                if (matchId == null)
                    return NotFound(new { message = "Match not found for this offer" });
                
                return Ok(new { matchId = matchId });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Generate OTP for receiving item - BUYER ONLY
        /// </summary>
        /// <param name="matchId">The match ID</param>
        /// <returns>6-digit OTP code that buyer shares with traveler</returns>
        /// <remarks>
        /// **Who can call this:** Only the BUYER associated with this match
        /// 
        /// **When to call:** After the plane has arrived (match status must be "PlaneArrived")
        /// 
        /// **How it works:**
        /// 1. Buyer calls this endpoint to generate a 6-digit OTP
        /// 2. Buyer receives the OTP in the response
        /// 3. Buyer shares the OTP with the traveler in person when traveler arrives to deliver
        /// 4. Traveler uses the OTP to verify delivery via POST /api/Match/{matchId}/verify-receive-otp
        /// 
        /// **Requirements:**
        /// - User must be a buyer (IsBuyerEnabled = true)
        /// - User must be the buyer for this specific match
        /// - Match status must be "PlaneArrived"
        /// </remarks>
        [HttpPost("{matchId}/generate-receive-otp")]
        public async Task<IActionResult> GenerateReceiveOtp(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _matchService.GenerateReceiveOtpAsync(matchId, userId);
                
                // If result is a 6-digit number, it's the OTP (success)
                if (!string.IsNullOrEmpty(result) && result.Length == 6 && result.All(char.IsDigit))
                    return Ok(new { message = "OTP generated successfully", otp = result });
                
                // Otherwise, it's an error message
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{matchId}/verify-receive-otp")]
        public async Task<IActionResult> VerifyReceiveOtp(string matchId, [FromBody] VerifyOtpModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = _authService.getUserId();
                var result = await _matchService.VerifyReceiveOtpAsync(matchId, userId, model.Otp);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Receive OTP verified successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{matchId}/analytics")]
        public async Task<IActionResult> GetMatchAnalytics(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var analytics = await _matchService.GetMatchAnalyticsAsync(matchId, userId);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveMatches()
        {
            try
            {
                var userId = _authService.getUserId();
                var matches = await _matchService.GetActiveMatchesAsync(userId);
                return Ok(matches);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{matchId}/disputes")]
        public async Task<IActionResult> CreateDispute(string matchId, [FromBody] CreateDisputeModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = _authService.getUserId();
                var result = await _matchService.CreateDisputeAsync(matchId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Dispute created successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{matchId}/disputes")]
        public async Task<IActionResult> GetMatchDisputes(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var disputes = await _matchService.GetMatchDisputesAsync(matchId, userId);
                return Ok(disputes);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("disputes/{disputeId}/resolve")]
        public async Task<IActionResult> ResolveDispute(string disputeId, [FromBody] ResolveDisputeModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = _authService.getUserId();
                var result = await _matchService.ResolveDisputeAsync(disputeId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Dispute resolved successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{matchId}/tracking")]
        public async Task<IActionResult> GetOrderTracking(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var tracking = await _matchService.GetOrderTrackingAsync(matchId, userId);
                return Ok(tracking);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{matchId}/confirm-item-received")]
        public async Task<IActionResult> ConfirmItemReceived(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _matchService.ConfirmItemReceivedAsync(matchId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Item receipt confirmed successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{matchId}/confirm-plane-arrived")]
        public async Task<IActionResult> ConfirmPlaneArrived(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _matchService.ConfirmPlaneArrivedAsync(matchId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Plane arrival confirmed successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get item details for a match - Works for both buyers and travelers
        /// </summary>
        /// <param name="matchId">The match ID</param>
        /// <returns>Item details from both buyer request and traveler trip</returns>
        /// <remarks>
        /// Returns:
        /// - Request Item Details: Description, Photos, Packages (with quantity, dimensions, declared value)
        /// - Trip Item Details: Description (Notes), Route, Capacity
        /// 
        /// Access validation:
        /// - Only the buyer or traveler associated with this match can access the data
        /// </remarks>
        [HttpGet("{matchId}/item-details")]
        public async Task<IActionResult> GetMatchItemDetails(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var itemDetails = await _matchService.GetMatchItemDetailsAsync(matchId, userId);
                return Ok(itemDetails);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class VerifyOtpModel
    {
        [Required]
        public string Otp { get; set; } = default!;
    }
}
