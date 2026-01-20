using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace globalLink.Services
{
    public class BuyerRequestService : IBuyerRequestService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAttachmentService _attachmentService;
        private readonly IUrlHelperService _urlHelper;

        public BuyerRequestService(ApplicationDbContext context, IAttachmentService attachmentService, IUrlHelperService urlHelper)
        {
            _context = context;
            _attachmentService = attachmentService;
            _urlHelper = urlHelper;
        }

        public async Task<string> CreateRequestAsync(string buyerId, CreateRequestModel model)
        {
            string? imageUrl = null;

            // Handle image upload
            if (model.Image != null && model.Image.Length > 0)
            {
                var uploadResult = await _attachmentService.SaveAttachmentAsync(model.Image);
                if (uploadResult.StartsWith("error"))
                {
                    return $"Failed to upload image: {uploadResult}";
                }
                imageUrl = uploadResult;
            }

            var request = new BuyerRequest
            {
                BuyerId = buyerId,
                Title = model.Title,
                Description = model.Description ?? "",
                Category = model.Category ?? "",
                ItemValue = model.ItemValue ?? 0,
                FromCountry = model.FromCountry,
                FromCity = model.FromCity,
                ToCountry = model.ToCountry,
                ToCity = model.ToCity,
                TargetArrivalDate = model.TargetArrivalDate,
                BudgetMax = model.BudgetMax,
                Urgency = "Normal", // Default urgency
                Status = RequestStatus.Open,
                ImageUrl = imageUrl,
                EstimatedTotalWeightKg = model.EstimatedTotalWeightKg,
                IsFragile = model.IsFragile
            };

            _context.BuyerRequests.Add(request);
            await _context.SaveChangesAsync();

            return "";
        }

        public async Task<RequestDetailsModel> GetRequestDetailsAsync(string requestId, string userId)
        {
            var request = await _context.BuyerRequests
                .Include(r => r.Buyer)
                .Include(r => r.Attachments)
                .Include(r => r.Packages)
                .Include(r => r.Offers)
                    .ThenInclude(o => o.Traveler)
                .Include(r => r.Offers)
                    .ThenInclude(o => o.Counters)
                .Include(r => r.Matches)
                    .ThenInclude(m => m.Traveler)
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId);

            if (request == null)
                throw new ArgumentException("Request not found");

            // Check if user has access to this request
            if (request.BuyerId != userId && !await IsTravelerWithOfferAsync(requestId, userId))
                throw new UnauthorizedAccessException("Access denied");

            var offers = request.Offers.Select(o => new OfferSummaryModel
            {
                Id = o.Id.ToString(),
                TravelerId = o.TravelerId,
                TravelerName = $"{o.Traveler.FirstName} {o.Traveler.LastName}",
                Price = o.Price,
                Message = o.Message,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                CounterOfferCount = o.Counters.Count
            }).ToList();

            var match = request.Matches.FirstOrDefault();
            var matchModel = match != null ? new MatchModel
            {
                Id = match.Id.ToString(),
                TravelerId = match.TravelerId,
                TravelerName = $"{match.Traveler.FirstName} {match.Traveler.LastName}",
                OfferId = match.OfferId.ToString(),
                Status = match.Status,
                CreatedAt = match.CreatedAt,
                ReceiveOtpVerifiedAtUtc = match.ReceiveOtpVerifiedAtUtc
            } : null;

            // Build photos array - combines main ImageUrl and image attachments
            var photos = new List<ItemPhotoModel>();
            
            // Add main image if exists
            if (!string.IsNullOrEmpty(request.ImageUrl))
            {
                photos.Add(new ItemPhotoModel
                {
                    Id = "main",
                    FileName = "Main Image",
                    FileUrl = _urlHelper.GetFullUrl(request.ImageUrl),
                    FileType = "image"
                });
            }
            
            // Add image attachments (filter for images only)
            var imageAttachments = request.Attachments
                .Where(a => a.FileType != null && 
                           (a.FileType.StartsWith("image/", StringComparison.OrdinalIgnoreCase) ||
                            a.FileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            a.FileName.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                            a.FileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            a.FileName.EndsWith(".gif", StringComparison.OrdinalIgnoreCase)))
                .Select(a => new ItemPhotoModel
                {
                    Id = a.Id.ToString(),
                    FileName = a.FileName,
                    FileUrl = _urlHelper.GetFullUrl(a.Url),
                    FileType = a.FileType ?? "image"
                })
                .ToList();
            
            photos.AddRange(imageAttachments);

            return new RequestDetailsModel
            {
                Id = request.Id.ToString(),
                BuyerId = request.BuyerId,
                BuyerName = $"{request.Buyer.FirstName} {request.Buyer.LastName}",
                Title = request.Title,
                Description = request.Description,
                Category = request.Category,
                ItemValue = request.ItemValue,
                FromCountry = request.FromCountry,
                FromCity = request.FromCity,
                ToCountry = request.ToCountry,
                ToCity = request.ToCity,
                TargetArrivalDate = request.TargetArrivalDate,
                BudgetMax = request.BudgetMax,
                Urgency = request.Urgency,
                Status = request.Status,
                ImageUrl = _urlHelper.GetFullUrl(request.ImageUrl),
                CreatedAt = request.CreatedAt,
                UpdatedAt = request.UpdatedAt,
                TotalPackages = request.TotalPackages,
                EstimatedTotalWeightKg = request.EstimatedTotalWeightKg,
                IsFragile = request.IsFragile,
                BatteryType = request.BatteryType,
                Attachments = request.Attachments.Select(a => new AttachmentModel
                {
                    Id = a.Id.ToString(),
                    FileName = a.FileName,
                    FileUrl = _urlHelper.GetFullUrl(a.Url),
                    FileType = a.FileType,
                    FileSize = long.Parse(a.FileSize ?? "0"),
                    UploadedAt = a.CreatedAt
                }).ToList(),
                Packages = request.Packages.Select(p => new PackageModel
                {
                    Id = p.Id.ToString(),
                    Title = p.Title,
                    Description = p.Description,
                    Quantity = p.Quantity,
                    WeightKg = p.WeightKg ?? 0,
                    LengthCm = p.LengthCm ?? 0,
                    WidthCm = p.WidthCm ?? 0,
                    HeightCm = p.HeightCm ?? 0,
                    DeclaredValue = p.DeclaredValue ?? 0,
                    Category = p.Category,
                    BatteryType = p.BatteryType
                }).ToList(),
                Offers = offers,
                Match = matchModel,
                Photos = photos
            };
        }

        public async Task<IEnumerable<RequestSummaryModel>> GetUserRequestsAsync(string userId, RequestStatus? status = null)
        {
            var query = _context.BuyerRequests
                .Include(r => r.Buyer)
                .Where(r => r.BuyerId == userId && !r.IsDeleted);

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            var requests = await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var result = new List<RequestSummaryModel>();
            foreach (var r in requests)
            {
                // Calculate buyer rating (average of all ratings received as buyer)
                var buyerRating = await _context.Ratings
                    .Where(rating => rating.ToUserId == r.BuyerId && rating.RoleContext == "TravelerRatesBuyer")
                    .AverageAsync(rating => (decimal?)rating.Score) ?? 0;

                result.Add(new RequestSummaryModel
                {
                    Id = r.Id.ToString(),
                    BuyerId = r.BuyerId,
                    BuyerName = $"{r.Buyer.FirstName} {r.Buyer.LastName}",
                    BuyerAvatarUrl = _urlHelper.GetFullUrl(r.Buyer.AvatarUrl),
                    BuyerRating = buyerRating,
                    Title = r.Title,
                    Category = r.Category,
                    ItemValue = r.ItemValue,
                    ImageUrl = _urlHelper.GetFullUrl(r.ImageUrl),
                    FromCountry = r.FromCountry,
                    FromCity = r.FromCity,
                    ToCountry = r.ToCountry,
                    ToCity = r.ToCity,
                    Description = r.Description,
                    TargetArrivalDate = r.TargetArrivalDate,
                    BudgetMax = r.BudgetMax,
                    Urgency = r.Urgency,
                    TotalPackages = r.TotalPackages,
                    EstimatedTotalWeightKg = r.EstimatedTotalWeightKg,
                    IsFragile = r.IsFragile,
                    BatteryType = r.BatteryType,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    OfferCount = r.Offers.Count,
                    HasMatch = r.Matches.Any()
                });
            }

            return result;
        }

        public async Task<IEnumerable<RequestSummaryModel>> GetAllRequestsAsync()
        {
            var requests = await _context.BuyerRequests
                .Include(r => r.Buyer)
                .Where(r => !r.IsDeleted && r.Status == RequestStatus.Open)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var result = new List<RequestSummaryModel>();
            foreach (var r in requests)
            {
                // Calculate buyer rating (average of all ratings received as buyer)
                var buyerRating = await _context.Ratings
                    .Where(rating => rating.ToUserId == r.BuyerId && rating.RoleContext == "TravelerRatesBuyer")
                    .AverageAsync(rating => (decimal?)rating.Score) ?? 0;

                result.Add(new RequestSummaryModel
                {
                    Id = r.Id.ToString(),
                    BuyerId = r.BuyerId,
                    BuyerName = $"{r.Buyer.FirstName} {r.Buyer.LastName}",
                    BuyerAvatarUrl = _urlHelper.GetFullUrl(r.Buyer.AvatarUrl),
                    BuyerRating = buyerRating,
                    Title = r.Title,
                    Category = r.Category,
                    ItemValue = r.ItemValue,
                    ImageUrl = _urlHelper.GetFullUrl(r.ImageUrl),
                    FromCountry = r.FromCountry,
                    FromCity = r.FromCity,
                    ToCountry = r.ToCountry,
                    ToCity = r.ToCity,
                    Description = r.Description,
                    TargetArrivalDate = r.TargetArrivalDate,
                    BudgetMax = r.BudgetMax,
                    Urgency = r.Urgency,
                    TotalPackages = r.TotalPackages,
                    EstimatedTotalWeightKg = r.EstimatedTotalWeightKg,
                    IsFragile = r.IsFragile,
                    BatteryType = r.BatteryType,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    OfferCount = r.Offers.Count,
                    HasMatch = r.Matches.Any()
                });
            }

            return result;
        }

        public async Task<string> UpdateRequestAsync(string requestId, string userId, UpdateRequestModel model)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            if (request.Status != RequestStatus.Open)
                return "Cannot update request that is not in Open status";

            // Handle image upload
            if (model.Image != null && model.Image.Length > 0)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(request.ImageUrl))
                {
                    await _attachmentService.DeleteAttachmentAsync(request.ImageUrl);
                }

                // Upload new image
                var uploadResult = await _attachmentService.SaveAttachmentAsync(model.Image);
                if (uploadResult.StartsWith("error"))
                {
                    return $"Failed to upload image: {uploadResult}";
                }
                request.ImageUrl = uploadResult;
            }

            // Required fields
            request.Title = model.Title;
            request.FromCountry = model.FromCountry;
            request.FromCity = model.FromCity;
            request.ToCountry = model.ToCountry;
            request.ToCity = model.ToCity;
            
            // Optional fields - use null-coalescing to provide defaults
            request.Description = model.Description ?? "";
            request.Category = model.Category ?? "";
            request.ItemValue = model.ItemValue ?? 0;
            request.Urgency = model.Urgency ?? "Normal";
            
            // Other optional fields
            request.TargetArrivalDate = model.TargetArrivalDate;
            request.BudgetMax = model.BudgetMax;
            request.TotalPackages = model.TotalPackages;
            request.EstimatedTotalWeightKg = model.EstimatedTotalWeightKg;
            request.IsFragile = model.IsFragile;
            request.BatteryType = model.BatteryType;
            request.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteRequestAsync(string requestId, string userId)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            if (request.Status != RequestStatus.Open)
                return "Cannot delete request that is not in Open status";

            // Delete request image if exists
            if (!string.IsNullOrEmpty(request.ImageUrl))
            {
                await _attachmentService.DeleteAttachmentAsync(request.ImageUrl);
            }

            request.IsDeleted = true;
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> CancelRequestAsync(string requestId, string userId)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            if (request.Status == RequestStatus.Cancelled)
                return "Request is already cancelled";

            if (request.Status == RequestStatus.Completed)
                return "Cannot cancel completed request";

            request.Status = RequestStatus.Cancelled;
            request.UpdatedAt = DateTime.UtcNow;

            // Cancel any active matches
            var matches = await _context.Matches
                .Where(m => m.RequestId.ToString() == requestId && m.Status != "Cancelled")
                .ToListAsync();

            foreach (var match in matches)
            {
                match.Status = "Cancelled";
            }

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> CompleteRequestAsync(string requestId, string userId)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            if (request.Status != RequestStatus.InProgress)
                return "Request must be in progress to complete";

            request.Status = RequestStatus.Completed;
            request.UpdatedAt = DateTime.UtcNow;

            // Complete any delivered matches (buyer confirming receipt)
            var matches = await _context.Matches
                .Where(m => m.RequestId.ToString() == requestId && m.Status == "Delivered")
                .ToListAsync();

            foreach (var match in matches)
            {
                match.Status = "Completed";
                match.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<RequestSummaryModel>> SearchRequestsAsync(SearchRequestsModel model)
        {
            var query = _context.BuyerRequests
                .Include(r => r.Buyer)
                .Where(r => !r.IsDeleted && r.Status == RequestStatus.Open);

            if (!string.IsNullOrEmpty(model.FromCountry))
                query = query.Where(r => r.FromCountry == model.FromCountry);

            if (!string.IsNullOrEmpty(model.ToCountry))
                query = query.Where(r => r.ToCountry == model.ToCountry);

            if (!string.IsNullOrEmpty(model.Category))
                query = query.Where(r => r.Category == model.Category);

            if (model.MinBudget.HasValue)
                query = query.Where(r => r.BudgetMax >= model.MinBudget.Value);

            if (model.MaxBudget.HasValue)
                query = query.Where(r => r.BudgetMax <= model.MaxBudget.Value);

            if (!string.IsNullOrEmpty(model.Urgency))
                query = query.Where(r => r.Urgency == model.Urgency);

            if (model.MinDate.HasValue)
                query = query.Where(r => r.TargetArrivalDate >= model.MinDate.Value);

            if (model.MaxDate.HasValue)
                query = query.Where(r => r.TargetArrivalDate <= model.MaxDate.Value);

            // Apply sorting
            switch (model.SortBy.ToLower())
            {
                case "createdat":
                    query = model.SortOrder.ToLower() == "desc" 
                        ? query.OrderByDescending(r => r.CreatedAt)
                        : query.OrderBy(r => r.CreatedAt);
                    break;
                case "itemvalue":
                    query = model.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(r => r.ItemValue)
                        : query.OrderBy(r => r.ItemValue);
                    break;
                case "targetarrivaldate":
                    query = model.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(r => r.TargetArrivalDate)
                        : query.OrderBy(r => r.TargetArrivalDate);
                    break;
                default:
                    query = query.OrderByDescending(r => r.CreatedAt);
                    break;
            }

            // Apply pagination
            var skip = (model.Page - 1) * model.PageSize;
            var requests = await query
                .Skip(skip)
                .Take(model.PageSize)
                .ToListAsync();

            var result = new List<RequestSummaryModel>();
            foreach (var r in requests)
            {
                // Calculate buyer rating (average of all ratings received as buyer)
                var buyerRating = await _context.Ratings
                    .Where(rating => rating.ToUserId == r.BuyerId && rating.RoleContext == "TravelerRatesBuyer")
                    .AverageAsync(rating => (decimal?)rating.Score) ?? 0;

                result.Add(new RequestSummaryModel
                {
                    Id = r.Id.ToString(),
                    BuyerId = r.BuyerId,
                    BuyerName = $"{r.Buyer.FirstName} {r.Buyer.LastName}",
                    BuyerAvatarUrl = _urlHelper.GetFullUrl(r.Buyer.AvatarUrl),
                    BuyerRating = buyerRating,
                    Title = r.Title,
                    Category = r.Category,
                    ItemValue = r.ItemValue,
                    ImageUrl = _urlHelper.GetFullUrl(r.ImageUrl),
                    FromCountry = r.FromCountry,
                    FromCity = r.FromCity,
                    ToCountry = r.ToCountry,
                    ToCity = r.ToCity,
                    Description = r.Description,
                    TargetArrivalDate = r.TargetArrivalDate,
                    BudgetMax = r.BudgetMax,
                    Urgency = r.Urgency,
                    TotalPackages = r.TotalPackages,
                    EstimatedTotalWeightKg = r.EstimatedTotalWeightKg,
                    IsFragile = r.IsFragile,
                    BatteryType = r.BatteryType,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    OfferCount = r.Offers.Count,
                    HasMatch = r.Matches.Any()
                });
            }

            return result;
        }

        public async Task<IEnumerable<RequestSummaryModel>> GetRecommendedRequestsAsync(string travelerId)
        {
            // Get traveler's upcoming trips
            var trips = await _context.TravelerTrips
                .Where(t => t.TravelerId == travelerId && t.Status == "Open" && !t.IsDeleted)
                .ToListAsync();

            if (!trips.Any())
                return new List<RequestSummaryModel>();

            var fromCountries = trips.Select(t => t.FromCountry).Distinct();
            var toCountries = trips.Select(t => t.ToCountry).Distinct();

            var requests = await _context.BuyerRequests
                .Include(r => r.Buyer)
                .Where(r => !r.IsDeleted && r.Status == RequestStatus.Open)
                .Where(r => fromCountries.Contains(r.FromCountry) && toCountries.Contains(r.ToCountry))
                .OrderByDescending(r => r.CreatedAt)
                .Take(20)
                .ToListAsync();

            var result = new List<RequestSummaryModel>();
            foreach (var r in requests)
            {
                // Calculate buyer rating (average of all ratings received as buyer)
                var buyerRating = await _context.Ratings
                    .Where(rating => rating.ToUserId == r.BuyerId && rating.RoleContext == "TravelerRatesBuyer")
                    .AverageAsync(rating => (decimal?)rating.Score) ?? 0;

                result.Add(new RequestSummaryModel
                {
                    Id = r.Id.ToString(),
                    BuyerId = r.BuyerId,
                    BuyerName = $"{r.Buyer.FirstName} {r.Buyer.LastName}",
                    BuyerAvatarUrl = _urlHelper.GetFullUrl(r.Buyer.AvatarUrl),
                    BuyerRating = buyerRating,
                    Title = r.Title,
                    Category = r.Category,
                    ItemValue = r.ItemValue,
                    ImageUrl = _urlHelper.GetFullUrl(r.ImageUrl),
                    FromCountry = r.FromCountry,
                    FromCity = r.FromCity,
                    ToCountry = r.ToCountry,
                    ToCity = r.ToCity,
                    Description = r.Description,
                    TargetArrivalDate = r.TargetArrivalDate,
                    BudgetMax = r.BudgetMax,
                    Urgency = r.Urgency,
                    TotalPackages = r.TotalPackages,
                    EstimatedTotalWeightKg = r.EstimatedTotalWeightKg,
                    IsFragile = r.IsFragile,
                    BatteryType = r.BatteryType,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    OfferCount = r.Offers.Count,
                    HasMatch = r.Matches.Any()
                });
            }

            return result;
        }

        public async Task<string> AddRequestAttachmentAsync(string requestId, string userId, IFormFile file)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            // Validate file type
            if (!_attachmentService.IsValidAttachmentType(file))
            {
                return "Invalid file type. Only images, PDFs, and documents are allowed (no videos, max 10MB).";
            }

            // Store the file and get its URL
            var fileUrl = await _attachmentService.SaveAttachmentAsync(file);
            
            // Check if upload failed
            if (fileUrl.StartsWith("error"))
            {
                return $"Failed to upload file: {fileUrl}";
            }

            var attachment = new RequestAttachment
            {
                RequestId = Guid.Parse(requestId),
                FileName = file.FileName,
                Url = fileUrl,
                FileType = file.ContentType,
                FileSize = file.Length.ToString()
            };

            _context.RequestAttachments.Add(attachment);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<AttachmentModel>> GetRequestAttachmentsAsync(string requestId, string userId)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId);

            if (request == null)
                throw new ArgumentException("Request not found");

            // Check access
            if (request.BuyerId != userId && !await IsTravelerWithOfferAsync(requestId, userId))
                throw new UnauthorizedAccessException("Access denied");

            return await _context.RequestAttachments
                .Where(a => a.RequestId.ToString() == requestId)
                .Select(a => new AttachmentModel
                {
                    Id = a.Id.ToString(),
                    FileName = a.FileName,
                    FileUrl = _urlHelper.GetFullUrl(a.Url),
                    FileType = a.FileType,
                    FileSize = long.Parse(a.FileSize ?? "0"),
                    UploadedAt = a.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<string> DeleteRequestAttachmentAsync(string requestId, string attachmentId, string userId)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            // Parse attachment ID as Guid
            if (!Guid.TryParse(attachmentId, out var attachmentGuid))
                return "Invalid attachment ID";

            var attachment = await _context.RequestAttachments
                .FirstOrDefaultAsync(a => a.Id == attachmentGuid && a.RequestId.ToString() == requestId);

            if (attachment == null)
                return "Attachment not found";

            // Delete the physical file using AttachmentService
            if (!string.IsNullOrEmpty(attachment.Url))
            {
                await _attachmentService.DeleteAttachmentAsync(attachment.Url);
            }

            _context.RequestAttachments.Remove(attachment);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> AddRequestPackageAsync(string requestId, string userId, AddPackageModel model)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            var package = new Package
            {
                RequestId = Guid.Parse(requestId),
                Title = model.Title,
                Description = model.Description,
                Quantity = model.Quantity,
                WeightKg = model.WeightKg,
                LengthCm = model.LengthCm,
                WidthCm = model.WidthCm,
                HeightCm = model.HeightCm,
                DeclaredValue = model.DeclaredValue,
                Category = model.Category,
                BatteryType = model.BatteryType
            };

            _context.Packages.Add(package);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<PackageModel>> GetRequestPackagesAsync(string requestId, string userId)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId);

            if (request == null)
                throw new ArgumentException("Request not found");

            // Check access
            if (request.BuyerId != userId && !await IsTravelerWithOfferAsync(requestId, userId))
                throw new UnauthorizedAccessException("Access denied");

            return await _context.Packages
                .Where(p => p.RequestId.ToString() == requestId)
                .Select(p => new PackageModel
                {
                    Id = p.Id.ToString(),
                    Title = p.Title,
                    Description = p.Description,
                    Quantity = p.Quantity,
                    WeightKg = p.WeightKg ?? 0,
                    LengthCm = p.LengthCm ?? 0,
                    WidthCm = p.WidthCm ?? 0,
                    HeightCm = p.HeightCm ?? 0,
                    DeclaredValue = p.DeclaredValue ?? 0,
                    Category = p.Category,
                    BatteryType = p.BatteryType
                })
                .ToListAsync();
        }

        public async Task<string> UpdateRequestPackageAsync(string requestId, string packageId, string userId, UpdatePackageModel model)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            // Parse package ID as Guid
            if (!Guid.TryParse(packageId, out var packageGuid))
                return "Invalid package ID";

            var package = await _context.Packages
                .FirstOrDefaultAsync(p => p.Id == packageGuid && p.RequestId.ToString() == requestId);

            if (package == null)
                return "Package not found";

            package.Title = model.Title;
            package.Description = model.Description;
            package.Quantity = model.Quantity;
            package.WeightKg = model.WeightKg;
            package.LengthCm = model.LengthCm;
            package.WidthCm = model.WidthCm;
            package.HeightCm = model.HeightCm;
            package.DeclaredValue = model.DeclaredValue;
            package.Category = model.Category;
            package.BatteryType = model.BatteryType;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteRequestPackageAsync(string requestId, string packageId, string userId)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                return "Request not found";

            // Parse package ID as Guid
            if (!Guid.TryParse(packageId, out var packageGuid))
                return "Invalid package ID";

            var package = await _context.Packages
                .FirstOrDefaultAsync(p => p.Id == packageGuid && p.RequestId.ToString() == requestId);

            if (package == null)
                return "Package not found";

            _context.Packages.Remove(package);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<RequestAnalyticsModel> GetRequestAnalyticsAsync(string requestId, string userId)
        {
            var request = await _context.BuyerRequests
                .FirstOrDefaultAsync(r => r.Id.ToString() == requestId && r.BuyerId == userId);

            if (request == null)
                throw new ArgumentException("Request not found");

            var offers = await _context.Offers
                .Where(o => o.RequestId.ToString() == requestId)
                .ToListAsync();

            var analytics = new RequestAnalyticsModel
            {
                TotalViews = 0, // This would need to be tracked separately
                TotalOffers = offers.Count(),
                PendingOffers = offers.Count(o => o.Status == OfferStatus.Pending),
                AcceptedOffers = offers.Count(o => o.Status == OfferStatus.Accepted),
                RejectedOffers = offers.Count(o => o.Status == OfferStatus.Rejected),
                AverageOfferPrice = offers.Any() ? offers.Average(o => o.Price) : 0,
                HighestOfferPrice = offers.Any() ? offers.Max(o => o.Price) : 0,
                LowestOfferPrice = offers.Any() ? offers.Min(o => o.Price) : 0,
                AverageResponseTime = TimeSpan.Zero // This would need to be calculated based on response times
            };

            return analytics;
        }

        private async Task<bool> IsTravelerWithOfferAsync(string requestId, string userId)
        {
            return await _context.Offers
                .AnyAsync(o => o.RequestId.ToString() == requestId && o.TravelerId == userId);
        }
    }
}
