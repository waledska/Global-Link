using globalLink.vModels;
using globalLink.DataAndContext.ModelsForProject;

namespace globalLink.Services
{
    public interface IOfferService
    {
        // Offer Management
        Task<string> CreateOfferAsync(string travelerId, string requestId, CreateOfferModel model);             // Traveler offers on buyer request
        Task<string> CreateBuyerOfferAsync(string buyerId, string travelerTripId, CreateBuyerOfferModel model);      // NEW: Buyer offers on traveler trip
        Task<OfferDetailsModel> GetOfferDetailsAsync(string offerId, string userId);
        Task<IEnumerable<OfferSummaryModel>> GetUserOffersAsync(string userId, OfferStatus? status = null);
        Task<IEnumerable<OfferSummaryModel>> GetRequestOffersAsync(string requestId, string userId);
        Task<IEnumerable<OfferSummaryModel>> GetTripOffersAsync(string tripId, string userId);   // NEW: Get offers on a trip
        Task<string> UpdateOfferAsync(string offerId, string userId, UpdateOfferModel model);
        Task<string> DeleteOfferAsync(string offerId, string userId);
        
        // Offer Status Management
        Task<AcceptOfferResult> AcceptOfferAsync(string offerId, string userId);
        Task<string> RejectOfferAsync(string offerId, string userId);
        Task<string> WithdrawOfferAsync(string offerId, string userId);
        
        // Counter Offers
        Task<string> CreateCounterOfferAsync(string offerId, string userId, CreateCounterOfferModel model);
        Task<IEnumerable<CounterOfferModel>> GetCounterOffersAsync(string offerId, string userId);
        Task<string> AcceptCounterOfferAsync(string counterOfferId, string userId);
        Task<string> RejectCounterOfferAsync(string counterOfferId, string userId);
        
        // Offer Analytics
        Task<OfferAnalyticsModel> GetOfferAnalyticsAsync(string offerId, string userId);
        Task<IEnumerable<OfferSummaryModel>> GetRecommendedOffersAsync(string travelerId);
        
        // Offer Negotiation
        Task<string> SendOfferMessageAsync(string offerId, string userId, SendMessageModel model);
        Task<IEnumerable<OfferMessageModel>> GetOfferMessagesAsync(string offerId, string userId);
    }
}
