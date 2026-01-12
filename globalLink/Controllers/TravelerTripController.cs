using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TravelerTripController : ControllerBase
    {
        private readonly ITravelerTripService _travelerTripService;
        private readonly IAuthService _authService;

        public TravelerTripController(ITravelerTripService travelerTripService, IAuthService authService)
        {
            _travelerTripService = travelerTripService;
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTrip([FromBody] CreateTripModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = _authService.getUserId();
                var result = await _travelerTripService.CreateTripAsync(userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Trip created successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{tripId}")]
        public async Task<IActionResult> GetTripDetails(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var trip = await _travelerTripService.GetTripDetailsAsync(tripId, userId);
                return Ok(trip);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-trips")]
        public async Task<IActionResult> GetUserTrips([FromQuery] string? status = null)
        {
            try
            {
                var userId = _authService.getUserId();
                var trips = await _travelerTripService.GetUserTripsAsync(userId, status);
                return Ok(trips);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{tripId}")]
        public async Task<IActionResult> UpdateTrip(string tripId, [FromBody] UpdateTripModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = _authService.getUserId();
                var result = await _travelerTripService.UpdateTripAsync(tripId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Trip updated successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{tripId}")]
        public async Task<IActionResult> DeleteTrip(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _travelerTripService.DeleteTripAsync(tripId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Trip deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{tripId}/start")]
        public async Task<IActionResult> StartTrip(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _travelerTripService.StartTripAsync(tripId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Trip started successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{tripId}/complete")]
        public async Task<IActionResult> CompleteTrip(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _travelerTripService.CompleteTripAsync(tripId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Trip completed successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{tripId}/cancel")]
        public async Task<IActionResult> CancelTrip(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _travelerTripService.CancelTripAsync(tripId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Trip cancelled successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("search")]
        public async Task<IActionResult> SearchTrips([FromBody] SearchTripsModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var trips = await _travelerTripService.SearchTripsAsync(model);
                return Ok(trips);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableTrips([FromQuery] string? fromCountry = null, [FromQuery] string? toCountry = null, [FromQuery] DateTime? departureDate = null)
        {
            try
            {
                var trips = await _travelerTripService.GetAvailableTripsAsync(fromCountry, toCountry, departureDate);
                return Ok(trips);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{tripId}/capacity")]
        public async Task<IActionResult> UpdateTripCapacity(string tripId, [FromBody] UpdateCapacityModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = _authService.getUserId();
                var result = await _travelerTripService.UpdateTripCapacityAsync(tripId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Trip capacity updated successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{tripId}/capacity")]
        public async Task<IActionResult> GetTripCapacity(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var capacity = await _travelerTripService.GetTripCapacityAsync(tripId, userId);
                return Ok(capacity);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{tripId}/analytics")]
        public async Task<IActionResult> GetTripAnalytics(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var analytics = await _travelerTripService.GetTripAnalyticsAsync(tripId, userId);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("earnings")]
        public async Task<IActionResult> GetTripEarnings([FromQuery] int? year = null, [FromQuery] int? month = null)
        {
            try
            {
                var userId = _authService.getUserId();
                var earnings = await _travelerTripService.GetTripEarningsAsync(userId, year, month);
                return Ok(earnings);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{tripId}/recommended-requests")]
        public async Task<IActionResult> GetRecommendedRequestsForTrip(string tripId)
        {
            try
            {
                var userId = _authService.getUserId();
                var requests = await _travelerTripService.GetRecommendedRequestsForTripAsync(tripId, userId);
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
