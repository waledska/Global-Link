using globalLink.DataAndContext.ModelsForIdentity;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;

namespace globalLink.Services
{
    public interface IUserProfileService
    {
        // Profile Management
        Task<UserProfileModel> GetUserProfileAsync(string userId);
        Task<string> UpdateUserProfileAsync(string userId, UpdateUserProfileModel model);
        Task<string> UpdateUserAvatarAsync(string userId, IFormFile avatar);

        // Mode Switching (Buyer/Traveler)
        Task<string> SwitchToBuyerModeAsync(string userId);
        Task<string> SwitchToTravelerModeAsync(string userId, SwitchToTravelerModel model);
        Task<string> GetCurrentModeAsync(string userId);

        // Address Management
        Task<string> AddUserAddressAsync(string userId, AddAddressModel model);
        Task<IEnumerable<UserAddressModel>> GetUserAddressesAsync(string userId);
        Task<string> UpdateUserAddressAsync(string userId, Guid addressId, UpdateAddressModel model);
        Task<string> DeleteUserAddressAsync(string userId, Guid addressId);
        Task<string> SetDefaultAddressAsync(string userId, Guid addressId);

        // Language Management
        Task<string> AddUserLanguageAsync(string userId, AddLanguageModel model);
        Task<IEnumerable<UserLanguageModel>> GetUserLanguagesAsync(string userId);
        Task<string> UpdateUserLanguageAsync(string userId, Guid languageId, UpdateLanguageModel model);
        Task<string> DeleteUserLanguageAsync(string userId, Guid languageId);

        // Identity Document Management
        Task<string> AddIdentityDocumentAsync(string userId, AddIdentityDocModel model);
        Task<IEnumerable<UserIdentityDocModel>> GetUserIdentityDocsAsync(string userId);
        Task<string> UpdateIdentityDocumentAsync(string userId, Guid docId, UpdateIdentityDocModel model);
        Task<string> DeleteIdentityDocumentAsync(string userId, Guid docId);

        // User Statistics
        Task<UserStatsModel> GetUserStatsAsync(string userId);
        Task<IEnumerable<UserRatingModel>> GetUserRatingsAsync(string userId);
    }
}
