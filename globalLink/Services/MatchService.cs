using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.EntityFrameworkCore;

namespace globalLink.Services
{
    public class MatchService : IMatchService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPaymentService _paymentService;
        private readonly IEmailSender _emailSender;
        private readonly IUrlHelperService _urlHelper;

        public MatchService(ApplicationDbContext context, IPaymentService paymentService, IEmailSender emailSender, IUrlHelperService urlHelper)
        {
            _context = context;
            _paymentService = paymentService;
            _emailSender = emailSender;
            _urlHelper = urlHelper;
        }


        public async Task<MatchDetailsModel> GetMatchDetailsAsync(string matchId, string userId)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                    .ThenInclude(r => r.Buyer)
                .Include(m => m.Trip)
                    .ThenInclude(t => t.Traveler)
                .Include(m => m.Buyer)
                .Include(m => m.Traveler)
                .Include(m => m.Offer)
                .Include(m => m.EscrowTransactions)
                .Include(m => m.Disputes)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                throw new ArgumentException("Match not found");

            // Check if user has access to this match (works for both match types)
            bool hasAccess = match.TravelerId == userId || match.BuyerId == userId;
            if (!hasAccess)
                throw new UnauthorizedAccessException("Access denied");

            var disputes = match.Disputes.Select(d => new DisputeModel
            {
                Id = d.Id.ToString(),
                MatchId = d.MatchId.ToString(),
                RaisedByUserId = d.RaisedByUserId,
                RaisedByName = "User", // This would need to be populated from user data
                Reason = d.Reason,
                Description = d.Description,
                EvidenceUrl = d.EvidenceUrl,
                Status = d.Status,
                CreatedAt = d.CreatedAt,
                ResolvedAt = d.ResolvedAt,
                Resolution = d.Resolution
            }).ToList();

            EscrowTransactionModel? escrowTransaction = null;
            if (match.EscrowTransactions.Any())
            {
                var escrow = match.EscrowTransactions.First();
                escrowTransaction = new EscrowTransactionModel
                {
                    Id = escrow.Id.ToString(),
                    MatchId = escrow.MatchId.ToString(),
                    BuyerId = escrow.BuyerId,
                    TravelerId = escrow.TravelerId,
                    AgreedPrice = escrow.AgreedPrice,
                    PlatformFee = escrow.PlatformFee,
                    TravelerAmount = escrow.AgreedPrice - escrow.PlatformFee,
                    Status = escrow.Status,
                    PaymentIntentId = escrow.PaymentIntentId,
                    CreatedAt = escrow.CreatedAt,
                    CompletedAt = escrow.CompletedAt
                };
            }

            // Get counter offer count for the offer
            var counterOfferCount = await _context.OfferCounters
                .CountAsync(c => c.OfferId == match.OfferId);

            // Determine match type and build appropriate response
            string matchType;
            string title;
            string fromCountry, toCountry;
            DateTime? expectedDeliveryDate;
            RequestSummaryModel? requestSummary = null;
            TripSummaryModel? tripSummary = null;
            int offerCount = 0;

