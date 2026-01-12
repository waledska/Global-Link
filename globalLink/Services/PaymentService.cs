using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.EntityFrameworkCore;

namespace globalLink.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;

        public PaymentService(ApplicationDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        #region Card Management

        public async Task<string> AddCardAsync(string userId, AddCardModel model)
        {
            // If this is set as default, unset other default cards
            if (model.IsDefault)
            {
                var existingCards = await _context.PaymentMethods
                    .Where(pm => pm.UserId == userId && pm.IsDefault)
                    .ToListAsync();

                foreach (var card in existingCards)
                {
                    card.IsDefault = false;
                }
            }

            var paymentMethod = new PaymentMethod
            {
                UserId = userId,
                CardNumber = model.CardNumber,
                CardHolderName = model.CardHolderName,
                ExpirationMonth = model.ExpirationMonth,
                ExpirationYear = model.ExpirationYear,
                Cvv = model.Cvv,
                IsDefault = model.IsDefault
            };

            _context.PaymentMethods.Add(paymentMethod);
            await _context.SaveChangesAsync();

            return "";
        }

        public async Task<IEnumerable<CardModel>> GetUserCardsAsync(string userId)
        {
            return await _context.PaymentMethods
                .Where(pm => pm.UserId == userId)
                .OrderByDescending(pm => pm.IsDefault)
                .ThenByDescending(pm => pm.CreatedAt)
                .Select(pm => new CardModel
                {
                    Id = pm.Id.ToString(),
                    LastFourDigits = pm.CardNumber.Substring(Math.Max(0, pm.CardNumber.Length - 4)),
                    CardHolderName = pm.CardHolderName,
                    ExpirationMonth = pm.ExpirationMonth,
                    ExpirationYear = pm.ExpirationYear,
                    IsDefault = pm.IsDefault,
                    CreatedAt = pm.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<string> UpdateCardAsync(string cardId, string userId, UpdateCardModel model)
        {
            var card = await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.Id.ToString() == cardId && pm.UserId == userId);

            if (card == null)
                return "Card not found";

            // Update fields if provided
            if (!string.IsNullOrEmpty(model.CardHolderName))
                card.CardHolderName = model.CardHolderName;

            if (!string.IsNullOrEmpty(model.ExpirationMonth))
                card.ExpirationMonth = model.ExpirationMonth;

            if (!string.IsNullOrEmpty(model.ExpirationYear))
                card.ExpirationYear = model.ExpirationYear;

            if (!string.IsNullOrEmpty(model.Cvv))
                card.Cvv = model.Cvv;

            // Handle default status
            if (model.IsDefault.HasValue && model.IsDefault.Value && !card.IsDefault)
            {
                // Unset other default cards
                var otherCards = await _context.PaymentMethods
                    .Where(pm => pm.UserId == userId && pm.IsDefault && pm.Id != card.Id)
                    .ToListAsync();

                foreach (var otherCard in otherCards)
                {
                    otherCard.IsDefault = false;
                }

                card.IsDefault = true;
            }

            card.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return "";
        }

        public async Task<string> DeleteCardAsync(string cardId, string userId)
        {
            var card = await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.Id.ToString() == cardId && pm.UserId == userId);

            if (card == null)
                return "Card not found";

            _context.PaymentMethods.Remove(card);
            await _context.SaveChangesAsync();

            return "";
        }

        #endregion

        #region Payment Flow

        public async Task<string> ProcessPaymentAsync(string matchId, string userId, ProcessPaymentModel model)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Trip)
                .Include(m => m.Buyer)
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId && m.BuyerId == userId);

            if (match == null)
                return "Match not found or access denied";

            if (match.Status != "Created")
                return "Match must be in Created status to process payment";

            // Check if payment already processed
            var existingTransaction = await _context.EscrowTransactions
                .FirstOrDefaultAsync(t => t.MatchId.ToString() == matchId);

            if (existingTransaction != null)
                return "Payment already processed for this match";

            // Get payment method
            var paymentMethod = await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.Id.ToString() == model.PaymentMethodId && pm.UserId == userId);

            if (paymentMethod == null)
                return "Payment method not found";

            // Calculate platform fee
            var platformFee = CalculatePlatformFee(model.AgreedPrice);

            // SIMULATED PAYMENT - Create escrow and process payment in one step
            var paymentIntentId = $"pi_{Guid.NewGuid().ToString("N")[..24]}";

            var transaction = new EscrowTransaction
            {
                MatchId = Guid.Parse(matchId),
                BuyerId = userId,
                TravelerId = match.TravelerId,
                AgreedPrice = model.AgreedPrice,
                PlatformFee = platformFee,
                Status = "Paid",
                PaymentIntentId = paymentIntentId,
                PaymentMethodId = model.PaymentMethodId,
                CompletedAt = DateTime.UtcNow,
                Notes = model.Notes
            };

            _context.EscrowTransactions.Add(transaction);

            // Update match status to Paid
            match.Status = "Paid";
            match.PaidAt = DateTime.UtcNow;
            match.UpdatedAt = DateTime.UtcNow;

            try
            {
            await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return $"Database error: {ex.Message}";
            }

            // Send email notification
            try
            {
                var lastFour = paymentMethod.CardNumber.Substring(Math.Max(0, paymentMethod.CardNumber.Length - 4));
                var emailSubject = "Payment Successful - Global Link";
                var emailBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #2c3e50;'>Payment Successful!</h2>
                        <p>Dear {match.Buyer.FirstName},</p>
                        <p>You have successfully paid <strong>${transaction.AgreedPrice:F2}</strong> for your order on Global Link.</p>
                        <p>Payment method: Visa ending in {lastFour}</p>
                        <p>Transaction ID: {transaction.Id}</p>
                        <p>Your order is now being processed.</p>
                        <hr style='border: 1px solid #eee;'>
                        <p style='color: #7f8c8d; font-size: 12px;'>
                            <strong>Note:</strong> This is a simulated payment for educational purposes.
                        </p>
                        <p>Thank you for using Global Link!</p>
                    </body>
                    </html>";

                await _emailSender.SendEmailAsync(match.Buyer.Email, emailSubject, emailBody);
            }
            catch { }

            return "";
        }

        public async Task<IEnumerable<PaymentTransactionModel>> GetUserPaymentsAsync(string userId)
        {
            return await _context.EscrowTransactions
                .Where(t => t.BuyerId == userId || t.TravelerId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new PaymentTransactionModel
                {
                    Id = t.Id.ToString(),
                    MatchId = t.MatchId.ToString(),
                    Amount = t.AgreedPrice,
                    Status = t.Status,
                    PaymentMethod = t.PaymentMethodId != null ? "Visa •••• " + t.PaymentMethodId.Substring(Math.Max(0, t.PaymentMethodId.Length - 4)) : null,
                    CreatedAt = t.CreatedAt,
                    CompletedAt = t.CompletedAt
                })
                .ToListAsync();
        }

        public async Task<string> ReleasePaymentToTravelerAsync(string matchId, string userId)
        {
            var match = await _context.Matches
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Match not found";

            // Only traveler or system can release payment
            if (match.TravelerId != userId)
                return "Access denied";

            if (match.Status != "Delivered")
                return "Match must be in Delivered status";

            var transaction = await _context.EscrowTransactions
                .FirstOrDefaultAsync(t => t.MatchId.ToString() == matchId && t.Status == "Paid");

            if (transaction == null)
                return "No paid transaction found";

            // Create payout
            var payout = new Payout
            {
                EscrowTransactionId = transaction.Id,
                TravelerId = match.TravelerId,
                Amount = transaction.AgreedPrice - transaction.PlatformFee,
                Status = "Pending"
            };

            _context.Payouts.Add(payout);

            // Process payout immediately (simulated)
            var transferId = $"tr_{Guid.NewGuid().ToString("N")[..24]}";
            payout.Status = "Completed";
            payout.TransferId = transferId;
            payout.ProcessedAt = DateTime.UtcNow;
            payout.CompletedAt = DateTime.UtcNow;

            // Update transaction and match
            transaction.Status = "Released";
            transaction.ReleasedAt = DateTime.UtcNow;

            match.Status = "Completed";
            match.CompletedAt = DateTime.UtcNow;
            match.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Send email notification
            try
            {
                var emailSubject = "Payment Received - Global Link";
                var emailBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #27ae60;'>Money Received!</h2>
                        <p>Dear {match.Traveler.FirstName},</p>
                        <p>You have received <strong>${payout.Amount:F2}</strong> in your account from Global Link.</p>
                        <p>Transaction ID: {payout.Id}</p>
                        <p>Transfer ID: {transferId}</p>
                        <hr style='border: 1px solid #eee;'>
                        <p style='color: #7f8c8d; font-size: 12px;'>
                            <strong>Note:</strong> This is a simulated payout for educational purposes.
                        </p>
                        <p>Thank you for delivering with Global Link!</p>
                    </body>
                    </html>";

                await _emailSender.SendEmailAsync(match.Traveler.Email, emailSubject, emailBody);
            }
            catch { }

            return "";
        }

        #endregion

        private decimal CalculatePlatformFee(decimal amount)
        {
            return Math.Round(amount * 0.10m, 2); // 10% platform fee
        }
    }
}
