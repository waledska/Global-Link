using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.EntityFrameworkCore;

namespace globalLink.Services
{
    public class OfferService : IOfferService
    {
        private readonly ApplicationDbContext _context;
        private readonly IUrlHelperService _urlHelper;

        public OfferService(ApplicationDbContext context, IUrlHelperService urlHelper)
        {
            _context = context;
            _urlHelper = urlHelper;
        }

        public async Task<string> CreateOfferAsync(string travelerId, string requestId, CreateOfferModel model)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(travelerId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to create offers. Please enable traveler mode in your profile.";

            // Check if request exists and is open
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && !r.IsDeleted);

            if (request == null)
                return "Request not found";

            if (request.Status != RequestStatus.Open)
                return "Request is not open for offers";

            // Check if traveler is trying to offer on their own request
            if (request.BuyerId == travelerId)
                return "You cannot create an offer for your own buyer request";

            // Validate traveler trip exists and belongs to the traveler
            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == model.TravelerTripId && !t.IsDeleted);

            if (trip == null)
                return "Traveler trip not found";

            if (trip.TravelerId != travelerId)
                return "You can only use your own trips to make offers";

            if (trip.Status != "Open")
                return "Your trip must be open to make offers";

            // Check if traveler already has an offer for this request
            var existingOffer = await _context.Offers
                .FirstOrDefaultAsync(o => o.RequestId.ToString() == requestId && o.TravelerId == travelerId);

            if (existingOffer != null)
                return "You already have an offer for this request";

            var offer = new Offer
            {
                RequestId = Guid.Parse(requestId),
                TravelerId = travelerId,
                TravelerTripId = Guid.Parse(model.TravelerTripId),  // Link to traveler's trip
                Price = model.Price,
                Message = model.Message,
                Status = OfferStatus.Pending,
                Type = OfferType.TravelerOffer
            };

