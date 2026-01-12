using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;

namespace globalLink.Services
{
    public interface IBuyerRequestService
    {
        // Request CRUD Operations
        Task<string> CreateRequestAsync(string buyerId, CreateRequestModel model);
        Task<RequestDetailsModel> GetRequestDetailsAsync(string requestId, string userId);
        Task<IEnumerable<RequestSummaryModel>> GetUserRequestsAsync(string userId, RequestStatus? status = null);
        Task<string> UpdateRequestAsync(string requestId, string userId, UpdateRequestModel model);
        Task<string> DeleteRequestAsync(string requestId, string userId);
        
        // Request Status Management
        Task<string> CancelRequestAsync(string requestId, string userId);
        Task<string> CompleteRequestAsync(string requestId, string userId);
        
        // Request Search and Filtering
        Task<IEnumerable<RequestSummaryModel>> SearchRequestsAsync(SearchRequestsModel model);
        Task<IEnumerable<RequestSummaryModel>> GetRecommendedRequestsAsync(string travelerId);
        Task<IEnumerable<RequestSummaryModel>> GetAllRequestsAsync();
        
        // Request Attachments
        Task<string> AddRequestAttachmentAsync(string requestId, string userId, IFormFile file);
        Task<IEnumerable<AttachmentModel>> GetRequestAttachmentsAsync(string requestId, string userId);
        Task<string> DeleteRequestAttachmentAsync(string requestId, string attachmentId, string userId);
        
        // Request Packages (if using detailed package system)
        Task<string> AddRequestPackageAsync(string requestId, string userId, AddPackageModel model);
        Task<IEnumerable<PackageModel>> GetRequestPackagesAsync(string requestId, string userId);
        Task<string> UpdateRequestPackageAsync(string requestId, string packageId, string userId, UpdatePackageModel model);
        Task<string> DeleteRequestPackageAsync(string requestId, string packageId, string userId);
        
        // Request Analytics
        Task<RequestAnalyticsModel> GetRequestAnalyticsAsync(string requestId, string userId);
    }
}