            if (match.RequestId.HasValue && match.Request != null)
            {
                // TRAVELER OFFER MATCH (traveler offered on buyer's request)
                matchType = "TravelerOffer";
                title = match.Request.Title;
                fromCountry = match.Request.FromCountry;
                toCountry = match.Request.ToCountry;
                expectedDeliveryDate = match.Request.TargetArrivalDate;

                // Get offer count for request
                offerCount = await _context.Offers
                    .CountAsync(o => o.RequestId == match.RequestId);

                // Calculate buyer rating
                var buyerRating = await _context.Ratings
                    .Where(r => r.ToUserId == match.Request.BuyerId && r.RoleContext == "TravelerRatesBuyer")
                    .AverageAsync(r => (decimal?)r.Score) ?? 0;

                requestSummary = new RequestSummaryModel
                {
                    Id = match.Request.Id.ToString(),
                    BuyerId = match.Request.BuyerId,
                    BuyerName = $"{match.Request.Buyer.FirstName} {match.Request.Buyer.LastName}",
                    BuyerAvatarUrl = _urlHelper.GetFullUrl(match.Request.Buyer.AvatarUrl),
                    BuyerRating = buyerRating,
                    Title = match.Request.Title,
                    Category = match.Request.Category,
                    ItemValue = match.Request.ItemValue,
                    ImageUrl = _urlHelper.GetFullUrl(match.Request.ImageUrl),
                    FromCountry = match.Request.FromCountry,
                    FromCity = match.Request.FromCity,
                    ToCountry = match.Request.ToCountry,
                    ToCity = match.Request.ToCity,
                    Description = match.Request.Description,
                    TargetArrivalDate = match.Request.TargetArrivalDate,
                    BudgetMax = match.Request.BudgetMax,
                    Urgency = match.Request.Urgency,
                    TotalPackages = match.Request.TotalPackages,
                    EstimatedTotalWeightKg = match.Request.EstimatedTotalWeightKg,
                    IsFragile = match.Request.IsFragile,
                    BatteryType = match.Request.BatteryType,
                    Status = match.Request.Status,
                    CreatedAt = match.Request.CreatedAt,
                    OfferCount = offerCount,
                    HasMatch = true
                };
            }
            else if (match.TravelerTripId.HasValue && match.Trip != null)
            {
                // BUYER OFFER MATCH (buyer offered on traveler's trip)
                matchType = "BuyerOffer";
                
                // Build title with proper null checks
                var fromCity = !string.IsNullOrEmpty(match.Trip.FromCity) ? match.Trip.FromCity : "Unknown";
                var toCity = !string.IsNullOrEmpty(match.Trip.ToCity) ? match.Trip.ToCity : "Unknown";
                title = $"Trip from {fromCity} to {toCity}";
                
                fromCountry = match.Trip.FromCountry;
                toCountry = match.Trip.ToCountry;
                expectedDeliveryDate = match.Trip.DepartureDate;

                // Get offer count for trip
                offerCount = await _context.Offers
                    .CountAsync(o => o.TravelerTripId == match.TravelerTripId);

                // Calculate traveler rating
                var travelerRating = await _context.Ratings
                    .Where(r => r.ToUserId == match.Trip.TravelerId && r.RoleContext == "BuyerRatesTraveler")
                    .AverageAsync(r => (decimal?)r.Score) ?? 0;

                tripSummary = new TripSummaryModel
                {
                    Id = match.Trip.Id.ToString(),
                    TravelerId = match.Trip.TravelerId,
                    TravelerName = $"{match.Trip.Traveler.FirstName} {match.Trip.Traveler.LastName}",
                    TravelerAvatarUrl = _urlHelper.GetFullUrl(match.Trip.Traveler.AvatarUrl),
                    TravelerRating = travelerRating,
                    FromCountry = match.Trip.FromCountry,
                    FromCity = match.Trip.FromCity,
                    ToCountry = match.Trip.ToCountry,
                    ToCity = match.Trip.ToCity,
                    DepartureDate = match.Trip.DepartureDate,
                    ReturnDate = match.Trip.ReturnDate,
                    CapacityKg = match.Trip.CapacityKg,
                    UsedCapacityKg = 0, // Would need to be calculated
                    AvailableCapacityKg = match.Trip.CapacityKg,
                    Status = match.Trip.Status,
                    CreatedAt = match.Trip.CreatedAt,
                    OfferCount = offerCount,
                    MatchCount = 1 // This match
                };
            }
            else
            {
                throw new InvalidOperationException("Match has neither Request nor Trip");
            }

