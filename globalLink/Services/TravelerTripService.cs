using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.EntityFrameworkCore;

namespace globalLink.Services
{
    public class TravelerTripService : ITravelerTripService
    {
        private readonly ApplicationDbContext _context;
        private readonly IUrlHelperService _urlHelper;

        public TravelerTripService(ApplicationDbContext context, IUrlHelperService urlHelper)
        {
            _context = context;
            _urlHelper = urlHelper;
        }

        public async Task<string> CreateTripAsync(string travelerId, CreateTripModel model)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(travelerId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to create trips. Please enable traveler mode in your profile.";

            // Validate ReceiveAddressId if provided
            if (model.ReceiveAddressId.HasValue)
            {
                var addressExists = await _context.UserAddresses
                    .AnyAsync(a => a.Id == model.ReceiveAddressId.Value && a.UserId == travelerId);
                    
                if (!addressExists)
                    return "Invalid ReceiveAddressId. The address does not exist or does not belong to you.";
            }

            var trip = new TravelerTrip
            {
                TravelerId = travelerId,
                FromCountry = model.FromCountry,
                FromCity = model.FromCity,
                ToCountry = model.ToCountry,
                ToCity = model.ToCity,
                DepartureDate = model.DepartureDate,
                ReturnDate = model.ReturnDate,
                CapacityKg = model.CapacityKg,
                Notes = model.Notes,
                Status = "Open",
                MaxPackageWeightKg = model.MaxPackageWeightKg,
                ReceiveAddressId = model.ReceiveAddressId,
                ReceiveWindowStartUtc = model.ReceiveWindowStartUtc,
                ReceiveByDeadlineUtc = model.ReceiveByDeadlineUtc
            };

            _context.TravelerTrips.Add(trip);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<TripDetailsModel> GetTripDetailsAsync(string tripId, string userId)
        {
            var trip = await _context.TravelerTrips
                .Include(t => t.Traveler)
                .Include(t => t.Offers)
                    .ThenInclude(o => o.Request)
                .Include(t => t.Matches)
                    .ThenInclude(m => m.Request)
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId);

            if (trip == null)
                throw new ArgumentException("Trip not found");

            if (trip.TravelerId != userId)
                throw new UnauthorizedAccessException("Access denied");

            var usedCapacity = await CalculateUsedCapacityAsync(tripId);
            var availableCapacity = trip.CapacityKg - usedCapacity;

            var offers = trip.Offers.Select(o => new OfferSummaryModel
            {
                Id = o.Id.ToString(),
                TravelerId = o.TravelerId,
                TravelerName = $"{o.Traveler.FirstName} {o.Traveler.LastName}",
                Price = o.Price,
                Message = o.Message,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                CounterOfferCount = o.Counters.Count
            }).ToList();

            var matches = trip.Matches.Select(m => new MatchModel
            {
                Id = m.Id.ToString(),
                TravelerId = m.TravelerId,
                TravelerName = $"{m.Traveler.FirstName} {m.Traveler.LastName}",
                OfferId = m.OfferId.ToString(),
                Status = m.Status,
                CreatedAt = m.CreatedAt,
                ReceiveOtpVerifiedAtUtc = m.ReceiveOtpVerifiedAtUtc
            }).ToList();

            UserAddressModel? receiveAddress = null;
            if (trip.ReceiveAddressId.HasValue)
            {
                var address = await _context.UserAddresses
                    .FirstOrDefaultAsync(a => a.Id == trip.ReceiveAddressId.Value);
                
                if (address != null)
                {
                    receiveAddress = new UserAddressModel
                    {
                        Id = address.Id.ToString(),
                        Label = address.Label,
                        Country = address.Country,
                        City = address.City,
                        Line1 = address.Line1,
                        Line2 = address.Line2,
                        PostalCode = address.PostalCode,
                        IsDefault = address.IsDefault
                    };
                }
            }

            return new TripDetailsModel
            {
                Id = trip.Id.ToString(),
                TravelerId = trip.TravelerId,
                TravelerName = $"{trip.Traveler.FirstName} {trip.Traveler.LastName}",
                FromCountry = trip.FromCountry,
                FromCity = trip.FromCity,
                ToCountry = trip.ToCountry,
                ToCity = trip.ToCity,
                DepartureDate = trip.DepartureDate,
                ReturnDate = trip.ReturnDate,
                CapacityKg = trip.CapacityKg,
                UsedCapacityKg = usedCapacity,
                AvailableCapacityKg = availableCapacity,
                Notes = trip.Notes,
                Status = trip.Status,
                CreatedAt = trip.CreatedAt,
                UpdatedAt = trip.UpdatedAt,
                MaxPackageWeightKg = trip.MaxPackageWeightKg,
                ReceiveAddressId = trip.ReceiveAddressId,
                ReceiveAddress = receiveAddress,
                ReceiveWindowStartUtc = trip.ReceiveWindowStartUtc,
                ReceiveByDeadlineUtc = trip.ReceiveByDeadlineUtc,
                Offers = offers,
                Matches = matches
            };
        }

