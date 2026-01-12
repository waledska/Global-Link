using System.ComponentModel.DataAnnotations;

namespace globalLink.vModels
{
    // Model for processing payment - Combined (creates escrow + pays in one step)
    public class ProcessPaymentModel
    {
        [Required]
        public decimal AgreedPrice { get; set; }
        
        [Required]
        public string PaymentMethodId { get; set; } = default!;
        
        public string? Notes { get; set; }
    }

    // Card/Visa Payment Method Models
    public class AddCardModel
    {
        [Required]
        [StringLength(16, MinimumLength = 16, ErrorMessage = "Card number must be 16 digits")]
        public string CardNumber { get; set; } = default!;
        
        [Required]
        public string CardHolderName { get; set; } = default!;
        
        [Required]
        [RegularExpression(@"^(0[1-9]|1[0-2])$", ErrorMessage = "Month must be MM format (01-12)")]
        public string ExpirationMonth { get; set; } = default!;
        
        [Required]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Year must be YYYY format")]
        public string ExpirationYear { get; set; } = default!;
        
        [Required]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "CVV must be 3 digits")]
        public string Cvv { get; set; } = default!;
        
        public bool IsDefault { get; set; } = false;
    }

    public class UpdateCardModel
    {
        public string? CardHolderName { get; set; }
        
        [RegularExpression(@"^(0[1-9]|1[0-2])$")]
        public string? ExpirationMonth { get; set; }
        
        [RegularExpression(@"^\d{4}$")]
        public string? ExpirationYear { get; set; }
        
        [StringLength(3, MinimumLength = 3)]
        public string? Cvv { get; set; }
        
        public bool? IsDefault { get; set; }
    }

    public class CardModel
    {
        public string Id { get; set; } = default!;
        public string LastFourDigits { get; set; } = default!;
        public string CardHolderName { get; set; } = default!;
        public string ExpirationMonth { get; set; } = default!;
        public string ExpirationYear { get; set; } = default!;
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Transaction Models
    public class PaymentTransactionModel
    {
        public string Id { get; set; } = default!;
        public string MatchId { get; set; } = default!;
        public decimal Amount { get; set; }
        public string Status { get; set; } = default!;
        public string? PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    public class EscrowTransactionDetailsModel
    {
        public string Id { get; set; } = default!;
        public string MatchId { get; set; } = default!;
        public string BuyerId { get; set; } = default!;
        public string BuyerName { get; set; } = default!;
        public string TravelerId { get; set; } = default!;
        public string TravelerName { get; set; } = default!;
        public decimal AgreedPrice { get; set; }
        public decimal PlatformFee { get; set; }
        public decimal TravelerAmount { get; set; }
        public string Status { get; set; } = default!;
        public string? PaymentMethodLastFour { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
    }
}
