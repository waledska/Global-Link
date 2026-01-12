namespace globalLink.vModels
{
    public class CreateRatingModel
    {
        public string RoleContext { get; set; } = default!; // "Buyer" or "Traveler"
        public int Rating { get; set; } // 1-5 stars
        public string? Comment { get; set; }
        public string? RequestId { get; set; }
    }

    public class UpdateRatingModel
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }

    public class RatingDetailsModel
    {
        public string Id { get; set; } = default!;
        public string FromUserId { get; set; } = default!;
        public string FromUserName { get; set; } = default!;
        public string ToUserId { get; set; } = default!;
        public string ToUserName { get; set; } = default!;
        public string RoleContext { get; set; } = default!;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public string? RequestId { get; set; }
        public string? RequestTitle { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class RatingModel
    {
        public string Id { get; set; } = default!;
        public string FromUserId { get; set; } = default!;
        public string FromUserName { get; set; } = default!;
        public string RoleContext { get; set; } = default!;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public string? RequestTitle { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class RatingAnalyticsModel
    {
        public decimal AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public int BuyerRatings { get; set; }
        public int TravelerRatings { get; set; }
        public int FiveStarRatings { get; set; }
        public int FourStarRatings { get; set; }
        public int ThreeStarRatings { get; set; }
        public int TwoStarRatings { get; set; }
        public int OneStarRatings { get; set; }
        public decimal BuyerAverageRating { get; set; }
        public decimal TravelerAverageRating { get; set; }
        public DateTime? LastRatingAt { get; set; }
        public decimal RatingTrend { get; set; } // Percentage change from previous period
    }

    public class RatingSummaryModel
    {
        public decimal AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public int FiveStarCount { get; set; }
        public int FourStarCount { get; set; }
        public int ThreeStarCount { get; set; }
        public int TwoStarCount { get; set; }
        public int OneStarCount { get; set; }
        public decimal FiveStarPercentage { get; set; }
        public decimal FourStarPercentage { get; set; }
        public decimal ThreeStarPercentage { get; set; }
        public decimal TwoStarPercentage { get; set; }
        public decimal OneStarPercentage { get; set; }
    }

    public class RatingDistributionModel
    {
        public int StarCount { get; set; }
        public int RatingCount { get; set; }
        public decimal Percentage { get; set; }
    }

    public class RatingRequestModel
    {
        public string ToUserId { get; set; } = default!;
        public string RequestId { get; set; } = default!;
        public string RoleContext { get; set; } = default!;
    }
}
