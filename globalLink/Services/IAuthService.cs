using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;

namespace globalLink.Services
{
    public interface IAuthService
    {
        // Core authentication methods
        string getUserId();
        Task<AuthResultModel> LoginAsync(LoginModel model);
        Task<string> LogoutAsync();
        
        // Registration methods
        Task<OtpResultModel> SendOtpForRegistrationAsync(SendOtpModel model);
        Task<AuthResultModel> RegisterBuyerAsync(RegisterBuyerModel model);
        Task<AuthResultModel> RegisterTravelerAsync(RegisterTravelerModel model);
        
        // Password reset methods
        Task<OtpResultModel> SendOtpForPasswordResetAsync(SendOtpModel model);
        Task<string> ResetPasswordAsync(ResetPasswordModel model);
        
        // Mode switching methods removed - handled by UserProfileService
        
        // Role management methods
        Task<string> AddRoleAdminToUserAsync(string userEmail);
        Task<string> RemoveRoleAdminFromUserAsync(string userEmail);
        Task<IList<string>> GetUserRolesAsync(string userEmail);
        
        // Address management methods (delegated to UserProfileService)
        
        // Token management methods
        void BlacklistToken(string token);
        bool IsTokenBlacklisted(string token);
        
    }
}
