using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.EntityFrameworkCore;

namespace globalLink.Services
{
    public class RatingService : IRatingService
    {
        private readonly ApplicationDbContext _context;

        public RatingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateRatingAsync(string fromUserId, string toUserId, string requestId, CreateRatingModel model)
        {
            // Check if user can rate
            if (!await CanRateUserAsync(fromUserId, toUserId, requestId))
                return "Cannot rate this user for this request";

            // Check if already rated
            if (await HasRatedUserAsync(fromUserId, toUserId, requestId))
                return "You have already rated this user for this request";

            var rating = new Rating
            {
                FromUserId = fromUserId,
                ToUserId = toUserId,
                RequestId = string.IsNullOrEmpty(requestId) ? null : Guid.Parse(requestId),
                RoleContext = model.RoleContext,
                Score = model.Rating,
                Comment = model.Comment
            };

            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<RatingDetailsModel> GetRatingDetailsAsync(string ratingId, string userId)
        {
            var rating = await _context.Ratings
                .Include(r => r.FromUser)
                .Include(r => r.ToUser)
                .Include(r => r.Request)
                .FirstOrDefaultAsync(r => r.Id.ToString() == ratingId);

            if (rating == null)
                throw new ArgumentException("Rating not found");

            // Check if user has access to this rating
            if (rating.FromUserId != userId && rating.ToUserId != userId)
                throw new UnauthorizedAccessException("Access denied");

            return new RatingDetailsModel
            {
                Id = rating.Id.ToString(),
                FromUserId = rating.FromUserId,
                FromUserName = $"{rating.FromUser.FirstName} {rating.FromUser.LastName}",
                ToUserId = rating.ToUserId,
                ToUserName = $"{rating.ToUser.FirstName} {rating.ToUser.LastName}",
                RoleContext = rating.RoleContext,
                Rating = rating.Score,
                Comment = rating.Comment,
                RequestId = rating.RequestId?.ToString(),
                RequestTitle = rating.Request?.Title,
                CreatedAt = rating.CreatedAt,
                UpdatedAt = rating.UpdatedAt
            };
        }

        public async Task<IEnumerable<RatingModel>> GetUserRatingsAsync(string userId, string? roleContext = null)
        {
            var query = _context.Ratings
                .Where(r => r.ToUserId == userId);

            if (!string.IsNullOrEmpty(roleContext))
                query = query.Where(r => r.RoleContext == roleContext);

            return await query
                .Include(r => r.FromUser)
                .Include(r => r.Request)
                .Select(r => new RatingModel
                {
                    Id = r.Id.ToString(),
                    FromUserId = r.FromUserId,
                    FromUserName = $"{r.FromUser.FirstName} {r.FromUser.LastName}",
                    RoleContext = r.RoleContext,
                    Rating = r.Score,
                    Comment = r.Comment,
                    RequestTitle = r.Request.Title,
                    CreatedAt = r.CreatedAt
                })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<string> UpdateRatingAsync(string ratingId, string userId, UpdateRatingModel model)
        {
            var rating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.Id.ToString() == ratingId && r.FromUserId == userId);

            if (rating == null)
                return "Rating not found";

            rating.Score = model.Rating;
            rating.Comment = model.Comment;
            rating.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteRatingAsync(string ratingId, string userId)
        {
            var rating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.Id.ToString() == ratingId && r.FromUserId == userId);

            if (rating == null)
                return "Rating not found";

            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<RatingAnalyticsModel> GetUserRatingAnalyticsAsync(string userId)
        {
            var ratings = await _context.Ratings
                .Where(r => r.ToUserId == userId)
                .ToListAsync();

            var buyerRatings = ratings.Where(r => r.RoleContext == "Buyer").ToList();
            var travelerRatings = ratings.Where(r => r.RoleContext == "Traveler").ToList();

            var analytics = new RatingAnalyticsModel
            {
                AverageRating = ratings.Any() ? (decimal)ratings.Average(r => r.Score) : 0,
                TotalRatings = ratings.Count,
                BuyerRatings = buyerRatings.Count,
                TravelerRatings = travelerRatings.Count,
                FiveStarRatings = ratings.Count(r => r.Score == 5),
                FourStarRatings = ratings.Count(r => r.Score == 4),
                ThreeStarRatings = ratings.Count(r => r.Score == 3),
                TwoStarRatings = ratings.Count(r => r.Score == 2),
                OneStarRatings = ratings.Count(r => r.Score == 1),
                BuyerAverageRating = buyerRatings.Any() ? (decimal)buyerRatings.Average(r => r.Score) : 0,
                TravelerAverageRating = travelerRatings.Any() ? (decimal)travelerRatings.Average(r => r.Score) : 0,
                LastRatingAt = ratings.Any() ? ratings.Max(r => r.CreatedAt) : null,
                RatingTrend = 0 // This would need to be calculated based on previous period
            };

            return analytics;
        }

        public async Task<RatingSummaryModel> GetUserRatingSummaryAsync(string userId)
        {
            var ratings = await _context.Ratings
                .Where(r => r.ToUserId == userId)
                .ToListAsync();

            var totalRatings = ratings.Count;
            var fiveStarCount = ratings.Count(r => r.Score == 5);
            var fourStarCount = ratings.Count(r => r.Score == 4);
            var threeStarCount = ratings.Count(r => r.Score == 3);
            var twoStarCount = ratings.Count(r => r.Score == 2);
            var oneStarCount = ratings.Count(r => r.Score == 1);

            return new RatingSummaryModel
            {
                AverageRating = ratings.Any() ? (decimal)ratings.Average(r => r.Score) : 0,
                TotalRatings = totalRatings,
                FiveStarCount = fiveStarCount,
                FourStarCount = fourStarCount,
                ThreeStarCount = threeStarCount,
                TwoStarCount = twoStarCount,
                OneStarCount = oneStarCount,
                FiveStarPercentage = totalRatings > 0 ? (decimal)fiveStarCount / totalRatings * 100 : 0,
                FourStarPercentage = totalRatings > 0 ? (decimal)fourStarCount / totalRatings * 100 : 0,
                ThreeStarPercentage = totalRatings > 0 ? (decimal)threeStarCount / totalRatings * 100 : 0,
                TwoStarPercentage = totalRatings > 0 ? (decimal)twoStarCount / totalRatings * 100 : 0,
                OneStarPercentage = totalRatings > 0 ? (decimal)oneStarCount / totalRatings * 100 : 0
            };
        }

        public async Task<IEnumerable<RatingModel>> GetRecentRatingsAsync(string userId, int count = 10)
        {
            return await _context.Ratings
                .Where(r => r.ToUserId == userId)
                .Include(r => r.FromUser)
                .Include(r => r.Request)
                .Select(r => new RatingModel
                {
                    Id = r.Id.ToString(),
                    FromUserId = r.FromUserId,
                    FromUserName = $"{r.FromUser.FirstName} {r.FromUser.LastName}",
                    RoleContext = r.RoleContext,
                    Rating = r.Score,
                    Comment = r.Comment,
                    RequestTitle = r.Request.Title,
                    CreatedAt = r.CreatedAt
                })
                .OrderByDescending(r => r.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<bool> CanRateUserAsync(string fromUserId, string toUserId, string requestId)
        {
            // Check if there's a completed match between these users for this request
            var match = await _context.Matches
                .Include(m => m.Request)
                .FirstOrDefaultAsync(m => m.RequestId.ToString() == requestId && 
                                         m.Status == "Completed" &&
                                         ((m.TravelerId == fromUserId && m.Request.BuyerId == toUserId) ||
                                          (m.TravelerId == toUserId && m.Request.BuyerId == fromUserId)));

            return match != null;
        }

        public async Task<bool> HasRatedUserAsync(string fromUserId, string toUserId, string requestId)
        {
            return await _context.Ratings
                .AnyAsync(r => r.FromUserId == fromUserId && 
                              r.ToUserId == toUserId && 
                              r.RequestId.ToString() == requestId);
        }

        public async Task<decimal> GetUserAverageRatingAsync(string userId, string? roleContext = null)
        {
            var query = _context.Ratings
                .Where(r => r.ToUserId == userId);

            if (!string.IsNullOrEmpty(roleContext))
                query = query.Where(r => r.RoleContext == roleContext);

            var ratings = await query.ToListAsync();
            return ratings.Any() ? (decimal)ratings.Average(r => r.Score) : 0;
        }

        public async Task<int> GetUserRatingCountAsync(string userId, string? roleContext = null)
        {
            var query = _context.Ratings
                .Where(r => r.ToUserId == userId);

            if (!string.IsNullOrEmpty(roleContext))
                query = query.Where(r => r.RoleContext == roleContext);

            return await query.CountAsync();
        }

        public async Task<IEnumerable<RatingDistributionModel>> GetUserRatingDistributionAsync(string userId)
        {
            var ratings = await _context.Ratings
                .Where(r => r.ToUserId == userId)
                .ToListAsync();

            var totalRatings = ratings.Count;
            if (totalRatings == 0)
                return new List<RatingDistributionModel>();

            var distribution = new List<RatingDistributionModel>();
            for (int i = 1; i <= 5; i++)
            {
                var count = ratings.Count(r => r.Score == i);
                distribution.Add(new RatingDistributionModel
                {
                    StarCount = i,
                    RatingCount = count,
                    Percentage = (decimal)count / totalRatings * 100
                });
            }

            return distribution;
        }
    }
}
