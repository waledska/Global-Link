using globalLink.vModels;

namespace globalLink.Services
{
    public interface IAIIntegrationService
    {
        // AI functions for traveler registration (only 3 functions needed)
        Task<IdentityCardValidationResult> ValidateIdentityCardAsync(string identityCardImageUrl, string country = "Egypt");
        Task<FaceMatchResult> VerifyFaceMatchAsync(string userPhotoUrl, string identityCardImageUrl);
        Task<DocumentDataExtractionResult> ExtractDataFromIdentityCardAsync(string identityCardImageUrl);
    }
}