            return new MatchDetailsModel
            {
                Id = match.Id.ToString(),
                RequestId = match.RequestId?.ToString(),
                TravelerTripId = match.TravelerTripId?.ToString(),
                MatchType = matchType,
                Title = title,
                TravelerId = match.TravelerId,
                TravelerName = $"{match.Traveler.FirstName} {match.Traveler.LastName}",
                BuyerId = match.BuyerId,
                BuyerName = $"{match.Buyer.FirstName} {match.Buyer.LastName}",
                OfferId = match.OfferId.ToString(),
                AgreedPrice = match.Offer.Price,
                Status = match.Status,
                CreatedAt = match.CreatedAt,
                UpdatedAt = match.UpdatedAt,
                ReceiveOtpCode = match.ReceiveOtpCode,
                ReceiveOtpGeneratedAtUtc = match.ReceiveOtpGeneratedAtUtc,
                ReceiveOtpVerifiedAtUtc = match.ReceiveOtpVerifiedAtUtc,
                FromCountry = fromCountry,
                ToCountry = toCountry,
                ExpectedDeliveryDate = expectedDeliveryDate,
                Request = requestSummary,
                Trip = tripSummary,
                Offer = new OfferSummaryModel
                {
                    Id = match.Offer.Id.ToString(),
                    TravelerId = match.Offer.TravelerId,
                    TravelerName = $"{match.Traveler.FirstName} {match.Traveler.LastName}",
                    Price = match.Offer.Price,
                    Message = match.Offer.Message,
                    Status = match.Offer.Status,
                    CreatedAt = match.Offer.CreatedAt,
                    CounterOfferCount = counterOfferCount
                },
                Disputes = disputes,
                EscrowTransaction = escrowTransaction
            };
        }

        public async Task<string?> GetMatchByOfferIdAsync(string offerId, string userId)
        {
            // First, get the offer to validate user access
            var offer = await _context.Offers
                .Include(o => o.Request)
                    .ThenInclude(r => r.Buyer)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Traveler)
                .Include(o => o.Traveler)
                .Include(o => o.Buyer)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return null;

            // Validate user is related to this offer (buyer or traveler)
            bool isOfferParticipant = false;
            
            if (offer.Type == OfferType.TravelerOffer)
            {
                // For traveler offers: user must be the traveler who made the offer OR the buyer who owns the request
                isOfferParticipant = (offer.TravelerId == userId) || 
                                    (offer.Request != null && offer.Request.BuyerId == userId);
            }
            else if (offer.Type == OfferType.BuyerOffer)
            {
                // For buyer offers: user must be the buyer who made the offer OR the traveler who owns the trip
                isOfferParticipant = (offer.BuyerId == userId) || 
                                    (offer.Trip != null && offer.Trip.TravelerId == userId);
            }

            if (!isOfferParticipant)
                throw new UnauthorizedAccessException("Access denied. You must be the buyer or traveler associated with this offer.");

            // Now get the match - simplified query, only need the match ID
            var match = await _context.Matches
                .FirstOrDefaultAsync(m => m.OfferId.ToString() == offerId);

            if (match == null)
                return null;

            // Additional validation: ensure user is also related to the match
            bool hasMatchAccess = match.TravelerId == userId || match.BuyerId == userId;
            if (!hasMatchAccess)
                throw new UnauthorizedAccessException("Access denied. You are not authorized to view this match.");

            // Return only the match ID
            return match.Id.ToString();
        }

        public async Task<IEnumerable<MatchSummaryModel>> GetUserMatchesAsync(string userId, string? status = null)
        {
            var query = _context.Matches
                .Include(m => m.Request)
                    .ThenInclude(r => r.Buyer)
                .Include(m => m.Trip)
                .Include(m => m.Buyer)
                .Include(m => m.Traveler)
                .Include(m => m.Offer)
                .Where(m => m.TravelerId == userId || m.BuyerId == userId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(m => m.Status == status);

            var matches = await query
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            return matches.Select(m =>
            {
                string matchType;
                string title;
                string fromCountry, toCountry;
                DateTime? expectedDeliveryDate;

                if (m.RequestId.HasValue && m.Request != null)
                {
                    // TRAVELER OFFER MATCH
                    matchType = "TravelerOffer";
                    title = m.Request.Title;
                    fromCountry = m.Request.FromCountry;
                    toCountry = m.Request.ToCountry;
                    expectedDeliveryDate = m.Request.TargetArrivalDate;
                }
                else if (m.TravelerTripId.HasValue && m.Trip != null)
                {
                    // BUYER OFFER MATCH
                    matchType = "BuyerOffer";
                    
                    // Build title with proper null checks
                    var fromCity = !string.IsNullOrEmpty(m.Trip.FromCity) ? m.Trip.FromCity : "Unknown";
                    var toCity = !string.IsNullOrEmpty(m.Trip.ToCity) ? m.Trip.ToCity : "Unknown";
                    title = $"Trip from {fromCity} to {toCity}";
                    
                    fromCountry = m.Trip.FromCountry;
                    toCountry = m.Trip.ToCountry;
                    expectedDeliveryDate = m.Trip.DepartureDate;
                }
                else
                {
                    // Fallback
                    matchType = "Unknown";
                    title = "Unknown Match";
                    fromCountry = "Unknown";
                    toCountry = "Unknown";
                    expectedDeliveryDate = null;
                }

                return new MatchSummaryModel
                {
                    Id = m.Id.ToString(),
                    RequestId = m.RequestId?.ToString(),
                    TravelerTripId = m.TravelerTripId?.ToString(),
                    MatchType = matchType,
                    Title = title,
                    TravelerName = $"{m.Traveler.FirstName} {m.Traveler.LastName}",
                    BuyerName = $"{m.Buyer.FirstName} {m.Buyer.LastName}",
                    AgreedPrice = m.Offer.Price,
                    Status = m.Status,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt,
                    FromCountry = fromCountry,
                    ToCountry = toCountry,
                    ExpectedDeliveryDate = expectedDeliveryDate
                };
            }).ToList();
        }



        public async Task<string> GenerateReceiveOtpAsync(string matchId, string userId)
        {
            // Check if user is a buyer
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsBuyerEnabled)
                return "You must be a buyer to generate OTP. Please enable buyer mode in your profile.";

            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Trip)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Match not found";

            // Only the buyer can generate the OTP (works for both match types)
            if (match.BuyerId != userId)
                return "Only the buyer can generate the OTP";

            // Check if match is in the correct status (should be PlaneArrived)
            if (match.Status != "PlaneArrived")
                return "Plane must have arrived before generating delivery OTP";

            // Generate new OTP (6-digit code)
            var otp = GenerateOtp();
            match.ReceiveOtpCode = otp;
            match.ReceiveOtpGeneratedAtUtc = DateTime.UtcNow; // Store generation time
            match.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            
            // Return the OTP so buyer can share it with the traveler
            return otp;
        }

        public async Task<string> VerifyReceiveOtpAsync(string matchId, string userId, string otp)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to verify OTP. Please enable traveler mode in your profile.";

            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Trip)
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Match not found";

            // Only the traveler can verify the OTP
            if (match.TravelerId != userId)
                return "Only the traveler can verify the OTP";

            // Check if match is in the correct status (should be PlaneArrived)
            if (match.Status != "PlaneArrived")
                return "Plane must have arrived before delivering the item";

            // Check if OTP has been generated
            if (string.IsNullOrEmpty(match.ReceiveOtpCode))
                return "No OTP has been generated yet. Please ask the buyer to generate an OTP.";

            // Check if OTP has expired (15 minutes validity)
            if (match.ReceiveOtpGeneratedAtUtc == null)
                return "OTP generation time not found";

            var otpAge = DateTime.UtcNow - match.ReceiveOtpGeneratedAtUtc.Value;
            if (otpAge.TotalMinutes > 15)
                return "OTP has expired. Please ask the buyer to generate a new OTP.";

            // Verify the OTP code
            if (match.ReceiveOtpCode != otp)
                return "Invalid OTP. Please check the code and try again.";

            // OTP is valid! Update match status to Delivered
            match.ReceiveOtpVerifiedAtUtc = DateTime.UtcNow;
            match.Status = "Delivered";
            match.DeliveredAt = DateTime.UtcNow;
            match.UpdatedAt = DateTime.UtcNow;

            // Update Request OR Trip status based on match type
            if (match.RequestId.HasValue && match.Request != null)
            {
                // Traveler offer match - update request
                match.Request.Status = RequestStatus.Completed;
                match.Request.UpdatedAt = DateTime.UtcNow;
            }
            else if (match.TravelerTripId.HasValue && match.Trip != null)
            {
                // Buyer offer match - update trip
                match.Trip.Status = "Completed";
                match.Trip.UpdatedAt = DateTime.UtcNow;
            }

            // AUTOMATICALLY RELEASE PAYMENT TO TRAVELER
            // Get the paid escrow transaction
            var transaction = await _context.EscrowTransactions
                .FirstOrDefaultAsync(t => t.MatchId == match.Id && t.Status == "Paid");

            if (transaction != null)
            {
                // Check if payout already exists
                var existingPayout = await _context.Payouts
                    .FirstOrDefaultAsync(p => p.EscrowTransactionId == transaction.Id);

                if (existingPayout == null)
                {
                    // Create payout for the traveler
                    var travelerAmount = transaction.AgreedPrice - transaction.PlatformFee;
                    var payout = new Payout
                    {
                        EscrowTransactionId = transaction.Id,
                        TravelerId = match.TravelerId,
                        Amount = travelerAmount,
                        Status = "Completed", // Simulated - marked as completed immediately
                        TransferId = $"tr_{Guid.NewGuid().ToString("N")[..24]}",
                        ProcessedAt = DateTime.UtcNow,
                        CompletedAt = DateTime.UtcNow
                    };

                    _context.Payouts.Add(payout);

                    // Update transaction status to Released
                    transaction.Status = "Released";
                    transaction.ReleasedAt = DateTime.UtcNow;

                    // Update match to final COMPLETED status
                    match.Status = "Completed";
                    match.CompletedAt = DateTime.UtcNow;

                    try
                    {
            await _context.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        var innerMessage = ex.InnerException?.Message ?? "No inner exception";
                        return $"Error processing payout: {ex.Message} - Inner: {innerMessage}";
                    }

                    // Send email notification to traveler
                    try
                    {
                        var emailSubject = "Payment Received - Global Link";
                        var emailBody = $@"
                            <html>
                            <body style='font-family: Arial, sans-serif;'>
                                <h2 style='color: #27ae60;'>Money Received!</h2>
                                <p>Dear {match.Traveler.FirstName},</p>
                                <p>You have received <strong>${travelerAmount:F2}</strong> in your account from Global Link.</p>
                                <p>Transaction ID: {payout.Id}</p>
                                <p>Transfer ID: {payout.TransferId}</p>
                                <p>The order has been completed successfully!</p>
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
                }
                else
                {
                    // Payout already processed, just update match status
                    match.Status = "Completed";
                    match.CompletedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            else
            {
                // No transaction found, just save the delivered status
                await _context.SaveChangesAsync();
            }

            return "";
        }

        public async Task<MatchAnalyticsModel> GetMatchAnalyticsAsync(string matchId, string userId)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Trip)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                throw new ArgumentException("Match not found");

            // Check if user has access to this match (works for both match types)
            bool hasAccess = match.TravelerId == userId || match.BuyerId == userId;
            if (!hasAccess)
                throw new UnauthorizedAccessException("Access denied");

            var userMatches = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Trip)
                .Include(m => m.Offer)
                .Include(m => m.Disputes)
                .Where(m => m.TravelerId == userId || m.BuyerId == userId)
                .ToListAsync();

            var analytics = new MatchAnalyticsModel
            {
                TotalMatches = userMatches.Count,
                ActiveMatches = userMatches.Count(m => m.Status == "InTransit" || m.Status == "Paid"),
                CompletedMatches = userMatches.Count(m => m.Status == "Completed"),
                CancelledMatches = userMatches.Count(m => m.Status == "Cancelled"),
                DisputedMatches = userMatches.Count(m => m.Status == "Disputed"),
                TotalValue = userMatches.Sum(m => m.Offer.Price),
                AverageDeliveryTime = 0, // This would need to be calculated
                SuccessRate = userMatches.Count > 0 ? (decimal)userMatches.Count(m => m.Status == "Completed") / userMatches.Count * 100 : 0,
                TotalDisputes = userMatches.Count(m => m.Disputes.Any()),
                ResolvedDisputes = userMatches.Count(m => m.Disputes.Any(d => d.Status == "Resolved"))
            };

            return analytics;
        }

        public async Task<IEnumerable<MatchSummaryModel>> GetActiveMatchesAsync(string userId)
        {
            var matches = await _context.Matches
                .Include(m => m.Request)
                    .ThenInclude(r => r.Buyer)
                .Include(m => m.Trip)
                .Include(m => m.Buyer)
                .Include(m => m.Traveler)
                .Include(m => m.Offer)
                .Where(m => (m.TravelerId == userId || m.BuyerId == userId) && 
                           (m.Status == "Paid" || m.Status == "ProductReceived" || m.Status == "OnWayToAirport" || 
                            m.Status == "BoardedPlane" || m.Status == "LandedAtDestination" || 
                            m.Status == "AtDeliveryLocation" || m.Status == "Delivered"))
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            return matches.Select(m =>
            {
                string matchType;
                string title;
                string fromCountry, toCountry;
                DateTime? expectedDeliveryDate;

                if (m.RequestId.HasValue && m.Request != null)
                {
                    // TRAVELER OFFER MATCH
                    matchType = "TravelerOffer";
                    title = m.Request.Title;
                    fromCountry = m.Request.FromCountry;
                    toCountry = m.Request.ToCountry;
                    expectedDeliveryDate = m.Request.TargetArrivalDate;
                }
                else if (m.TravelerTripId.HasValue && m.Trip != null)
                {
                    // BUYER OFFER MATCH
                    matchType = "BuyerOffer";
                    
                    // Build title with proper null checks
                    var fromCity = !string.IsNullOrEmpty(m.Trip.FromCity) ? m.Trip.FromCity : "Unknown";
                    var toCity = !string.IsNullOrEmpty(m.Trip.ToCity) ? m.Trip.ToCity : "Unknown";
                    title = $"Trip from {fromCity} to {toCity}";
                    
                    fromCountry = m.Trip.FromCountry;
                    toCountry = m.Trip.ToCountry;
                    expectedDeliveryDate = m.Trip.DepartureDate;
                }
                else
                {
                    // Fallback
                    matchType = "Unknown";
                    title = "Unknown Match";
                    fromCountry = "Unknown";
                    toCountry = "Unknown";
                    expectedDeliveryDate = null;
                }

                return new MatchSummaryModel
                {
                    Id = m.Id.ToString(),
                    RequestId = m.RequestId?.ToString(),
                    TravelerTripId = m.TravelerTripId?.ToString(),
                    MatchType = matchType,
                    Title = title,
                    TravelerName = $"{m.Traveler.FirstName} {m.Traveler.LastName}",
                    BuyerName = $"{m.Buyer.FirstName} {m.Buyer.LastName}",
                    AgreedPrice = m.Offer.Price,
                    Status = m.Status,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt,
                    FromCountry = fromCountry,
                    ToCountry = toCountry,
                    ExpectedDeliveryDate = expectedDeliveryDate
                };
            }).ToList();
        }

        public async Task<string> CreateDisputeAsync(string matchId, string userId, CreateDisputeModel model)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Trip)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Match not found";

            // Check if user has permission to create dispute (works for both match types)
            bool hasAccess = match.TravelerId == userId || match.BuyerId == userId;
            if (!hasAccess)
                return "Access denied";

            var dispute = new Dispute
            {
                MatchId = Guid.Parse(matchId),
                RaisedByUserId = userId,
                Reason = model.Reason,
                Description = model.Description,
                EvidenceUrl = model.EvidenceUrl,
                Status = "Open"
            };

            _context.Disputes.Add(dispute);

            // Update match status
            match.Status = "Disputed";
            match.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<DisputeModel>> GetMatchDisputesAsync(string matchId, string userId)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Trip)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                throw new ArgumentException("Match not found");

            // Check if user has access to this match (works for both match types)
            bool hasAccess = match.TravelerId == userId || match.BuyerId == userId;
            if (!hasAccess)
                throw new UnauthorizedAccessException("Access denied");

            return await _context.Disputes
                .Where(d => d.MatchId.ToString() == matchId)
                .Include(d => d.RaisedByUser)
                .Select(d => new DisputeModel
                {
                    Id = d.Id.ToString(),
                    MatchId = d.MatchId.ToString(),
                    RaisedByUserId = d.RaisedByUserId,
                    RaisedByName = $"{d.RaisedByUser.FirstName} {d.RaisedByUser.LastName}",
                    Reason = d.Reason,
                    Description = d.Description,
                    EvidenceUrl = d.EvidenceUrl,
                    Status = d.Status,
                    CreatedAt = d.CreatedAt,
                    ResolvedAt = d.ResolvedAt,
                    Resolution = d.Resolution
                })
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<string> ResolveDisputeAsync(string disputeId, string userId, ResolveDisputeModel model)
        {
            var dispute = await _context.Disputes
                .Include(d => d.Match)
                    .ThenInclude(m => m.Request)
                .Include(d => d.Match)
                    .ThenInclude(m => m.Trip)
                .FirstOrDefaultAsync(d => d.Id.ToString() == disputeId);

            if (dispute == null)
                return "Dispute not found";

            // Check if user has permission to resolve dispute (works for both match types)
            bool hasAccess = dispute.Match.TravelerId == userId || dispute.Match.BuyerId == userId;
            if (!hasAccess)
                return "Access denied";

            dispute.Status = "Resolved";
            dispute.Resolution = model.Resolution;
            dispute.ResolvedAt = DateTime.UtcNow;

            // Update match status
            dispute.Match.Status = "Completed";
            dispute.Match.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<OrderTrackingModel> GetOrderTrackingAsync(string matchId, string userId)
        {
            var match = await _context.Matches
                .Include(m => m.Request)
                .Include(m => m.Trip)
                .Include(m => m.Buyer)
                .Include(m => m.Traveler)
                .Include(m => m.Offer)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                throw new ArgumentException("Order not found");

            // Check if user has access
            if (match.BuyerId != userId && match.TravelerId != userId)
                throw new UnauthorizedAccessException("Access denied");

            // Determine title
            string title;
            if (match.RequestId.HasValue && match.Request != null)
            {
                title = match.Request.Title;
            }
            else if (match.TravelerTripId.HasValue && match.Trip != null)
            {
                var fromCity = !string.IsNullOrEmpty(match.Trip.FromCity) ? match.Trip.FromCity : "Unknown";
                var toCity = !string.IsNullOrEmpty(match.Trip.ToCity) ? match.Trip.ToCity : "Unknown";
                title = $"Trip from {fromCity} to {toCity}";
            }
            else
            {
                title = "Order";
            }

            // Build timeline
            var timeline = new List<OrderTimelineStep>();
            var orderedStatuses = MatchStatusHelper.GetOrderedStatuses();
            var currentStatusIndex = orderedStatuses.IndexOf(match.Status);
            
            // Calculate next step index (current + 1)
            // If at last step, nextStepIndex will be -1 (no next step)
            var nextStepIndex = currentStatusIndex >= 0 && currentStatusIndex < orderedStatuses.Count - 1 
                ? currentStatusIndex + 1 
                : -1;

            // 1. Offer Accepted (Created)
            timeline.Add(new OrderTimelineStep
            {
                Status = "Created",
                Title = "Offer Accepted",
                Description = "The offer has been accepted and match created",
                IsCompleted = true,
                IsCurrent = nextStepIndex == 0,  // True if this is the next step
                CompletedAt = match.CreatedAt
            });

            // 2. Buyer Paid
            timeline.Add(new OrderTimelineStep
            {
                Status = "Paid",
                Title = "Buyer Paid",
                Description = "Payment has been processed and secured in escrow",
                IsCompleted = match.PaidAt.HasValue,
                IsCurrent = nextStepIndex == 1,  // True if this is the next step
                CompletedAt = match.PaidAt
            });

            // 3. Traveler Received Item
            timeline.Add(new OrderTimelineStep
            {
                Status = "ItemReceived",
                Title = "Traveler Received Item",
                Description = "Traveler confirmed they received the item from buyer",
                IsCompleted = match.ItemReceivedAt.HasValue,
                IsCurrent = nextStepIndex == 2,  // True if this is the next step
                CompletedAt = match.ItemReceivedAt
            });

            // 4. Plane Arrived
            timeline.Add(new OrderTimelineStep
            {
                Status = "PlaneArrived",
                Title = "Plane Arrived",
                Description = "Traveler's plane has arrived at destination",
                IsCompleted = match.PlaneArrivedAt.HasValue,
                IsCurrent = nextStepIndex == 3,  // True if this is the next step
                CompletedAt = match.PlaneArrivedAt
            });

            // 5. Item Delivered
            timeline.Add(new OrderTimelineStep
            {
                Status = "Delivered",
                Title = "Item Delivered",
                Description = "Item has been delivered to buyer (OTP verified)",
                IsCompleted = match.DeliveredAt.HasValue,
                IsCurrent = nextStepIndex == 4,  // True if this is the next step
                CompletedAt = match.DeliveredAt
            });

            // 6. Money Sent to Traveler (Completed)
            timeline.Add(new OrderTimelineStep
            {
                Status = "Completed",
                Title = "Money Sent to Traveler",
                Description = "Payment has been transferred to traveler",
                IsCompleted = match.CompletedAt.HasValue,
                IsCurrent = nextStepIndex == 5,  // True if this is the next step (but will be false if already at last step)
                CompletedAt = match.CompletedAt
            });

            return new OrderTrackingModel
            {
                MatchId = match.Id.ToString(),
                Title = title,
                CurrentStatus = match.Status,
                AgreedPrice = match.Offer.Price,
                BuyerName = $"{match.Buyer.FirstName} {match.Buyer.LastName}",
                TravelerName = $"{match.Traveler.FirstName} {match.Traveler.LastName}",
                FromCountry = match.Request?.FromCountry ?? match.Trip?.FromCountry ?? "",
                ToCountry = match.Request?.ToCountry ?? match.Trip?.ToCountry ?? "",
                Timeline = timeline
            };
        }

        public async Task<string> ConfirmItemReceivedAsync(string matchId, string userId)
        {
            var match = await _context.Matches
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Order not found";

            // Only traveler can confirm item received
            if (match.TravelerId != userId)
                return "Only the traveler can confirm item receipt";

            // Must be in Paid status
            if (match.Status != "Paid")
                return "Order must be in Paid status";

            match.Status = "ItemReceived";
            match.ItemReceivedAt = DateTime.UtcNow;
            match.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> ConfirmPlaneArrivedAsync(string matchId, string userId)
        {
            var match = await _context.Matches
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                return "Order not found";

            // Only traveler can confirm plane arrived
            if (match.TravelerId != userId)
                return "Only the traveler can confirm plane arrival";

            // Must be in ItemReceived status
            if (match.Status != "ItemReceived")
                return "Order must be in ItemReceived status";

            match.Status = "PlaneArrived";
            match.PlaneArrivedAt = DateTime.UtcNow;
            match.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        private string GenerateOtp()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<MatchItemDetailsModel> GetMatchItemDetailsAsync(string matchId, string userId)
        {
            // Get match with all related data
            // IMPORTANT: Load Request for BOTH TravelerOffer AND BuyerOffer matches
            // - TravelerOffer: Match.RequestId points to the buyer's request
            // - BuyerOffer: Match.RequestId ALSO points to the buyer's request
            var match = await _context.Matches
                .Include(m => m.Request)
                    .ThenInclude(r => r.Buyer)  // Include buyer for request owner info
                .Include(m => m.Request)
                    .ThenInclude(r => r.Attachments)
                .Include(m => m.Request)
                    .ThenInclude(r => r.Packages)
                .Include(m => m.Trip)
                    .ThenInclude(t => t.Traveler)
                .Include(m => m.Buyer)
                .Include(m => m.Traveler)
                .FirstOrDefaultAsync(m => m.Id.ToString() == matchId);

            if (match == null)
                throw new ArgumentException("Match not found");

            // Validate user is buyer or traveler for this match
            bool hasAccess = match.TravelerId == userId || match.BuyerId == userId;
            if (!hasAccess)
                throw new UnauthorizedAccessException("Access denied. You must be the buyer or traveler associated with this match.");

            // Get buyer and traveler names
            var buyerName = match.Buyer != null 
                ? $"{match.Buyer.FirstName} {match.Buyer.LastName}" 
                : "Unknown";
            
            var travelerName = match.Traveler != null 
                ? $"{match.Traveler.FirstName} {match.Traveler.LastName}" 
                : "Unknown";

            var result = new MatchItemDetailsModel
            {
                MatchId = match.Id.ToString(),
                BuyerId = match.BuyerId,
                TravelerId = match.TravelerId,
                BuyerName = buyerName,
                TravelerName = travelerName
            };


            // Get Request Item Details (if match has a request)
            // CRITICAL FIX: Explicitly load Request if navigation property is null
            // This handles cases where EF Core's Include doesn't properly load the Request
            if (match.RequestId.HasValue)
            {
                BuyerRequest? request = match.Request;
                
                // If Request navigation property is null, explicitly load it from database
                if (request == null)
                {
                    request = await _context.BuyerRequests
                        .Include(r => r.Buyer)
                        .Include(r => r.Attachments)
                        .Include(r => r.Packages)
                        .FirstOrDefaultAsync(r => r.Id == match.RequestId.Value);
                }
                
                // Only proceed if we successfully loaded the request
                if (request != null)
                {
                    // Calculate used capacity for trip if available
                    decimal usedCapacity = 0;
                    decimal availableCapacity = 0;
                    if (match.TravelerTripId.HasValue)
                    {
                        usedCapacity = await _context.Packages
                            .Where(p => p.Request.Matches.Any(m => m.TravelerTripId == match.TravelerTripId && m.Status != "Cancelled"))
                            .SumAsync(p => (p.WeightKg ?? 0) * p.Quantity);
                        
                        var trip = await _context.TravelerTrips
                            .FirstOrDefaultAsync(t => t.Id == match.TravelerTripId);
                        
                        if (trip != null)
                        {
                            availableCapacity = trip.CapacityKg - usedCapacity;
                        }
                    }

                    // Build photos list (main image + attachments)
                    var photos = new List<ItemPhotoModel>();
                    
                    if (!string.IsNullOrEmpty(request.ImageUrl))
                    {
                        photos.Add(new ItemPhotoModel
                        {
                            Id = "main",
                            FileName = "Main Image",
                            FileUrl = _urlHelper.GetFullUrl(request.ImageUrl),
                            FileType = "image"
                        });
                    }

                    foreach (var attachment in request.Attachments)
                    {
                        photos.Add(new ItemPhotoModel
                        {
                            Id = attachment.Id.ToString(),
                            FileName = attachment.FileName,
                            FileUrl = _urlHelper.GetFullUrl(attachment.Url),
                            FileType = attachment.FileType ?? "image"
                        });
                    }

                    // Build packages list
                    var packages = request.Packages.Select(p => new PackageItemModel
                    {
                        Id = p.Id.ToString(),
                        Title = p.Title,
                        Description = p.Description ?? "",
                        Quantity = p.Quantity,
                        DeclaredValue = p.DeclaredValue ?? 0,
                        Dimensions = $"{p.LengthCm ?? 0}cm x {p.WidthCm ?? 0}cm x {p.HeightCm ?? 0}cm",
                        WeightKg = p.WeightKg,
                        LengthCm = p.LengthCm,
                        WidthCm = p.WidthCm,
                        HeightCm = p.HeightCm,
                        Category = p.Category,
                        IsFragile = p.IsFragile,
                        BatteryType = p.BatteryType
                    }).ToList();

                    result.RequestItemDetails = new RequestItemDetailsModel
                    {
                        RequestId = request.Id.ToString(),
                        Title = request.Title,
                        Description = request.Description,
                        Category = request.Category,
                        ItemValue = request.ItemValue,
                        MainImageUrl = _urlHelper.GetFullUrl(request.ImageUrl),
                        Photos = photos,
                        Packages = packages,
                        TotalPackages = request.TotalPackages,
                        EstimatedTotalWeightKg = request.EstimatedTotalWeightKg,
                        IsFragile = request.IsFragile,
                        BatteryType = request.BatteryType
                    };
                }
            }

            // Get Trip Item Details (if match has a trip)
            if (match.TravelerTripId.HasValue && match.Trip != null)
            {
                var trip = match.Trip;
                
                // Calculate used capacity
                var usedCapacity = await _context.Packages
                    .Where(p => p.Request.Matches.Any(m => m.TravelerTripId == trip.Id && m.Status != "Cancelled"))
                    .SumAsync(p => (p.WeightKg ?? 0) * p.Quantity);
                
                var availableCapacity = trip.CapacityKg - usedCapacity;

                result.TripItemDetails = new TripItemDetailsModel
                {
                    TripId = trip.Id.ToString(),
                    Description = trip.Notes ?? "",
                    FromCountry = trip.FromCountry,
                    FromCity = trip.FromCity ?? "",
                    ToCountry = trip.ToCountry,
                    ToCity = trip.ToCity ?? "",
                    DepartureDate = trip.DepartureDate,
                    ReturnDate = trip.ReturnDate,
                    CapacityKg = trip.CapacityKg,
                    AvailableCapacityKg = availableCapacity
                };
            }

            return result;
        }
    }
}