        public async Task<IEnumerable<TripSummaryModel>> GetUserTripsAsync(string userId, string? status = null)
        {
            var query = _context.TravelerTrips
                .Include(t => t.Traveler)
                .Where(t => t.TravelerId == userId && !t.IsDeleted);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            var trips = await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            var result = new List<TripSummaryModel>();
            foreach (var trip in trips)
            {
                var usedCapacity = await CalculateUsedCapacityAsync(trip.Id.ToString());
                var availableCapacity = trip.CapacityKg - usedCapacity;

                // Calculate traveler rating (average of all ratings received as traveler)
                var travelerRating = await _context.Ratings
                    .Where(r => r.ToUserId == trip.TravelerId && r.RoleContext == "BuyerRatesTraveler")
                    .AverageAsync(r => (decimal?)r.Score) ?? 0;

                result.Add(new TripSummaryModel
                {
                    Id = trip.Id.ToString(),
                    TravelerId = trip.TravelerId,
                    TravelerName = $"{trip.Traveler.FirstName} {trip.Traveler.LastName}",
                    TravelerAvatarUrl = _urlHelper.GetFullUrl(trip.Traveler.AvatarUrl),
                    TravelerRating = travelerRating,
                    FromCountry = trip.FromCountry,
                    FromCity = trip.FromCity,
                    ToCountry = trip.ToCountry,
                    ToCity = trip.ToCity,
                    DepartureDate = trip.DepartureDate,
                    ReturnDate = trip.ReturnDate,
                    CapacityKg = trip.CapacityKg,
                    UsedCapacityKg = usedCapacity,
                    AvailableCapacityKg = availableCapacity,
                    Status = trip.Status,
                    CreatedAt = trip.CreatedAt,
                    OfferCount = trip.Offers.Count,
                    MatchCount = trip.Matches.Count
                });
            }

            return result;
        }

        public async Task<string> UpdateTripAsync(string tripId, string userId, UpdateTripModel model)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to update trips. Please enable traveler mode in your profile.";

            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                return "Trip not found";

            if (trip.Status != "Open")
                return "Cannot update trip that is not in Open status";

            // Validate ReceiveAddressId if provided
            if (model.ReceiveAddressId.HasValue)
            {
                var addressExists = await _context.UserAddresses
                    .AnyAsync(a => a.Id == model.ReceiveAddressId.Value && a.UserId == userId);
                    
                if (!addressExists)
                    return "Invalid ReceiveAddressId. The address does not exist or does not belong to you.";
            }

            trip.FromCountry = model.FromCountry;
            trip.FromCity = model.FromCity;
            trip.ToCountry = model.ToCountry;
            trip.ToCity = model.ToCity;
            trip.DepartureDate = model.DepartureDate;
            trip.ReturnDate = model.ReturnDate;
            trip.CapacityKg = model.CapacityKg;
            trip.Notes = model.Notes;
            trip.MaxPackageWeightKg = model.MaxPackageWeightKg;
            trip.ReceiveAddressId = model.ReceiveAddressId;
            trip.ReceiveWindowStartUtc = model.ReceiveWindowStartUtc;
            trip.ReceiveByDeadlineUtc = model.ReceiveByDeadlineUtc;
            trip.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteTripAsync(string tripId, string userId)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to delete trips. Please enable traveler mode in your profile.";

            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                return "Trip not found";

            if (trip.Status != "Open")
                return "Cannot delete trip that is not in Open status";

            trip.IsDeleted = true;
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> StartTripAsync(string tripId, string userId)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to start trips. Please enable traveler mode in your profile.";

            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                return "Trip not found";

            if (trip.Status != "Open")
                return "Trip is not in Open status";

            trip.Status = "InProgress";
            trip.UpdatedAt = DateTime.UtcNow;

            // Update related matches
            var matches = await _context.Matches
                .Where(m => m.TravelerId == userId && m.Status == "Paid")
                .ToListAsync();

