
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.Services
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(ApplicationUser user);
    }
}