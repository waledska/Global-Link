using globalLink.Services;
using globalLink.vModels;
using globalLink.DataAndContext.ModelsForProject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OfferController : ControllerBase
    {
        private readonly IOfferService _offerService;
        private readonly IAuthService _authService;

        public OfferController(IOfferService offerService, IAuthService authService)
        {
            _offerService = offerService;
            _authService = authService;
        }

        /// <summary>
        /// Traveler creates offer on buyer request
        /// </summary>
        /// <param name="requestId">The buyer request ID (from URL path)</param>
        /// <param name="model">Request body must include: TravelerTripId (required), Price (required), Message (optional)</param>
        /// <returns>Success message</returns>
        // Traveler creates offer on buyer request
        [HttpPost("request/{requestId}")]
        public async Task<IActionResult> CreateOffer(string requestId, [FromBody] CreateOfferModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = _authService.getUserId();
                var result = await _offerService.CreateOfferAsync(userId, requestId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Offer created successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Buyer creates offer on traveler trip
        /// </summary>
        /// <param name="tripId">The traveler trip ID (from URL path)</param>
        /// <param name="model">Request body must include: RequestId (required - buyer's request), Price (required), Message (optional)</param>
        /// <returns>Success message</returns>
        // NEW: Buyer creates offer on traveler trip
        [HttpPost("trip/{tripId}")]
        public async Task<IActionResult> CreateBuyerOffer(string tripId, [FromBody] CreateBuyerOfferModel model)
        {
            try
            {
                // Check if model is null (binding failed)
                if (model == null)
                    return BadRequest(new { message = "Request body is required and must include requestId, price, and optional message" });

                // Explicitly check RequestId
                if (string.IsNullOrWhiteSpace(model.RequestId))
                    return BadRequest(new { message = "RequestId is required. Please provide the ID of your buyer request." });

                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .Select(x => new { Field = x.Key, Errors = x.Value?.Errors.Select(e => e.ErrorMessage) });
                    return BadRequest(new { message = "Validation failed", errors = errors });
                }

                var userId = _authService.getUserId();
                var result = await _offerService.CreateBuyerOfferAsync(userId, tripId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Buyer offer created successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{offerId}")]
        public async Task<IActionResult> GetOfferDetails(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var offer = await _offerService.GetOfferDetailsAsync(offerId, userId);
                return Ok(offer);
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

        [HttpGet("my-offers")]
        public async Task<IActionResult> GetUserOffers([FromQuery] string? status = null)
        {
            try
            {
                var userId = _authService.getUserId();
                var offers = await _offerService.GetUserOffersAsync(userId, 
                    string.IsNullOrEmpty(status) ? null : Enum.Parse<OfferStatus>(status));
                return Ok(offers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("request/{requestId}")]
        public async Task<IActionResult> GetRequestOffers(string requestId)
        {
            try
            {
                var userId = _authService.getUserId();
                var offers = await _offerService.GetRequestOffersAsync(requestId, userId);
                return Ok(offers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // NEW: Get all offers on a specific trip
        [HttpGet("trip/{tripId}")]
        public async Task<IActionResult> GetTripOffers(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var offers = await _offerService.GetTripOffersAsync(tripId, userId);
                return Ok(offers);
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

        [HttpPut("{offerId}")]
        public async Task<IActionResult> UpdateOffer(string offerId, [FromBody] UpdateOfferModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = _authService.getUserId();
                var result = await _offerService.UpdateOfferAsync(offerId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Offer updated successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{offerId}")]
        public async Task<IActionResult> DeleteOffer(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _offerService.DeleteOfferAsync(offerId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Offer deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{offerId}/accept")]
        public async Task<IActionResult> AcceptOffer(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _offerService.AcceptOfferAsync(offerId, userId);
                
                if (result.Success)
                {
                    // Always return match object and offerId
                    // Frontend can check if current user is buyer to show payment option
                    return Ok(new 
                    { 
                        message = "Offer accepted successfully. Match created.",
                        match = result.Match,
                        offerId = result.OfferId,
                        buyerId = result.BuyerId,
                        note = result.BuyerId == userId 
                            ? "You are the buyer. Please proceed to payment using the matchId." 
                            : "The buyer will be notified to proceed with payment. You can get the match using GET /api/Match/by-offer/{offerId}"
                    });
                }
                
                return BadRequest(new { message = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{offerId}/reject")]
        public async Task<IActionResult> RejectOffer(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _offerService.RejectOfferAsync(offerId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Offer rejected successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{offerId}/withdraw")]
        public async Task<IActionResult> WithdrawOffer(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _offerService.WithdrawOfferAsync(offerId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Offer withdrawn successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{offerId}/counter-offer")]
        public async Task<IActionResult> CreateCounterOffer(string offerId, [FromBody] CreateCounterOfferModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = _authService.getUserId();
                var result = await _offerService.CreateCounterOfferAsync(offerId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Counter offer created successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{offerId}/counter-offers")]
        public async Task<IActionResult> GetCounterOffers(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var counterOffers = await _offerService.GetCounterOffersAsync(offerId, userId);
                return Ok(counterOffers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("counter-offers/{counterOfferId}/accept")]
        public async Task<IActionResult> AcceptCounterOffer(string counterOfferId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _offerService.AcceptCounterOfferAsync(counterOfferId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Counter offer accepted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("counter-offers/{counterOfferId}/reject")]
        public async Task<IActionResult> RejectCounterOffer(string counterOfferId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _offerService.RejectCounterOfferAsync(counterOfferId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Counter offer rejected successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{offerId}/analytics")]
        public async Task<IActionResult> GetOfferAnalytics(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var analytics = await _offerService.GetOfferAnalyticsAsync(offerId, userId);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("recommended")]
        public async Task<IActionResult> GetRecommendedOffers()
        {
            try
            {
                var userId = _authService.getUserId();
                var offers = await _offerService.GetRecommendedOffersAsync(userId);
                return Ok(offers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /*
        [HttpPost("{offerId}/messages")]
        public async Task<IActionResult> SendOfferMessage(string offerId, [FromBody] SendMessageModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = _authService.getUserId();
                var result = await _offerService.SendOfferMessageAsync(offerId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Message sent successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{offerId}/messages")]
        public async Task<IActionResult> GetOfferMessages(string offerId)
        {
            try
            {
                var userId = _authService.getUserId();
                var messages = await _offerService.GetOfferMessagesAsync(offerId, userId);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        */
    }
}