            foreach (var match in matches)
            {
                match.Status = "InTransit";
            }

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> CompleteTripAsync(string tripId, string userId)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to complete trips. Please enable traveler mode in your profile.";

            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                return "Trip not found";

            if (trip.Status != "InProgress")
                return "Trip is not in progress";

            trip.Status = "Completed";
            trip.UpdatedAt = DateTime.UtcNow;

            // Update related matches
            var matches = await _context.Matches
                .Where(m => m.TravelerId == userId && m.Status == "InTransit")
                .ToListAsync();

            foreach (var match in matches)
            {
                match.Status = "Delivered";
            }

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> CancelTripAsync(string tripId, string userId)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to cancel trips. Please enable traveler mode in your profile.";

            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                return "Trip not found";

            if (trip.Status == "Completed")
                return "Cannot cancel completed trip";

            trip.Status = "Cancelled";
            trip.UpdatedAt = DateTime.UtcNow;

            // Cancel related matches
            var matches = await _context.Matches
                .Where(m => m.TravelerId == userId && m.Status != "Cancelled")
                .ToListAsync();

            foreach (var match in matches)
            {
                match.Status = "Cancelled";
            }

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<TripSummaryModel>> SearchTripsAsync(SearchTripsModel model)
        {
            var query = _context.TravelerTrips
                .Include(t => t.Traveler)
                .Where(t => !t.IsDeleted && t.Status == "Open");

            if (!string.IsNullOrEmpty(model.FromCountry))
                query = query.Where(t => t.FromCountry == model.FromCountry);

            if (!string.IsNullOrEmpty(model.ToCountry))
                query = query.Where(t => t.ToCountry == model.ToCountry);

            if (model.MinDepartureDate.HasValue)
                query = query.Where(t => t.DepartureDate >= model.MinDepartureDate.Value);

            if (model.MaxDepartureDate.HasValue)
                query = query.Where(t => t.DepartureDate <= model.MaxDepartureDate.Value);

            if (model.MinCapacity.HasValue)
                query = query.Where(t => t.CapacityKg >= model.MinCapacity.Value);

            if (!string.IsNullOrEmpty(model.Status))
                query = query.Where(t => t.Status == model.Status);

            // Apply sorting
            switch (model.SortBy.ToLower())
            {
                case "departuredate":
                    query = model.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(t => t.DepartureDate)
                        : query.OrderBy(t => t.DepartureDate);
                    break;
                case "capacity":
                    query = model.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(t => t.CapacityKg)
                        : query.OrderBy(t => t.CapacityKg);
                    break;
                default:
                    query = query.OrderBy(t => t.DepartureDate);
                    break;
            }

            // Apply pagination
            var skip = (model.Page - 1) * model.PageSize;
            var trips = await query
                .Skip(skip)
                .Take(model.PageSize)
                .ToListAsync();

            var result = new List<TripSummaryModel>();
            foreach (var trip in trips)
            {
                var usedCapacity = await CalculateUsedCapacityAsync(trip.Id.ToString());
                var availableCapacity = trip.CapacityKg - usedCapacity;

                // Calculate traveler rating (average of all ratings received as traveler)
                var travelerRating = await _context.Ratings
                    .Where(r => r.ToUserId == trip.TravelerId && r.RoleContext == "BuyerRatesTraveler")
                    .AverageAsync(r => (decimal?)r.Score) ?? 0;

                result.Add(new TripSummaryModel
                {
                    Id = trip.Id.ToString(),
                    TravelerId = trip.TravelerId,
                    TravelerName = $"{trip.Traveler.FirstName} {trip.Traveler.LastName}",
                    TravelerAvatarUrl = _urlHelper.GetFullUrl(trip.Traveler.AvatarUrl),
                    TravelerRating = travelerRating,
                    FromCountry = trip.FromCountry,
                    FromCity = trip.FromCity,
                    ToCountry = trip.ToCountry,
                    ToCity = trip.ToCity,
                    DepartureDate = trip.DepartureDate,
                    ReturnDate = trip.ReturnDate,
                    CapacityKg = trip.CapacityKg,
                    UsedCapacityKg = usedCapacity,
                    AvailableCapacityKg = availableCapacity,
                    Status = trip.Status,
                    CreatedAt = trip.CreatedAt,
                    OfferCount = trip.Offers.Count,
                    MatchCount = trip.Matches.Count
                });
            }

            return result;
        }

