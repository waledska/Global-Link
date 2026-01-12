using globalLink.Services;
using globalLink.vModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace globalLink.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IAuthService _authService;

        public PaymentController(IPaymentService paymentService, IAuthService authService)
        {
            _paymentService = paymentService;
            _authService = authService;
        }

        #region Card Management

        /// <summary>
        /// Add a new card/visa for payment
        /// </summary>
        [HttpPost("cards")]
        public async Task<IActionResult> AddCard([FromBody] AddCardModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = _authService.getUserId();
                var result = await _paymentService.AddCardAsync(userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Card added successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get all user's cards
        /// </summary>
        [HttpGet("cards")]
        public async Task<IActionResult> GetUserCards()
        {
            try
            {
                var userId = _authService.getUserId();
                var cards = await _paymentService.GetUserCardsAsync(userId);
                return Ok(cards);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update a card
        /// </summary>
        [HttpPut("cards/{cardId}")]
        public async Task<IActionResult> UpdateCard(string cardId, [FromBody] UpdateCardModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = _authService.getUserId();
                var result = await _paymentService.UpdateCardAsync(cardId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Card updated successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Delete a card
        /// </summary>
        [HttpDelete("cards/{cardId}")]
        public async Task<IActionResult> DeleteCard(string cardId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _paymentService.DeleteCardAsync(cardId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Card deleted successfully" });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        #endregion

        #region Payment Flow

        /// <summary>
        /// Process payment for a match (Buyer pays) - Creates escrow and processes payment in one step
        /// Updates match status to "Paid"
        /// </summary>
        [HttpPost("matches/{matchId}/pay")]
        public async Task<IActionResult> ProcessPayment(string matchId, [FromBody] ProcessPaymentModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = _authService.getUserId();
                var result = await _paymentService.ProcessPaymentAsync(matchId, userId, model);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Payment processed successfully. Match status updated to Paid." });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get all user payments (as buyer or traveler)
        /// </summary>
        [HttpGet("transactions")]
        public async Task<IActionResult> GetUserPayments()
        {
            try
            {
                var userId = _authService.getUserId();
                var payments = await _paymentService.GetUserPaymentsAsync(userId);
                return Ok(payments);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Release payment to traveler (When delivery is completed) - Updates match status to "Completed"
        /// </summary>
        [HttpPost("matches/{matchId}/release")]
        public async Task<IActionResult> ReleasePaymentToTraveler(string matchId)
        {
            try
            {
                var userId = _authService.getUserId();
                var result = await _paymentService.ReleasePaymentToTravelerAsync(matchId, userId);
                
                if (string.IsNullOrEmpty(result))
                    return Ok(new { message = "Payment released to traveler successfully. Match completed." });
                
                return BadRequest(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        #endregion
    }
}
