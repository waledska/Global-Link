using globalLink.vModels;

namespace globalLink.Services
{
    public interface IPaymentService
    {
        // Card Management
        Task<string> AddCardAsync(string userId, AddCardModel model);
        Task<IEnumerable<CardModel>> GetUserCardsAsync(string userId);
        Task<string> UpdateCardAsync(string cardId, string userId, UpdateCardModel model);
        Task<string> DeleteCardAsync(string cardId, string userId);
        
        // Payment Flow - Simplified to ONE endpoint
        Task<string> ProcessPaymentAsync(string matchId, string userId, ProcessPaymentModel model);
        Task<IEnumerable<PaymentTransactionModel>> GetUserPaymentsAsync(string userId);
        Task<string> ReleasePaymentToTravelerAsync(string matchId, string userId);
    }
}