        public async Task<IEnumerable<TripSummaryModel>> GetAvailableTripsAsync(string? fromCountry, string? toCountry, DateTime? departureDate)
        {
            // Start with all non-deleted, open trips
            var query = _context.TravelerTrips
                .Include(t => t.Traveler)
                .Where(t => !t.IsDeleted && t.Status == "Open");

            // Apply optional filters
            if (!string.IsNullOrEmpty(fromCountry))
                query = query.Where(t => t.FromCountry == fromCountry);

            if (!string.IsNullOrEmpty(toCountry))
                query = query.Where(t => t.ToCountry == toCountry);

            if (departureDate.HasValue)
                query = query.Where(t => t.DepartureDate.Date == departureDate.Value.Date);

            var trips = await query
                .OrderBy(t => t.DepartureDate)
                .ToListAsync();

            var result = new List<TripSummaryModel>();
            foreach (var trip in trips)
            {
                var usedCapacity = await CalculateUsedCapacityAsync(trip.Id.ToString());
                var availableCapacity = trip.CapacityKg - usedCapacity;

                // Calculate traveler rating (average of all ratings received as traveler)
                var travelerRating = await _context.Ratings
                    .Where(r => r.ToUserId == trip.TravelerId && r.RoleContext == "BuyerRatesTraveler")
                    .AverageAsync(r => (decimal?)r.Score) ?? 0;

                result.Add(new TripSummaryModel
                {
                    Id = trip.Id.ToString(),
                    TravelerId = trip.TravelerId,
                    TravelerName = $"{trip.Traveler.FirstName} {trip.Traveler.LastName}",
                    TravelerAvatarUrl = _urlHelper.GetFullUrl(trip.Traveler.AvatarUrl),
                    TravelerRating = travelerRating,
                    FromCountry = trip.FromCountry,
                    FromCity = trip.FromCity,
                    ToCountry = trip.ToCountry,
                    ToCity = trip.ToCity,
                    DepartureDate = trip.DepartureDate,
                    ReturnDate = trip.ReturnDate,
                    CapacityKg = trip.CapacityKg,
                    UsedCapacityKg = usedCapacity,
                    AvailableCapacityKg = availableCapacity,
                    Status = trip.Status,
                    CreatedAt = trip.CreatedAt,
                    OfferCount = trip.Offers.Count,
                    MatchCount = trip.Matches.Count
                });
            }

            return result;
        }

        public async Task<string> UpdateTripCapacityAsync(string tripId, string userId, UpdateCapacityModel model)
        {
            // Check if user is a traveler
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsTravelerEnabled)
                return "You must be a traveler to update trip capacity. Please enable traveler mode in your profile.";

            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                return "Trip not found";

            if (trip.Status != "Open")
                return "Cannot update capacity for trip that is not in Open status";

            trip.CapacityKg = model.CapacityKg;
            trip.MaxPackageWeightKg = model.MaxPackageWeightKg;
            trip.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<CapacityModel> GetTripCapacityAsync(string tripId, string userId)
        {
            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                throw new ArgumentException("Trip not found");

            var usedCapacity = await CalculateUsedCapacityAsync(tripId);
            var availableCapacity = trip.CapacityKg - usedCapacity;

            // Get packages for this trip
            var packages = await _context.Packages
                .Where(p => p.Request.Matches.Any(m => m.TravelerId == userId && m.Status != "Cancelled"))
                .Select(p => new PackageCapacityModel
                {
                    PackageId = p.Id.ToString(),
                    PackageTitle = p.Title,
                    WeightKg = p.WeightKg ?? 0,
                    LengthCm = p.LengthCm ?? 0,
                    WidthCm = p.WidthCm ?? 0,
                    HeightCm = p.HeightCm ?? 0,
                    Status = "Active" // This would need to be determined based on match status
                })
                .ToListAsync();

            return new CapacityModel
            {
                TotalCapacityKg = trip.CapacityKg,
                UsedCapacityKg = usedCapacity,
                AvailableCapacityKg = availableCapacity,
                MaxPackageWeightKg = trip.MaxPackageWeightKg,
                Packages = packages
            };
        }