            _context.Offers.Add(offer);
            await _context.SaveChangesAsync();
            return "";
        }

        // NEW: For buyers to create offers on traveler trips
        public async Task<string> CreateBuyerOfferAsync(string buyerId, string travelerTripId, CreateBuyerOfferModel model)
        {
            // Validate buyer is enabled
            var buyer = await _context.Users.FindAsync(buyerId);
            if (buyer == null || !buyer.IsBuyerEnabled)
                return "Buyer account is not enabled";

            // Validate trip exists and is open
            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == travelerTripId && !t.IsDeleted);

            if (trip == null)
                return "Trip not found";

            if (trip.Status != "Open")
                return "Trip is not open for offers";

            // Prevent buyer from offering on their own trip (if they are also a traveler)
            if (trip.TravelerId == buyerId)
                return "You cannot make an offer on your own trip";

            // Validate buyer request exists and belongs to the buyer
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == model.RequestId && !r.IsDeleted);

            if (request == null)
                return "Buyer request not found";

            if (request.BuyerId != buyerId)
                return "You can only use your own requests to make offers";

            if (request.Status != RequestStatus.Open)
                return "Your request must be open to make offers";

            // Check for duplicate offer (same trip + same request)
            var existingOffer = await _context.Offers
                .FirstOrDefaultAsync(o => o.TravelerTripId.ToString() == travelerTripId 
                    && o.RequestId.ToString() == model.RequestId 
                    && o.BuyerId == buyerId 
                    && o.Status == OfferStatus.Pending);

            if (existingOffer != null)
                return "You already have a pending offer for this request on this trip";

            // Validate RequestId is provided and can be parsed
            if (string.IsNullOrWhiteSpace(model.RequestId))
                return "RequestId is required";

            if (!Guid.TryParse(model.RequestId, out Guid requestGuid))
                return "Invalid RequestId format";

            var offer = new Offer
            {
                TravelerTripId = Guid.Parse(travelerTripId),
                RequestId = requestGuid,  // Link to buyer's request - explicitly set
                BuyerId = buyerId,
                Price = model.Price,
                Message = model.Message,
                Status = OfferStatus.Pending,
                Type = OfferType.BuyerOffer
            };

            _context.Offers.Add(offer);
            await _context.SaveChangesAsync();
            
            // Verify the RequestId was saved correctly
            var savedOffer = await _context.Offers.FindAsync(offer.Id);
            if (savedOffer?.RequestId == null)
                return "Error: RequestId was not saved correctly. Please try again.";
            
            return "";
        }

        public async Task<OfferDetailsModel> GetOfferDetailsAsync(string offerId, string userId)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                    .ThenInclude(r => r.Buyer)  // Get buyer from request
                .Include(o => o.Request)
                    .ThenInclude(r => r.Offers)  // For offer count
                .Include(o => o.Request)
                    .ThenInclude(r => r.Matches)  // For HasMatch check
                .Include(o => o.Traveler)
                .Include(o => o.Buyer)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Traveler)  // Get traveler from trip
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Offers)  // For offer count
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Matches)  // For match count
                .Include(o => o.Counters)
                    .ThenInclude(c => c.ByUser)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                throw new ArgumentException("Offer not found");

            // Check if user has access to this offer (handles both types)
            bool hasAccess = false;
            if (offer.Type == OfferType.TravelerOffer)
            {
                // Traveler offer: accessible by traveler or request owner (buyer)
                hasAccess = offer.TravelerId == userId || offer.Request?.BuyerId == userId;
            }
            else // BuyerOffer
            {
                // Buyer offer: accessible by buyer or trip owner (traveler)
                hasAccess = offer.BuyerId == userId || offer.Trip?.TravelerId == userId;
            }
            
            if (!hasAccess)
                throw new UnauthorizedAccessException("Access denied");

            var counterOffers = offer.Counters.Select(c => new CounterOfferModel
            {
                Id = c.Id.ToString(),
                OfferId = c.OfferId.ToString(),
                ByUserId = c.ByUserId,
                ByUserName = $"{c.ByUser.FirstName} {c.ByUser.LastName}",
                Price = c.Price,
                Message = c.Message,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                Status = c.Status
            }).ToList();

            var messages = await _context.OfferMessages
                .Where(m => m.OfferId.ToString() == offerId)
                .Include(m => m.FromUser)
                .Select(m => new OfferMessageModel
                {
                    Id = m.Id.ToString(),
                    OfferId = m.OfferId.ToString(),
                    FromUserId = m.FromUserId,
                    FromUserName = $"{m.FromUser.FirstName} {m.FromUser.LastName}",
                    Message = m.Message,
                    CreatedAt = m.CreatedAt,
                    IsRead = m.IsRead
                })
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();

            RequestSummaryModel? requestModel = null;
            if (offer.Request != null)
            {
                // Calculate buyer rating
                var buyerRating = await _context.Ratings
                    .Where(r => r.ToUserId == offer.Request.BuyerId && r.RoleContext == "TravelerRatesBuyer")
                    .AverageAsync(r => (decimal?)r.Score) ?? 0;

                requestModel = new RequestSummaryModel
                {
                    Id = offer.Request.Id.ToString(),
                    BuyerId = offer.Request.BuyerId,
                    BuyerName = $"{offer.Request.Buyer.FirstName} {offer.Request.Buyer.LastName}",
                    BuyerAvatarUrl = _urlHelper.GetFullUrl(offer.Request.Buyer.AvatarUrl),
                    BuyerRating = buyerRating,
                    Title = offer.Request.Title,
                    Category = offer.Request.Category,
                    ItemValue = offer.Request.ItemValue,
                    ImageUrl = _urlHelper.GetFullUrl(offer.Request.ImageUrl),
                    FromCountry = offer.Request.FromCountry,
                    FromCity = offer.Request.FromCity,
                    ToCountry = offer.Request.ToCountry,
                    ToCity = offer.Request.ToCity,
                    Description = offer.Request.Description,
                    TargetArrivalDate = offer.Request.TargetArrivalDate,
                    BudgetMax = offer.Request.BudgetMax,
                    Urgency = offer.Request.Urgency,
                    TotalPackages = offer.Request.TotalPackages,
                    EstimatedTotalWeightKg = offer.Request.EstimatedTotalWeightKg,
                    IsFragile = offer.Request.IsFragile,
                    BatteryType = offer.Request.BatteryType,
                    Status = offer.Request.Status,
                    CreatedAt = offer.Request.CreatedAt,
                    OfferCount = offer.Request.Offers.Count,
                    HasMatch = offer.Request.Matches.Any()
                };
            }

            TripSummaryModel? tripModel = null;
            if (offer.Trip != null)
            {
                // Calculate traveler rating
                var travelerRating = await _context.Ratings
                    .Where(r => r.ToUserId == offer.Trip.TravelerId && r.RoleContext == "BuyerRatesTraveler")
                    .AverageAsync(r => (decimal?)r.Score) ?? 0;

                // Calculate used capacity from matches on this trip
                var usedCapacity = await _context.Packages
                    .Where(p => p.Request.Matches.Any(m => m.TravelerTripId == offer.Trip.Id && m.Status != "Cancelled"))
                    .SumAsync(p => (p.WeightKg ?? 0) * p.Quantity);

                tripModel = new TripSummaryModel
                {
                    Id = offer.Trip.Id.ToString(),
                    TravelerId = offer.Trip.TravelerId,
                    TravelerName = $"{offer.Trip.Traveler.FirstName} {offer.Trip.Traveler.LastName}",
                    TravelerAvatarUrl = _urlHelper.GetFullUrl(offer.Trip.Traveler.AvatarUrl),
                    TravelerRating = travelerRating,
                    FromCountry = offer.Trip.FromCountry,
                    FromCity = offer.Trip.FromCity ?? "",
                    ToCountry = offer.Trip.ToCountry,
                    ToCity = offer.Trip.ToCity ?? "",
                    DepartureDate = offer.Trip.DepartureDate,
                    ReturnDate = offer.Trip.ReturnDate,
                    CapacityKg = offer.Trip.CapacityKg,
                    UsedCapacityKg = usedCapacity,
                    AvailableCapacityKg = offer.Trip.CapacityKg - usedCapacity,
                    Status = offer.Trip.Status,
                    CreatedAt = offer.Trip.CreatedAt,
                    OfferCount = offer.Trip.Offers.Count,
                    MatchCount = offer.Trip.Matches.Count
                };
            }

            // Populate both sides based on offer type
            string? travelerId = null;
            string? travelerName = null;
            string? buyerId = null;
            string? buyerName = null;

            if (offer.Type == OfferType.TravelerOffer)
            {
                // Traveler made the offer
                travelerId = offer.TravelerId;
                travelerName = offer.Traveler != null ? $"{offer.Traveler.FirstName} {offer.Traveler.LastName}" : null;
                
                // Buyer is the request owner (who the offer is for)
                buyerId = offer.Request?.BuyerId;
                buyerName = offer.Request?.Buyer != null ? $"{offer.Request.Buyer.FirstName} {offer.Request.Buyer.LastName}" : null;
            }
            else // BuyerOffer
            {
                // Buyer made the offer
                buyerId = offer.BuyerId;
                buyerName = offer.Buyer != null ? $"{offer.Buyer.FirstName} {offer.Buyer.LastName}" : null;
                
                // Traveler is the trip owner (who the offer is for)
                travelerId = offer.Trip?.TravelerId;
                travelerName = offer.Trip?.Traveler != null ? $"{offer.Trip.Traveler.FirstName} {offer.Trip.Traveler.LastName}" : null;
            }

            return new OfferDetailsModel
            {
                Id = offer.Id.ToString(),
                Type = offer.Type,
                
                // Both sides populated for both offer types
                RequestId = offer.RequestId?.ToString(),
                RequestTitle = offer.Request?.Title,
                TravelerId = travelerId,
                TravelerName = travelerName,
                
                TravelerTripId = offer.TravelerTripId?.ToString(),
                BuyerId = buyerId,
                BuyerName = buyerName,
                
                // Common
                TripId = offer.TravelerTripId?.ToString(),
                Price = offer.Price,
                Message = offer.Message,
                Status = offer.Status,
                CreatedAt = offer.CreatedAt,
                UpdatedAt = offer.UpdatedAt,
                CounterOffers = counterOffers,
                Messages = messages,
                Request = requestModel,
                Trip = tripModel
            };
        }

        public async Task<IEnumerable<OfferSummaryModel>> GetUserOffersAsync(string userId, OfferStatus? status = null)
        {
            // Get offers where user is EITHER traveler OR buyer
            var query = _context.Offers
                .Where(o => o.TravelerId == userId || o.BuyerId == userId);

            if (status.HasValue)
                query = query.Where(o => o.Status == status.Value);

            var offers = await query
                .Include(o => o.Request)
                    .ThenInclude(r => r.Buyer)  // Get buyer from request
                .Include(o => o.Request)
                    .ThenInclude(r => r.Offers)  // For offer count
                .Include(o => o.Request)
                    .ThenInclude(r => r.Matches)  // For HasMatch check
                .Include(o => o.Traveler)
                .Include(o => o.Buyer)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Traveler)  // Get traveler from trip
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Offers)  // For offer count
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Matches)  // For match count
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var result = new List<OfferSummaryModel>();

            foreach (var o in offers)
            {
                // Build Request Summary Model
                RequestSummaryModel? requestModel = null;
                if (o.Request != null)
                {
                    // Calculate buyer rating
                    var buyerRating = await _context.Ratings
                        .Where(r => r.ToUserId == o.Request.BuyerId && r.RoleContext == "TravelerRatesBuyer")
                        .AverageAsync(r => (decimal?)r.Score) ?? 0;

                    requestModel = new RequestSummaryModel
                    {
                        Id = o.Request.Id.ToString(),
                        BuyerId = o.Request.BuyerId,
                        BuyerName = o.Request.Buyer != null ? $"{o.Request.Buyer.FirstName} {o.Request.Buyer.LastName}" : "Unknown",
                        BuyerAvatarUrl = _urlHelper.GetFullUrl(o.Request.Buyer?.AvatarUrl),
                        BuyerRating = buyerRating,
                        Title = o.Request.Title,
                        Category = o.Request.Category,
                        ItemValue = o.Request.ItemValue,
                        ImageUrl = _urlHelper.GetFullUrl(o.Request.ImageUrl),
                        FromCountry = o.Request.FromCountry,
                        FromCity = o.Request.FromCity,
                        ToCountry = o.Request.ToCountry,
                        ToCity = o.Request.ToCity,
                        Description = o.Request.Description,
                        TargetArrivalDate = o.Request.TargetArrivalDate,
                        BudgetMax = o.Request.BudgetMax,
                        Urgency = o.Request.Urgency,
                        TotalPackages = o.Request.TotalPackages,
                        EstimatedTotalWeightKg = o.Request.EstimatedTotalWeightKg,
                        IsFragile = o.Request.IsFragile,
                        BatteryType = o.Request.BatteryType,
                        Status = o.Request.Status,
                        CreatedAt = o.Request.CreatedAt,
                        OfferCount = o.Request.Offers.Count,
                        HasMatch = o.Request.Matches.Any()
                    };
                }

                // Build Trip Summary Model
                TripSummaryModel? tripModel = null;
                if (o.Trip != null)
                {
                    // Calculate traveler rating
                    var travelerRating = await _context.Ratings
                        .Where(r => r.ToUserId == o.Trip.TravelerId && r.RoleContext == "BuyerRatesTraveler")
                        .AverageAsync(r => (decimal?)r.Score) ?? 0;

                    // Calculate used capacity from matches on this trip
                    var usedCapacity = await _context.Packages
                        .Where(p => p.Request.Matches.Any(m => m.TravelerTripId == o.Trip.Id && m.Status != "Cancelled"))
                        .SumAsync(p => (p.WeightKg ?? 0) * p.Quantity);

                    tripModel = new TripSummaryModel
                    {
                        Id = o.Trip.Id.ToString(),
                        TravelerId = o.Trip.TravelerId,
                        TravelerName = o.Trip.Traveler != null ? $"{o.Trip.Traveler.FirstName} {o.Trip.Traveler.LastName}" : "Unknown",
                        TravelerAvatarUrl = _urlHelper.GetFullUrl(o.Trip.Traveler?.AvatarUrl),
                        TravelerRating = travelerRating,
                        FromCountry = o.Trip.FromCountry,
                        FromCity = o.Trip.FromCity ?? "",
                        ToCountry = o.Trip.ToCountry,
                        ToCity = o.Trip.ToCity ?? "",
                        DepartureDate = o.Trip.DepartureDate,
                        ReturnDate = o.Trip.ReturnDate,
                        CapacityKg = o.Trip.CapacityKg,
                        UsedCapacityKg = usedCapacity,
                        AvailableCapacityKg = o.Trip.CapacityKg - usedCapacity,
                        Status = o.Trip.Status,
                        CreatedAt = o.Trip.CreatedAt,
                        OfferCount = o.Trip.Offers.Count,
                        MatchCount = o.Trip.Matches.Count
                    };
                }
                    
                    // Populate both sides based on offer type
                string? travelerId = null;
                string? travelerName = null;
                string? buyerId = null;
                string? buyerName = null;

                if (o.Type == OfferType.TravelerOffer)
                {
                    // Traveler made the offer
                    travelerId = o.TravelerId;
                    travelerName = o.Traveler != null ? $"{o.Traveler.FirstName} {o.Traveler.LastName}" : null;
                    
                    // Buyer is the request owner (who the offer is for)
                    buyerId = o.Request?.BuyerId;
                    buyerName = o.Request?.Buyer != null ? $"{o.Request.Buyer.FirstName} {o.Request.Buyer.LastName}" : null;
                }
                else // BuyerOffer
                {
                    // Buyer made the offer
                    buyerId = o.BuyerId;
                    buyerName = o.Buyer != null ? $"{o.Buyer.FirstName} {o.Buyer.LastName}" : null;
                    
                    // Traveler is the trip owner (who the offer is for)
                    travelerId = o.Trip?.TravelerId;
                    travelerName = o.Trip?.Traveler != null ? $"{o.Trip.Traveler.FirstName} {o.Trip.Traveler.LastName}" : null;
                }

                result.Add(new OfferSummaryModel
                {
                    Id = o.Id.ToString(),
                    Type = o.Type,
                    
                    // Populate both sides
                    TravelerId = travelerId,
                    TravelerName = travelerName,
                    BuyerId = buyerId,
                    BuyerName = buyerName,
                    
                    RequestId = o.RequestId.HasValue ? o.RequestId.Value.ToString() : null,
                    RequestTitle = o.Request != null ? o.Request.Title : null,
                    TravelerTripId = o.TravelerTripId.HasValue ? o.TravelerTripId.Value.ToString() : null,
                    
                    // Full request and trip details
                    Request = requestModel,
                    Trip = tripModel,
                    
                    Price = o.Price,
                    Message = o.Message,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    CounterOfferCount = o.Counters.Count
                });
            }

            return result;
        }

        public async Task<IEnumerable<OfferSummaryModel>> GetRequestOffersAsync(string requestId, string userId)
        {
            // Check if user has access to this request
            var request = await _context.BuyerRequests
                .Include(r => r.Buyer)  // Get buyer info
                .Include(r => r.Offers)  // Include offers for count
                .Include(r => r.Matches)  // Include matches for HasMatch check
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId);

            if (request == null)
                throw new ArgumentException("Request not found");

            // Allow access if:
            // 1. User is the buyer who owns the request, OR
            // 2. User is a traveler who has made an offer on this request
            var isBuyer = request.BuyerId == userId;
            var hasOffered = await _context.Offers
                .AnyAsync(o => o.RequestId.ToString() == requestId && o.TravelerId == userId);

            if (!isBuyer && !hasOffered)
                throw new UnauthorizedAccessException("Access denied. You must be the request owner or have an offer on this request.");

            var offers = await _context.Offers
                .Where(o => o.RequestId.ToString() == requestId)
                .Include(o => o.Traveler)
                .Include(o => o.Request)
                    .ThenInclude(r => r.Buyer)
                .Include(o => o.Request)
                    .ThenInclude(r => r.Offers)
                .Include(o => o.Request)
                    .ThenInclude(r => r.Matches)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Traveler)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Offers)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Matches)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var result = new List<OfferSummaryModel>();

            foreach (var o in offers)
            {
                // Build Request Summary Model (the request this offer is on)
                RequestSummaryModel? requestModel = null;
                if (request != null)
                {
                    // Calculate buyer rating
                    var buyerRating = await _context.Ratings
                        .Where(r => r.ToUserId == request.BuyerId && r.RoleContext == "TravelerRatesBuyer")
                        .AverageAsync(r => (decimal?)r.Score) ?? 0;

                    requestModel = new RequestSummaryModel
                    {
                        Id = request.Id.ToString(),
                        BuyerId = request.BuyerId,
                        BuyerName = request.Buyer != null ? $"{request.Buyer.FirstName} {request.Buyer.LastName}" : "Unknown",
                        BuyerAvatarUrl = _urlHelper.GetFullUrl(request.Buyer?.AvatarUrl),
                        BuyerRating = buyerRating,
                        Title = request.Title,
                        Category = request.Category,
                        ItemValue = request.ItemValue,
                        ImageUrl = _urlHelper.GetFullUrl(request.ImageUrl),
                        FromCountry = request.FromCountry,
                        FromCity = request.FromCity,
                        ToCountry = request.ToCountry,
                        ToCity = request.ToCity,
                        Description = request.Description,
                        TargetArrivalDate = request.TargetArrivalDate,
                        BudgetMax = request.BudgetMax,
                        Urgency = request.Urgency,
                        TotalPackages = request.TotalPackages,
                        EstimatedTotalWeightKg = request.EstimatedTotalWeightKg,
                        IsFragile = request.IsFragile,
                        BatteryType = request.BatteryType,
                        Status = request.Status,
                        CreatedAt = request.CreatedAt,
                        OfferCount = request.Offers.Count,
                        HasMatch = request.Matches.Any()
                    };
                }

                // Build Trip Summary Model (the traveler's trip assigned to this offer)
                TripSummaryModel? tripModel = null;
                if (o.Trip != null)
                {
                    // Calculate traveler rating
                    var travelerRating = await _context.Ratings
                        .Where(r => r.ToUserId == o.Trip.TravelerId && r.RoleContext == "BuyerRatesTraveler")
                        .AverageAsync(r => (decimal?)r.Score) ?? 0;

                    // Calculate used capacity from matches on this trip
                    var usedCapacity = await _context.Packages
                        .Where(p => p.Request.Matches.Any(m => m.TravelerTripId == o.Trip.Id && m.Status != "Cancelled"))
                        .SumAsync(p => (p.WeightKg ?? 0) * p.Quantity);

                    tripModel = new TripSummaryModel
                    {
                        Id = o.Trip.Id.ToString(),
                        TravelerId = o.Trip.TravelerId,
                        TravelerName = o.Trip.Traveler != null ? $"{o.Trip.Traveler.FirstName} {o.Trip.Traveler.LastName}" : "Unknown",
                        TravelerAvatarUrl = _urlHelper.GetFullUrl(o.Trip.Traveler?.AvatarUrl),
                        TravelerRating = travelerRating,
                        FromCountry = o.Trip.FromCountry,
                        FromCity = o.Trip.FromCity ?? "",
                        ToCountry = o.Trip.ToCountry,
                        ToCity = o.Trip.ToCity ?? "",
                        DepartureDate = o.Trip.DepartureDate,
                        ReturnDate = o.Trip.ReturnDate,
                        CapacityKg = o.Trip.CapacityKg,
                        UsedCapacityKg = usedCapacity,
                        AvailableCapacityKg = o.Trip.CapacityKg - usedCapacity,
                        Status = o.Trip.Status,
                        CreatedAt = o.Trip.CreatedAt,
                        OfferCount = o.Trip.Offers.Count,
                        MatchCount = o.Trip.Matches.Count
                    };
                }

                result.Add(new OfferSummaryModel
                {
                    Id = o.Id.ToString(),
                    Type = o.Type,
                    
                    // Traveler who made the offer
                    TravelerId = o.TravelerId,
                    TravelerName = o.Traveler != null ? $"{o.Traveler.FirstName} {o.Traveler.LastName}" : "Unknown",
                    
                    // Buyer who owns the request (who the offer is for)
                    BuyerId = request.BuyerId,
                    BuyerName = request.Buyer != null ? $"{request.Buyer.FirstName} {request.Buyer.LastName}" : "Unknown",
                    
                    RequestId = o.RequestId.HasValue ? o.RequestId.Value.ToString() : null,
                    RequestTitle = request.Title,
                    
                    // Trip fields
                    TravelerTripId = o.TravelerTripId.HasValue ? o.TravelerTripId.Value.ToString() : null,
                    
                    // Full request details (the request this offer is on)
                    Request = requestModel,
                    
                    // Full trip details (the traveler's trip assigned to this offer)
                    Trip = tripModel,
                    
                    Price = o.Price,
                    Message = o.Message,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    CounterOfferCount = o.Counters.Count
                });
            }

            return result;
        }

        // NEW: Get all offers for a specific trip (for trip owner or offer makers)
        public async Task<IEnumerable<OfferSummaryModel>> GetTripOffersAsync(string tripId, string userId)
        {
            // Check if trip exists
            var trip = await _context.TravelerTrips
                .Include(t => t.Traveler)
                .Include(t => t.Offers)  // Include offers for count
                .Include(t => t.Matches)  // Include matches for count
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId);

            if (trip == null)
                throw new ArgumentException("Trip not found");

            // Allow access if:
            // 1. User is the traveler who owns the trip, OR
            // 2. User is a buyer who has made an offer on this trip
            var isTripOwner = trip.TravelerId == userId;
            var hasOffered = await _context.Offers
                .AnyAsync(o => o.TravelerTripId.ToString() == tripId && o.BuyerId == userId);

            if (!isTripOwner && !hasOffered)
                throw new UnauthorizedAccessException("Access denied. You must be the trip owner or have an offer on this trip.");

            var offers = await _context.Offers
                .Where(o => o.TravelerTripId.ToString() == tripId)
                .Include(o => o.Buyer)
                .Include(o => o.Request)
                    .ThenInclude(r => r.Buyer)
                .Include(o => o.Request)
                    .ThenInclude(r => r.Offers)
                .Include(o => o.Request)
                    .ThenInclude(r => r.Matches)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Traveler)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Offers)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Matches)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var result = new List<OfferSummaryModel>();

            foreach (var o in offers)
            {
                // Build Request Summary Model (the buyer's request assigned to this offer)
                RequestSummaryModel? requestModel = null;
                if (o.Request != null)
                {
                    // Calculate buyer rating
                    var buyerRating = await _context.Ratings
                        .Where(r => r.ToUserId == o.Request.BuyerId && r.RoleContext == "TravelerRatesBuyer")
                        .AverageAsync(r => (decimal?)r.Score) ?? 0;

                    requestModel = new RequestSummaryModel
                    {
                        Id = o.Request.Id.ToString(),
                        BuyerId = o.Request.BuyerId,
                        BuyerName = o.Request.Buyer != null ? $"{o.Request.Buyer.FirstName} {o.Request.Buyer.LastName}" : "Unknown",
                        BuyerAvatarUrl = _urlHelper.GetFullUrl(o.Request.Buyer?.AvatarUrl),
                        BuyerRating = buyerRating,
                        Title = o.Request.Title,
                        Category = o.Request.Category,
                        ItemValue = o.Request.ItemValue,
                        ImageUrl = _urlHelper.GetFullUrl(o.Request.ImageUrl),
                        FromCountry = o.Request.FromCountry,
                        FromCity = o.Request.FromCity,
                        ToCountry = o.Request.ToCountry,
                        ToCity = o.Request.ToCity,
                        Description = o.Request.Description,
                        TargetArrivalDate = o.Request.TargetArrivalDate,
                        BudgetMax = o.Request.BudgetMax,
                        Urgency = o.Request.Urgency,
                        TotalPackages = o.Request.TotalPackages,
                        EstimatedTotalWeightKg = o.Request.EstimatedTotalWeightKg,
                        IsFragile = o.Request.IsFragile,
                        BatteryType = o.Request.BatteryType,
                        Status = o.Request.Status,
                        CreatedAt = o.Request.CreatedAt,
                        OfferCount = o.Request.Offers.Count,
                        HasMatch = o.Request.Matches.Any()
                    };
                }

                // Build Trip Summary Model (the trip this offer is on)
                TripSummaryModel? tripModel = null;
                if (trip != null)
                {
                    // Calculate traveler rating
                    var travelerRating = await _context.Ratings
                        .Where(r => r.ToUserId == trip.TravelerId && r.RoleContext == "BuyerRatesTraveler")
                        .AverageAsync(r => (decimal?)r.Score) ?? 0;

                    // Calculate used capacity from matches on this trip
                    var usedCapacity = await _context.Packages
                        .Where(p => p.Request.Matches.Any(m => m.TravelerTripId == trip.Id && m.Status != "Cancelled"))
                        .SumAsync(p => (p.WeightKg ?? 0) * p.Quantity);

                    tripModel = new TripSummaryModel
                    {
                        Id = trip.Id.ToString(),
                        TravelerId = trip.TravelerId,
                        TravelerName = trip.Traveler != null ? $"{trip.Traveler.FirstName} {trip.Traveler.LastName}" : "Unknown",
                        TravelerAvatarUrl = _urlHelper.GetFullUrl(trip.Traveler?.AvatarUrl),
                        TravelerRating = travelerRating,
                        FromCountry = trip.FromCountry,
                        FromCity = trip.FromCity ?? "",
                        ToCountry = trip.ToCountry,
                        ToCity = trip.ToCity ?? "",
                        DepartureDate = trip.DepartureDate,
                        ReturnDate = trip.ReturnDate,
                        CapacityKg = trip.CapacityKg,
                        UsedCapacityKg = usedCapacity,
                        AvailableCapacityKg = trip.CapacityKg - usedCapacity,
                        Status = trip.Status,
                        CreatedAt = trip.CreatedAt,
                        OfferCount = trip.Offers.Count,
                        MatchCount = trip.Matches.Count
                    };
                }

                result.Add(new OfferSummaryModel
                {
                    Id = o.Id.ToString(),
                    Type = o.Type,
                    
                    // Buyer making the offer
                    BuyerId = o.BuyerId,
                    BuyerName = o.Buyer != null ? $"{o.Buyer.FirstName} {o.Buyer.LastName}" : "Unknown",
                    
                    // Traveler who owns the trip (context for the offer)
                    TravelerTripId = o.TravelerTripId.HasValue ? o.TravelerTripId.Value.ToString() : null,
                    TravelerId = trip.TravelerId,
                    TravelerName = trip.Traveler != null ? $"{trip.Traveler.FirstName} {trip.Traveler.LastName}" : "Unknown",
                    
                    // Request fields
                    RequestId = o.RequestId.HasValue ? o.RequestId.Value.ToString() : null,
                    RequestTitle = o.Request != null ? o.Request.Title : null,
                    
                    // Full request details (the buyer's request assigned to this offer)
                    Request = requestModel,
                    
                    // Full trip details (the trip this offer is on)
                    Trip = tripModel,
                    
                    Price = o.Price,
                    Message = o.Message,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    CounterOfferCount = o.Counters.Count
                });
            }

            return result;
        }

        public async Task<string> UpdateOfferAsync(string offerId, string userId, UpdateOfferModel model)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .Include(o => o.Trip)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return "Offer not found";

            if (offer.Status != OfferStatus.Pending)
                return "Cannot update offer that is not pending";

            // Allow the creator of the offer to update it
            if (offer.Type == OfferType.TravelerOffer)
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsTravelerEnabled)
                    return "You must be a traveler to update offers. Please enable traveler mode in your profile.";

                if (offer.TravelerId != userId)
                    return "Access denied";
                
                // Check if request is still open
                if (offer.Request == null || offer.Request.Status != RequestStatus.Open)
                    return "Request is no longer open";
            }
            else // BuyerOffer
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsBuyerEnabled)
                    return "You must be a buyer to update buyer offers. Please enable buyer mode in your profile.";

                if (offer.BuyerId != userId)
                    return "Access denied";
                
                // Check if trip is still open
                if (offer.Trip == null || offer.Trip.Status != "Open")
                    return "Trip is no longer open";
            }

            offer.Price = model.Price;
            offer.Message = model.Message;
            offer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteOfferAsync(string offerId, string userId)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .Include(o => o.Trip)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return "Offer not found";

            if (offer.Status != OfferStatus.Pending)
                return "Cannot delete offer that is not pending";

            if (offer.Type == OfferType.TravelerOffer)
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsTravelerEnabled)
                    return "You must be a traveler to delete offers. Please enable traveler mode in your profile.";

                if (offer.TravelerId != userId)
                    return "Access denied";
                
                // Check if request is still open
                if (offer.Request == null || offer.Request.Status != RequestStatus.Open)
                    return "Request is no longer open";
            }
            else // BuyerOffer
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsBuyerEnabled)
                    return "You must be a buyer to delete buyer offers. Please enable buyer mode in your profile.";

                if (offer.BuyerId != userId)
                    return "Access denied";
                
                // Check if trip is still open
                if (offer.Trip == null || offer.Trip.Status != "Open")
                    return "Trip is no longer open";
            }

            _context.Offers.Remove(offer);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<AcceptOfferResult> AcceptOfferAsync(string offerId, string userId)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                    .ThenInclude(r => r.Buyer)
                .Include(o => o.Trip)
                    .ThenInclude(t => t.Traveler)
                .Include(o => o.Traveler)
                .Include(o => o.Buyer)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return new AcceptOfferResult { Success = false, ErrorMessage = "Offer not found" };

            if (offer.Status != OfferStatus.Pending)
                return new AcceptOfferResult { Success = false, ErrorMessage = "Offer is not pending" };

            // Handle based on offer type
            Match? createdMatch = null;
            
            if (offer.Type == OfferType.TravelerOffer)
            {
                // TRAVELER OFFER: Buyer is accepting traveler's offer on their request
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsBuyerEnabled)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "You must be a buyer to accept offers. Please enable buyer mode in your profile." };

                if (offer.Request == null || offer.Request.BuyerId != userId)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Access denied" };

                // Check if request is still open
                if (offer.Request.Status != RequestStatus.Open)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Request is no longer open" };

                // Check if request already has a match
                var existingMatch = await _context.Matches
                    .FirstOrDefaultAsync(m => m.RequestId == offer.RequestId);

                if (existingMatch != null)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Request already has an accepted offer" };

                offer.Status = OfferStatus.Accepted;
                offer.UpdatedAt = DateTime.UtcNow;

                // Validate TravelerTripId is set on the offer (traveler offers should have their trip ID)
                if (!offer.TravelerTripId.HasValue)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Offer is missing TravelerTripId. Cannot create match." };

                // Create match
                var match = new Match
                {
                    RequestId = offer.RequestId,
                    TravelerTripId = offer.TravelerTripId.Value,  // Include traveler's trip ID
                    BuyerId = offer.Request.BuyerId,
                    TravelerId = offer.TravelerId!,
                    OfferId = offer.Id,
                    Status = "Created"
                };

                _context.Matches.Add(match);
                createdMatch = match;

                // Update request status
                offer.Request.Status = RequestStatus.InProgress;
                offer.Request.UpdatedAt = DateTime.UtcNow;

                // Reject other offers for this request
                var otherOffers = await _context.Offers
                    .Where(o => o.RequestId == offer.RequestId && o.Id != offer.Id)
                    .ToListAsync();

                foreach (var otherOffer in otherOffers)
                {
                    otherOffer.Status = OfferStatus.Rejected;
                    otherOffer.UpdatedAt = DateTime.UtcNow;
                }
            }
            else // OfferType.BuyerOffer
            {
                // BUYER OFFER: Traveler is accepting buyer's offer on their trip
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsTravelerEnabled)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "You must be a traveler to accept buyer offers. Please enable traveler mode in your profile." };

                if (offer.Trip == null || offer.Trip.TravelerId != userId)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Access denied" };

                // Check if trip is still open
                if (offer.Trip.Status != "Open")
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Trip is no longer open" };

                // Check if trip already has a match (to keep it simple - one trip, one buyer)
                var existingMatch = await _context.Matches
                    .FirstOrDefaultAsync(m => m.TravelerTripId == offer.TravelerTripId);

                if (existingMatch != null)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Trip already has an accepted offer" };

                offer.Status = OfferStatus.Accepted;
                offer.UpdatedAt = DateTime.UtcNow;

                // Validate TravelerTripId is set on the offer
                if (!offer.TravelerTripId.HasValue)
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Offer is missing TravelerTripId. Cannot create match." };

                // Create match
                var match = new Match
                {
                    RequestId = offer.RequestId,  // ✅ CRITICAL FIX: Include RequestId from the buyer's offer
                    TravelerTripId = offer.TravelerTripId.Value,  // Explicitly use .Value to ensure it's not null
                    BuyerId = offer.BuyerId!,
                    TravelerId = offer.Trip.TravelerId,
                    OfferId = offer.Id,
                    Status = "Created"
                };

                _context.Matches.Add(match);
                createdMatch = match;

                // Update trip status to InProgress (one trip, one buyer - keep it simple!)
                offer.Trip.Status = "InProgress";
                offer.Trip.UpdatedAt = DateTime.UtcNow;

                // Reject ALL other pending offers on this trip (from any buyer)
                var otherOffers = await _context.Offers
                    .Where(o => o.TravelerTripId == offer.TravelerTripId && o.Id != offer.Id && o.Status == OfferStatus.Pending)
                    .ToListAsync();

                foreach (var otherOffer in otherOffers)
                {
                    otherOffer.Status = OfferStatus.Rejected;
                    otherOffer.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();
            
            // Verify TravelerTripId was saved correctly (for both offer types)
            if (createdMatch != null && createdMatch.TravelerTripId.HasValue)
            {
                var savedMatch = await _context.Matches.FindAsync(createdMatch.Id);
                if (savedMatch?.TravelerTripId == null)
                {
                    return new AcceptOfferResult { Success = false, ErrorMessage = "Error: TravelerTripId was not saved correctly. Please try again." };
                }
            }
            
            // Build match summary model to return
            if (createdMatch == null)
                return new AcceptOfferResult { Success = false, ErrorMessage = "Failed to create match" };
            
            string matchType;
            string title;
            string fromCountry, toCountry;
            DateTime? expectedDeliveryDate;
            string travelerName;
            string buyerName;

            if (createdMatch.RequestId.HasValue && offer.Request != null)
            {
                // TRAVELER OFFER MATCH
                matchType = "TravelerOffer";
                title = offer.Request.Title;
                fromCountry = offer.Request.FromCountry;
                toCountry = offer.Request.ToCountry;
                expectedDeliveryDate = offer.Request.TargetArrivalDate;
                travelerName = offer.Traveler != null ? $"{offer.Traveler.FirstName} {offer.Traveler.LastName}" : "Unknown";
                buyerName = $"{offer.Request.Buyer.FirstName} {offer.Request.Buyer.LastName}";
            }
            else if (createdMatch.TravelerTripId.HasValue && offer.Trip != null)
            {
                // BUYER OFFER MATCH
                matchType = "BuyerOffer";
                var fromCity = !string.IsNullOrEmpty(offer.Trip.FromCity) ? offer.Trip.FromCity : "Unknown";
                var toCity = !string.IsNullOrEmpty(offer.Trip.ToCity) ? offer.Trip.ToCity : "Unknown";
                title = $"Trip from {fromCity} to {toCity}";
                fromCountry = offer.Trip.FromCountry;
                toCountry = offer.Trip.ToCountry;
                expectedDeliveryDate = offer.Trip.DepartureDate;
                travelerName = $"{offer.Trip.Traveler.FirstName} {offer.Trip.Traveler.LastName}";
                buyerName = offer.Buyer != null ? $"{offer.Buyer.FirstName} {offer.Buyer.LastName}" : "Unknown";
            }
            else
            {
                return new AcceptOfferResult { Success = false, ErrorMessage = "Invalid match type" };
            }

            var matchSummary = new MatchSummaryModel
            {
                Id = createdMatch.Id.ToString(),
                RequestId = createdMatch.RequestId?.ToString(),
                TravelerTripId = createdMatch.TravelerTripId?.ToString(),
                MatchType = matchType,
                Title = title,
                TravelerName = travelerName,
                BuyerName = buyerName,
                AgreedPrice = offer.Price,
                Status = createdMatch.Status,
                CreatedAt = createdMatch.CreatedAt,
                UpdatedAt = createdMatch.UpdatedAt,
                FromCountry = fromCountry,
                ToCountry = toCountry,
                ExpectedDeliveryDate = expectedDeliveryDate
            };

            return new AcceptOfferResult 
            { 
                Success = true, 
                Match = matchSummary,
                OfferId = offer.Id.ToString(),
                BuyerId = createdMatch.BuyerId
            };
        }

        public async Task<string> RejectOfferAsync(string offerId, string userId)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .Include(o => o.Trip)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return "Offer not found";

            if (offer.Status != OfferStatus.Pending)
                return "Offer is not pending";

            // Handle based on offer type
            if (offer.Type == OfferType.TravelerOffer)
            {
                // Buyer rejecting traveler's offer
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsBuyerEnabled)
                    return "You must be a buyer to reject offers. Please enable buyer mode in your profile.";

                if (offer.Request == null || offer.Request.BuyerId != userId)
                    return "Access denied";
                
                // Check if request is still open
                if (offer.Request.Status != RequestStatus.Open)
                    return "Request is no longer open";
            }
            else // OfferType.BuyerOffer
            {
                // Traveler rejecting buyer's offer
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsTravelerEnabled)
                    return "You must be a traveler to reject buyer offers. Please enable traveler mode in your profile.";

                if (offer.Trip == null || offer.Trip.TravelerId != userId)
                    return "Access denied";
                
                // Check if trip is still open
                if (offer.Trip.Status != "Open")
                    return "Trip is no longer open";
            }

            offer.Status = OfferStatus.Rejected;
            offer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> WithdrawOfferAsync(string offerId, string userId)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .Include(o => o.Trip)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return "Offer not found";

            if (offer.Status != OfferStatus.Pending)
                return "Cannot withdraw offer that is not pending";

            // Handle based on offer type
            if (offer.Type == OfferType.TravelerOffer)
            {
                // Traveler withdrawing their offer
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsTravelerEnabled)
                    return "You must be a traveler to withdraw offers. Please enable traveler mode in your profile.";

                if (offer.TravelerId != userId)
                    return "You are not the traveler who created this offer";
                
                // Check if request is still open
                if (offer.Request == null || offer.Request.Status != RequestStatus.Open)
                    return "Request is no longer open";
            }
            else // OfferType.BuyerOffer
            {
                // Buyer withdrawing their offer
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsBuyerEnabled)
                    return "You must be a buyer to withdraw buyer offers. Please enable buyer mode in your profile.";

                if (offer.BuyerId != userId)
                    return "You are not the buyer who created this offer";
                
                // Check if trip is still open
                if (offer.Trip == null || offer.Trip.Status != "Open")
                    return "Trip is no longer open";
            }

            offer.Status = OfferStatus.Withdrawn;
            offer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> CreateCounterOfferAsync(string offerId, string userId, CreateCounterOfferModel model)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .Include(o => o.Trip)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return "Offer not found";

            // Check if user has access to create counter offer (handles both offer types)
            bool hasAccess = false;
            if (offer.Type == OfferType.TravelerOffer)
            {
                // Traveler offer: accessible by traveler or request owner (buyer)
                hasAccess = offer.TravelerId == userId || (offer.Request != null && offer.Request.BuyerId == userId);
                
                // Check if request is still open
                if (offer.Request == null || offer.Request.Status != RequestStatus.Open)
                    return "Request is no longer open for counter offers";
            }
            else // BuyerOffer
            {
                // Buyer offer: accessible by buyer or trip owner (traveler)
                hasAccess = offer.BuyerId == userId || (offer.Trip != null && offer.Trip.TravelerId == userId);
                
                // Check if trip is still open
                if (offer.Trip == null || offer.Trip.Status != "Open")
                    return "Trip is no longer open for counter offers";
            }

            if (!hasAccess)
                return "Access denied";

            if (offer.Status != OfferStatus.Pending)
                return "Offer is not pending";


            var counterOffer = new OfferCounter
            {
                OfferId = Guid.Parse(offerId),
                ByUserId = userId,
                Price = model.Price,
                Message = model.Message
            };

            _context.OfferCounters.Add(counterOffer);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<CounterOfferModel>> GetCounterOffersAsync(string offerId, string userId)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .Include(o => o.Trip)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                throw new ArgumentException("Offer not found");

            // Check access (handles both offer types)
            bool hasAccess = false;
            if (offer.Type == OfferType.TravelerOffer)
            {
                // Traveler offer: accessible by traveler or request owner (buyer)
                hasAccess = offer.TravelerId == userId || (offer.Request != null && offer.Request.BuyerId == userId);
            }
            else // BuyerOffer
            {
                // Buyer offer: accessible by buyer or trip owner (traveler)
                hasAccess = offer.BuyerId == userId || (offer.Trip != null && offer.Trip.TravelerId == userId);
            }

            if (!hasAccess)
                throw new UnauthorizedAccessException("Access denied");

            return await _context.OfferCounters
                .Where(c => c.OfferId.ToString() == offerId)
                .Include(c => c.ByUser)
                .Select(c => new CounterOfferModel
                {
                    Id = c.Id.ToString(),
                    OfferId = c.OfferId.ToString(),
                    ByUserId = c.ByUserId,
                    ByUserName = $"{c.ByUser.FirstName} {c.ByUser.LastName}",
                    Price = c.Price,
                    Message = c.Message,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    Status = c.Status
                })
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<string> AcceptCounterOfferAsync(string counterOfferId, string userId)
        {
            var counterOffer = await _context.OfferCounters
                .Include(c => c.Offer)
                    .ThenInclude(o => o.Request)
                .Include(c => c.Offer)
                    .ThenInclude(o => o.Trip)
                .FirstOrDefaultAsync(c => c.Id.ToString() == counterOfferId);

            if (counterOffer == null)
                return "Counter offer not found";

            // User can only accept a counter offer they did NOT create
            if (counterOffer.ByUserId == userId)
                return "You cannot accept your own counter offer";

            // Check if user has permission (handles both offer types)
            bool hasAccess = false;
            if (counterOffer.Offer.Type == OfferType.TravelerOffer)
            {
                // Traveler offer: accessible by traveler or request owner (buyer)
                hasAccess = counterOffer.Offer.TravelerId == userId || 
                           (counterOffer.Offer.Request != null && counterOffer.Offer.Request.BuyerId == userId);
            }
            else // BuyerOffer
            {
                // Buyer offer: accessible by buyer or trip owner (traveler)
                hasAccess = counterOffer.Offer.BuyerId == userId || 
                           (counterOffer.Offer.Trip != null && counterOffer.Offer.Trip.TravelerId == userId);
            }

            if (!hasAccess)
                return "Access denied";

            if (counterOffer.Offer.Status != OfferStatus.Pending)
                return "Offer is not pending";

            if (counterOffer.Status != CounterOfferStatus.Pending)
                return "Counter offer is not pending";

            Match? createdMatch = null;  // Track created match for verification

            // Handle based on offer type
            if (counterOffer.Offer.Type == OfferType.TravelerOffer)
            {
                // TRAVELER OFFER: Check if request is still open
                if (counterOffer.Offer.Request == null || counterOffer.Offer.Request.Status != RequestStatus.Open)
                    return "Request is no longer open";

                // Check if request already has a match
                var existingMatch = await _context.Matches
                    .FirstOrDefaultAsync(m => m.RequestId == counterOffer.Offer.RequestId);

                if (existingMatch != null)
                    return "Request already has an accepted offer";

                // Update offer price with counter offer price
                counterOffer.Offer.Price = counterOffer.Price;
                counterOffer.Offer.Message = counterOffer.Message;
                counterOffer.Offer.Status = OfferStatus.Accepted;
                counterOffer.Offer.UpdatedAt = DateTime.UtcNow;

                // Mark counter offer as accepted
                counterOffer.Status = CounterOfferStatus.Accepted;
                counterOffer.UpdatedAt = DateTime.UtcNow;

                // Validate TravelerTripId is set on the offer
                if (!counterOffer.Offer.TravelerTripId.HasValue)
                    return "Offer is missing TravelerTripId. Cannot create match.";

                // Create match
                var match = new Match
                {
                    RequestId = counterOffer.Offer.RequestId,
                    TravelerTripId = counterOffer.Offer.TravelerTripId.Value,  // Include traveler's trip ID
                    BuyerId = counterOffer.Offer.Request.BuyerId,
                    TravelerId = counterOffer.Offer.TravelerId!,
                    OfferId = counterOffer.Offer.Id,
                    Status = "Created"
                };

                _context.Matches.Add(match);

                // Update request status
                counterOffer.Offer.Request.Status = RequestStatus.InProgress;
                counterOffer.Offer.Request.UpdatedAt = DateTime.UtcNow;

                // Reject all other offers for this request
                var otherOffers = await _context.Offers
                    .Where(o => o.RequestId == counterOffer.Offer.RequestId && o.Id != counterOffer.Offer.Id)
                    .ToListAsync();

                foreach (var otherOffer in otherOffers)
                {
                    otherOffer.Status = OfferStatus.Rejected;
                    otherOffer.UpdatedAt = DateTime.UtcNow;
                }
            }
            else // OfferType.BuyerOffer
            {
                // BUYER OFFER: Check if trip is still open
                if (counterOffer.Offer.Trip == null || counterOffer.Offer.Trip.Status != "Open")
                    return "Trip is no longer open";

                // Check if trip already has a match
                var existingMatch = await _context.Matches
                    .FirstOrDefaultAsync(m => m.TravelerTripId == counterOffer.Offer.TravelerTripId);

                if (existingMatch != null)
                    return "Trip already has an accepted offer";

                // Update offer price with counter offer price
                counterOffer.Offer.Price = counterOffer.Price;
                counterOffer.Offer.Message = counterOffer.Message;
                counterOffer.Offer.Status = OfferStatus.Accepted;
                counterOffer.Offer.UpdatedAt = DateTime.UtcNow;

                // Mark counter offer as accepted
                counterOffer.Status = CounterOfferStatus.Accepted;
                counterOffer.UpdatedAt = DateTime.UtcNow;

                // Validate TravelerTripId is set on the offer
                if (!counterOffer.Offer.TravelerTripId.HasValue)
                    return "Offer is missing TravelerTripId. Cannot create match.";

                // Create match
                var match = new Match
                {
                    TravelerTripId = counterOffer.Offer.TravelerTripId.Value,  // Explicitly use .Value to ensure it's not null
                    BuyerId = counterOffer.Offer.BuyerId!,
                    TravelerId = counterOffer.Offer.Trip.TravelerId,
                    OfferId = counterOffer.Offer.Id,
                    Status = "Created"
                };

                _context.Matches.Add(match);
                createdMatch = match;  // Track the created match

                // Update trip status
                counterOffer.Offer.Trip.Status = "InProgress";
                counterOffer.Offer.Trip.UpdatedAt = DateTime.UtcNow;

                // Reject all other offers for this trip
                var otherOffers = await _context.Offers
                    .Where(o => o.TravelerTripId == counterOffer.Offer.TravelerTripId && o.Id != counterOffer.Offer.Id && o.Status == OfferStatus.Pending)
                    .ToListAsync();

                foreach (var otherOffer in otherOffers)
                {
                    otherOffer.Status = OfferStatus.Rejected;
                    otherOffer.UpdatedAt = DateTime.UtcNow;
                }
            }

            // Reject all other pending counter offers on this offer
            var otherCounterOffers = await _context.OfferCounters
                .Where(c => c.OfferId == counterOffer.OfferId && c.Id != counterOffer.Id && c.Status == CounterOfferStatus.Pending)
                .ToListAsync();

            foreach (var other in otherCounterOffers)
            {
                other.Status = CounterOfferStatus.Rejected;
                other.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            
            // Verify TravelerTripId was saved correctly (for buyer offer matches)
            if (createdMatch != null && createdMatch.TravelerTripId.HasValue && counterOffer.Offer.Type == OfferType.BuyerOffer)
            {
                var savedMatch = await _context.Matches.FindAsync(createdMatch.Id);
                if (savedMatch?.TravelerTripId == null)
                {
                    return "Error: TravelerTripId was not saved correctly. Please try again.";
                }
            }
            
            return "";
        }

        public async Task<string> RejectCounterOfferAsync(string counterOfferId, string userId)
        {
            var counterOffer = await _context.OfferCounters
                .Include(c => c.Offer)
                    .ThenInclude(o => o.Request)
                .Include(c => c.Offer)
                    .ThenInclude(o => o.Trip)
                .FirstOrDefaultAsync(c => c.Id.ToString() == counterOfferId);

            if (counterOffer == null)
                return "Counter offer not found";

            // User can only reject a counter offer they did NOT create
            if (counterOffer.ByUserId == userId)
                return "You cannot reject your own counter offer";

            // Check if user has permission (handles both offer types)
            bool hasAccess = false;
            if (counterOffer.Offer.Type == OfferType.TravelerOffer)
            {
                // Traveler offer: accessible by traveler or request owner (buyer)
                hasAccess = counterOffer.Offer.TravelerId == userId || 
                           (counterOffer.Offer.Request != null && counterOffer.Offer.Request.BuyerId == userId);
                
                // Check if request is still open
                if (counterOffer.Offer.Request == null || counterOffer.Offer.Request.Status != RequestStatus.Open)
                    return "Request is no longer open";
            }
            else // BuyerOffer
            {
                // Buyer offer: accessible by buyer or trip owner (traveler)
                hasAccess = counterOffer.Offer.BuyerId == userId || 
                           (counterOffer.Offer.Trip != null && counterOffer.Offer.Trip.TravelerId == userId);
                
                // Check if trip is still open
                if (counterOffer.Offer.Trip == null || counterOffer.Offer.Trip.Status != "Open")
                    return "Trip is no longer open";
            }

            if (!hasAccess)
                return "Access denied";

            if (counterOffer.Status != CounterOfferStatus.Pending)
                return "Counter offer is not pending";

            // Mark counter offer as rejected
            counterOffer.Status = CounterOfferStatus.Rejected;
            counterOffer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<OfferAnalyticsModel> GetOfferAnalyticsAsync(string offerId, string userId)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsTravelerEnabled)
                throw new UnauthorizedAccessException("You must be a traveler to view offer analytics.");

            var offer = await _context.Offers
                .Include(o => o.Counters)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId && o.TravelerId == userId);

            if (offer == null)
                throw new ArgumentException("Offer not found");

            var userOffers = await _context.Offers
                .Where(o => o.TravelerId == userId)
                .ToListAsync();

            var analytics = new OfferAnalyticsModel
            {
                TotalOffers = userOffers.Count,
                AcceptedOffers = userOffers.Count(o => o.Status == OfferStatus.Accepted),
                RejectedOffers = userOffers.Count(o => o.Status == OfferStatus.Rejected),
                PendingOffers = userOffers.Count(o => o.Status == OfferStatus.Pending),
                WithdrawnOffers = userOffers.Count(o => o.Status == OfferStatus.Withdrawn),
                AverageOfferPrice = userOffers.Any() ? userOffers.Average(o => o.Price) : 0,
                HighestOfferPrice = userOffers.Any() ? userOffers.Max(o => o.Price) : 0,
                LowestOfferPrice = userOffers.Any() ? userOffers.Min(o => o.Price) : 0,
                TotalEarnings = 0, // This would need to be calculated from payouts
                AverageResponseTime = TimeSpan.Zero, // This would need to be calculated
                CounterOfferCount = offer.Counters.Count,
                AcceptedCounterOffers = offer.Counters.Count(c => c.Status == CounterOfferStatus.Accepted),
                RejectedCounterOffers = offer.Counters.Count(c => c.Status == CounterOfferStatus.Rejected),
                PendingCounterOffers = offer.Counters.Count(c => c.Status == CounterOfferStatus.Pending)
            };

            return analytics;
        }

        public async Task<IEnumerable<OfferSummaryModel>> GetRecommendedOffersAsync(string travelerId)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(travelerId);
            if (user == null || !user.IsTravelerEnabled)
                return new List<OfferSummaryModel>();

            // Get traveler's upcoming trips
            var trips = await _context.TravelerTrips
                .Where(t => t.TravelerId == travelerId && t.Status == "Open" && !t.IsDeleted)
                .ToListAsync();

            if (!trips.Any())
                return new List<OfferSummaryModel>();

            var fromCountries = trips.Select(t => t.FromCountry).Distinct();
            var toCountries = trips.Select(t => t.ToCountry).Distinct();

            // Get requests that match traveler's routes
            var matchingRequests = await _context.BuyerRequests
                .Where(r => !r.IsDeleted && r.Status == RequestStatus.Open)
                .Where(r => fromCountries.Contains(r.FromCountry) && toCountries.Contains(r.ToCountry))
                .Select(r => r.Id)
                .ToListAsync();

            // Get offers for these requests that the traveler hasn't made
            return await _context.Offers
                .Where(o => o.RequestId.HasValue && matchingRequests.Contains(o.RequestId.Value) && o.TravelerId != travelerId)
                .Include(o => o.Traveler)
                .Select(o => new OfferSummaryModel
                {
                    Id = o.Id.ToString(),
                    TravelerId = o.TravelerId,
                    TravelerName = $"{o.Traveler.FirstName} {o.Traveler.LastName}",
                    Price = o.Price,
                    Message = o.Message,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    CounterOfferCount = o.Counters.Count
                })
                .OrderByDescending(o => o.CreatedAt)
                .Take(20)
                .ToListAsync();
        }

        public async Task<string> SendOfferMessageAsync(string offerId, string userId, SendMessageModel model)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .Include(o => o.Trip)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                return "Offer not found";

            // Check if user has access to send messages (handles both offer types)
            bool hasAccess = false;
            if (offer.Type == OfferType.TravelerOffer)
            {
                // Traveler offer: accessible by traveler or request owner (buyer)
                hasAccess = offer.TravelerId == userId || (offer.Request != null && offer.Request.BuyerId == userId);
            }
            else // BuyerOffer
            {
                // Buyer offer: accessible by buyer or trip owner (traveler)
                hasAccess = offer.BuyerId == userId || (offer.Trip != null && offer.Trip.TravelerId == userId);
            }

            if (!hasAccess)
                return "Access denied";

            var message = new OfferMessage
            {
                OfferId = Guid.Parse(offerId),
                FromUserId = userId,
                Message = model.Message,
                IsRead = false
            };

            _context.OfferMessages.Add(message);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<OfferMessageModel>> GetOfferMessagesAsync(string offerId, string userId)
        {
            var offer = await _context.Offers
                .Include(o => o.Request)
                .Include(o => o.Trip)
                .FirstOrDefaultAsync(o => o.Id.ToString() == offerId);

            if (offer == null)
                throw new ArgumentException("Offer not found");

            // Check access (handles both offer types)
            bool hasAccess = false;
            if (offer.Type == OfferType.TravelerOffer)
            {
                // Traveler offer: accessible by traveler or request owner (buyer)
                hasAccess = offer.TravelerId == userId || (offer.Request != null && offer.Request.BuyerId == userId);
            }
            else // BuyerOffer
            {
                // Buyer offer: accessible by buyer or trip owner (traveler)
                hasAccess = offer.BuyerId == userId || (offer.Trip != null && offer.Trip.TravelerId == userId);
            }

            if (!hasAccess)
                throw new UnauthorizedAccessException("Access denied");

            return await _context.OfferMessages
                .Where(m => m.OfferId.ToString() == offerId)
                .Include(m => m.FromUser)
                .Select(m => new OfferMessageModel
                {
                    Id = m.Id.ToString(),
                    OfferId = m.OfferId.ToString(),
                    FromUserId = m.FromUserId,
                    FromUserName = $"{m.FromUser.FirstName} {m.FromUser.LastName}",
                    Message = m.Message,
                    CreatedAt = m.CreatedAt,
                    IsRead = m.IsRead
                })
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }
    }
}