        public async Task<TripAnalyticsModel> GetTripAnalyticsAsync(string tripId, string userId)
        {
            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                throw new ArgumentException("Trip not found");

            var offers = await _context.Offers
                .Where(o => o.TravelerTripId.ToString() == tripId)
                .ToListAsync();

            var matches = await _context.Matches
                .Where(m => m.TravelerId == userId)
                .ToListAsync();

            var totalEarnings = await _context.Payouts
                .Where(p => p.TravelerId == userId && p.Status == "Completed")
                .SumAsync(p => p.Amount);

            var usedCapacity = await CalculateUsedCapacityAsync(tripId);
            var capacityUtilization = trip.CapacityKg > 0 ? (usedCapacity / trip.CapacityKg) * 100 : 0;

            return new TripAnalyticsModel
            {
                TotalOffers = offers.Count(),
                AcceptedOffers = offers.Count(o => o.Status == OfferStatus.Accepted),
                RejectedOffers = offers.Count(o => o.Status == OfferStatus.Rejected),
                PendingOffers = offers.Count(o => o.Status == OfferStatus.Pending),
                TotalEarnings = totalEarnings,
                AverageOfferPrice = offers.Any() ? offers.Average(o => o.Price) : 0,
                CapacityUtilization = capacityUtilization,
                TotalPackages = matches.Count,
                DeliveredPackages = matches.Count(m => m.Status == "Delivered"),
                InTransitPackages = matches.Count(m => m.Status == "InTransit")
            };
        }

        public async Task<IEnumerable<TripEarningsModel>> GetTripEarningsAsync(string userId, int? year = null, int? month = null)
        {
            var query = _context.Payouts
                .Where(p => p.TravelerId == userId && p.Status == "Completed");

            if (year.HasValue)
                query = query.Where(p => p.CreatedAt.Year == year.Value);

            if (month.HasValue)
                query = query.Where(p => p.CreatedAt.Month == month.Value);

            var earnings = await query
                .GroupBy(p => new { p.CreatedAt.Year, p.CreatedAt.Month })
                .Select(g => new TripEarningsModel
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM"),
                    Earnings = g.Sum(p => p.Amount),
                    TripCount = g.Count(),
                    PackageCount = g.Count()
                })
                .OrderByDescending(e => e.Year)
                .ThenByDescending(e => e.Month)
                .ToListAsync();

            return earnings;
        }

        public async Task<IEnumerable<RequestSummaryModel>> GetRecommendedRequestsForTripAsync(string tripId, string userId)
        {
            var trip = await _context.TravelerTrips
                .FirstOrDefaultAsync(t => t.Id.ToString() == tripId && t.TravelerId == userId);

            if (trip == null)
                throw new ArgumentException("Trip not found");

            var requests = await _context.BuyerRequests
                .Include(r => r.Buyer)
                .Where(r => !r.IsDeleted && r.Status == RequestStatus.Open)
                .Where(r => r.FromCountry == trip.FromCountry && r.ToCountry == trip.ToCountry)
                .Where(r => r.TargetArrivalDate == null || r.TargetArrivalDate >= trip.DepartureDate)
                .OrderByDescending(r => r.CreatedAt)
                .Take(20)
                .ToListAsync();

            var result = new List<RequestSummaryModel>();
            foreach (var r in requests)
            {
                // Calculate buyer rating (average of all ratings received as buyer)
                var buyerRating = await _context.Ratings
                    .Where(rating => rating.ToUserId == r.BuyerId && rating.RoleContext == "TravelerRatesBuyer")
                    .AverageAsync(rating => (decimal?)rating.Score) ?? 0;

                result.Add(new RequestSummaryModel
                {
                    Id = r.Id.ToString(),
                    BuyerId = r.BuyerId,
                    BuyerName = $"{r.Buyer.FirstName} {r.Buyer.LastName}",
                    BuyerAvatarUrl = _urlHelper.GetFullUrl(r.Buyer.AvatarUrl),
                    BuyerRating = buyerRating,
                    Title = r.Title,
                    Category = r.Category,
                    ItemValue = r.ItemValue,
                    ImageUrl = _urlHelper.GetFullUrl(r.ImageUrl),
                    FromCountry = r.FromCountry,
                    ToCountry = r.ToCountry,
                    TargetArrivalDate = r.TargetArrivalDate,
                    BudgetMax = r.BudgetMax,
                    Urgency = r.Urgency,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    OfferCount = r.Offers.Count,
                    HasMatch = r.Matches.Any()
                });
            }

            return result;
        }

        private async Task<decimal> CalculateUsedCapacityAsync(string tripId)
        {
            var usedCapacity = await _context.Packages
                .Where(p => p.Request.Matches.Any(m => m.TravelerId == _context.TravelerTrips
                    .Where(t => t.Id.ToString() == tripId)
                    .Select(t => t.TravelerId)
                    .FirstOrDefault() && m.Status != "Cancelled"))
                .SumAsync(p => p.WeightKg);

            return usedCapacity ?? 0;
        }
    }
}
