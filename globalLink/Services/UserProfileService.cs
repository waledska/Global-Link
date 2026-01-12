using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForIdentity;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.vModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace globalLink.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAIIntegrationService _aiService;
        private readonly ITransferPhotosToPathWithStoreService _photoTransferService;
        private readonly IUrlHelperService _urlHelper;


        public UserProfileService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IAIIntegrationService aiService, ITransferPhotosToPathWithStoreService photoTransferService, IUrlHelperService urlHelper)
        {
            _context = context;
            _userManager = userManager;
            _aiService = aiService;
            _photoTransferService = photoTransferService;
            _urlHelper = urlHelper;
        }

        public async Task<UserProfileModel> GetUserProfileAsync(string userId)
        {
            // Use .AsNoTracking() for read-only queries, but always get fresh data
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new ArgumentException("User not found");

            var addresses = await _context.UserAddresses
                .Where(a => a.UserId == userId)
                .Select(a => new UserAddressModel
                {
                    Id = a.Id.ToString(),
                    Label = a.Label,
                    Country = a.Country,
                    City = a.City,
                    Line1 = a.Line1,
                    Line2 = a.Line2,
                    PostalCode = a.PostalCode,
                    IsDefault = a.IsDefault
                })
                .ToListAsync();

            var languages = await _context.UserLanguages
                .Where(l => l.UserId == userId)
                .Select(l => new UserLanguageModel
                {
                    Id = l.Id.ToString(),
                    LanguageCode = l.LanguageCode,
                    Fluency = l.Fluency
                })
                .ToListAsync();

            // Ensure we read fresh identity document rows from the database
            // Use AsNoTracking() to avoid returning cached/tracked entities after updates
            var identityDocs = await _context.UserIdentityDocs
                .AsNoTracking()
                .Where(d => d.UserId == userId)
                .Select(d => new UserIdentityDocModel
                {
                    Id = d.Id.ToString(),
                    DocumentType = d.DocumentType,
                    DocumentNumber = d.DocumentNumber,
                    FrontImageUrl = d.FrontImageUrl,
                    BackImageUrl = d.BackImageUrl,
                    Status = d.Status,
                    CreatedAt = d.CreatedAt
                })
                .ToListAsync();

            // Build avatar absolute URL once and convert document image URLs.
            var avatarFullUrl = _urlHelper.GetFullUrl(user.AvatarUrl);

            // If avatar is missing for some reason, try to fallback to the stored UserPhoto identity doc.
            if (string.IsNullOrWhiteSpace(avatarFullUrl))
            {
                var userPhotoDocFromDb = await _context.UserIdentityDocs
                    .AsNoTracking()
                    .Where(d => d.UserId == userId && d.DocumentType == "UserPhoto")
                    .Select(d => d.FrontImageUrl)
                    .FirstOrDefaultAsync();

                avatarFullUrl = _urlHelper.GetFullUrl(userPhotoDocFromDb);
            }

            // Convert relative paths to full URLs for response.
            // For UserPhoto documents, ensure frontImageUrl equals the avatar URL.
            foreach (var doc in identityDocs)
            {
                if (string.Equals(doc.DocumentType, "UserPhoto", StringComparison.OrdinalIgnoreCase))
                {
                    // Prefer the avatarFullUrl (fallback above ensures it's attempted)
                    doc.FrontImageUrl = avatarFullUrl ?? _urlHelper.GetFullUrl(doc.FrontImageUrl);
                    doc.BackImageUrl = _urlHelper.GetFullUrl(doc.BackImageUrl);
                }
                else
                {
                    doc.FrontImageUrl = _urlHelper.GetFullUrl(doc.FrontImageUrl);
                    doc.BackImageUrl = _urlHelper.GetFullUrl(doc.BackImageUrl);
                }
            }

            return new UserProfileModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                AvatarUrl = avatarFullUrl,
                IsBuyerEnabled = user.IsBuyerEnabled,
                IsTravelerEnabled = user.IsTravelerEnabled,
                ActiveMode = user.ActiveMode ?? "Buyer",
                Status = user.Status,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                IsEmailConfirmed = user.EmailConfirmed,
                Addresses = addresses,
                Languages = languages,
                IdentityDocs = identityDocs
            };
        }

        public async Task<string> UpdateUserProfileAsync(string userId, UpdateUserProfileModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return "User not found";

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;

            string? oldAvatarPath = user.AvatarUrl;  // store old path in case rollback needed
            string? newAvatarPath = null;

            // Handle avatar upload safely
            if (model.Avatar != null && model.Avatar.Length > 0)
            {
                try
                {
                    // 1️⃣ Attempt to store the new image
                    var resultPath = await _photoTransferService.GetPhotoPathAsync(model.Avatar);

                    if (string.IsNullOrWhiteSpace(resultPath) || resultPath.StartsWith("error"))
                        throw new Exception("Failed to store the new avatar image.");

                    newAvatarPath = resultPath;

                    // 2️⃣ Delete old avatar (only after new image stored successfully)
                    if (!string.IsNullOrWhiteSpace(oldAvatarPath))
                        await _photoTransferService.DeleteFileAsync(oldAvatarPath);

                    user.AvatarUrl = newAvatarPath;
                }
                catch (Exception ex)
                {
                    // 3️⃣ Rollback to old avatar on any error
                    user.AvatarUrl = oldAvatarPath;

                    // Log the error if you have logging (optional)
                    Console.WriteLine($"[ERROR] Avatar update failed: {ex.Message}");

                    return "Error updating avatar: upload failed. Your previous image was kept.";
                }
            }

            // Update the user safely
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                // Rollback if identity update fails after upload
                if (newAvatarPath != null)
                {
                    await _photoTransferService.DeleteFileAsync(newAvatarPath);
                    user.AvatarUrl = oldAvatarPath;
                }

                return string.Join(", ", result.Errors.Select(e => e.Description));
            }

            // If avatar was changed, sync the UserPhoto identity document to point to the new avatar
            if (!string.IsNullOrWhiteSpace(newAvatarPath))
            {
                try
                {
                    var userPhotoDoc = await _context.UserIdentityDocs
                        .FirstOrDefaultAsync(d => d.UserId == userId && d.DocumentType == "UserPhoto");

                    if (userPhotoDoc != null)
                    {
                        var oldUserPhotoPath = userPhotoDoc.FrontImageUrl;
                        if (oldUserPhotoPath != newAvatarPath)
                        {
                            userPhotoDoc.FrontImageUrl = newAvatarPath;
                            await _context.SaveChangesAsync();

                            // Delete the old user-photo file if it differs from the avatar old path
                            if (!string.IsNullOrWhiteSpace(oldUserPhotoPath) && oldUserPhotoPath != oldAvatarPath)
                            {
                                try { await _photoTransferService.DeleteFileAsync(oldUserPhotoPath); }
                                catch { /* ignore cleanup errors */ }
                            }
                        }
                    }
                }
                catch
                {
                    // Don't fail profile update if syncing identity doc fails
                }
            }

            return "";
        }


        public async Task<string> UpdateUserAvatarAsync(string userId, IFormFile avatar)
        {
            string? uploadedPath = null;

            try
            {
                // 1️⃣ Validate
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return "User not found";

                if (avatar == null || avatar.Length == 0)
                    return "No avatar file provided";

                // 2️⃣ Upload new avatar to database
                uploadedPath = await _photoTransferService.GetPhotoPathAsync(avatar);
                if (string.IsNullOrWhiteSpace(uploadedPath) || uploadedPath.StartsWith("error"))
                    return "Avatar upload failed";

                // 3️⃣ Store old avatar path for cleanup
                var oldAvatarPath = user.AvatarUrl;

                // 4️⃣ Update user with new avatar path
                user.AvatarUrl = uploadedPath;

                // 5️⃣ Save to database
                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    // Rollback: delete uploaded file if user update failed
                    await _photoTransferService.DeleteFileAsync(uploadedPath);
                    return string.Join(", ", result.Errors.Select(e => e.Description));
                }

                // 6️⃣ Sync any existing UserPhoto identity document to point to the new avatar
                string? oldUserPhotoPath = null;
                try
                {
                    var userPhotoDoc = await _context.UserIdentityDocs
                        .FirstOrDefaultAsync(d => d.UserId == userId && d.DocumentType == "UserPhoto");

                    if (userPhotoDoc != null)
                    {
                        oldUserPhotoPath = userPhotoDoc.FrontImageUrl;
                        if (oldUserPhotoPath != uploadedPath)
                        {
                            userPhotoDoc.FrontImageUrl = uploadedPath;
                            await _context.SaveChangesAsync();
                        }
                    }
                }
                catch
                {
                    // Do not fail the avatar update if identity doc sync fails; just continue
                    oldUserPhotoPath = null;
                }

                // 7️⃣ Delete old avatar and old user-photo files from database (only after new one is saved successfully)
                if (!string.IsNullOrWhiteSpace(oldAvatarPath) && oldAvatarPath != uploadedPath)
                {
                    try
                    {
                        await _photoTransferService.DeleteFileAsync(oldAvatarPath);
                    }
                    catch
                    {
                        // Ignore cleanup errors - new avatar is already saved
                    }
                }

                // If the UserPhoto identity doc had a different old file, delete it as well
                if (!string.IsNullOrWhiteSpace(oldUserPhotoPath) && oldUserPhotoPath != uploadedPath && oldUserPhotoPath != oldAvatarPath)
                {
                    try
                    {
                        await _photoTransferService.DeleteFileAsync(oldUserPhotoPath);
                    }
                    catch
                    {
                        // Ignore cleanup errors
                    }
                }

                // Success - new avatar is now stored and old one is deleted
                return "";
            }
            catch (Exception ex)
            {
                // Rollback: delete uploaded avatar if any unexpected error occurred
                if (!string.IsNullOrWhiteSpace(uploadedPath))
                {
                    try
                    {
                        await _photoTransferService.DeleteFileAsync(uploadedPath);
                    }
                    catch
                    {
                        // Ignore cleanup errors
                    }
                }

                return $"Unexpected error: {ex.Message}";
            }
        }


        public async Task<string> SwitchToBuyerModeAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return "User not found";

            if (!user.IsBuyerEnabled)
                return "Buyer mode is not enabled for this user";

            user.ActiveMode = "Buyer";
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded ? "" : string.Join(", ", result.Errors.Select(e => e.Description));
        }

        public async Task<string> SwitchToTravelerModeAsync(string userId, SwitchToTravelerModel model)
        {
            string? identityCardPath = null;
            string? passportPath = null;
            string? userPhotoPath = null;

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return "User not found";

                // 🧩 Case 1: Already a verified traveler → only switch active mode
                if (user.IsTravelerEnabled)
                {
                    user.ActiveMode = "Traveler";
                    _context.Users.Update(user);
                    var result = await _context.SaveChangesAsync();
                    if (result <= 0)
                        return "Failed to update active mode.";

                    await transaction.CommitAsync();
                    return "";
                }

                // 🧩 Case 2: Not yet a traveler → must provide all three images
                if (model.IdentityCardImage == null || model.PassportImage == null || model.UserPhoto == null)
                    return "Cannot enable Traveler mode: Identity card, passport, and user photo are all required";

                var uploadErrors = new List<string>();

                async Task<string?> TryUploadAsync(IFormFile? file, string label)
                {
                    if (file == null || file.Length == 0)
                        return null;

                    var path = await _photoTransferService.GetPhotoPathAsync(file);
                    if (string.IsNullOrWhiteSpace(path) || path.StartsWith("error"))
                    {
                        uploadErrors.Add($"{label} upload failed");
                        return null;
                    }
                    return path;
                }

                // 🧩 1. Upload files
                identityCardPath = await TryUploadAsync(model.IdentityCardImage, "Identity card image");
                passportPath = await TryUploadAsync(model.PassportImage, "Passport image");
                userPhotoPath = await TryUploadAsync(model.UserPhoto, "User photo");

                // Validate all required images were uploaded successfully
                if (uploadErrors.Any() || identityCardPath == null || passportPath == null || userPhotoPath == null)
                {
                    await CleanupUploads(identityCardPath, passportPath, userPhotoPath);
                    return uploadErrors.Any()
                        ? "Image upload failed: " + string.Join(", ", uploadErrors)
                        : "All images (Identity Card, Passport, User Photo) are required";
                }

                // 🧩 2. AI Validation - SKIPPED FOR NOW (will be implemented in the future)
                // Note: Images are saved and will be verified by AI in the future
                // For now, we accept all images and mark them as pending verification

                // 🧩 3. Enable traveler mode
                user.IsTravelerEnabled = true;
                user.ActiveMode = "Traveler";
                // Set the user's avatar to the uploaded user photo so responses return a non-null avatar URL
                user.AvatarUrl = userPhotoPath;

                _context.Users.Update(user);
                var updateResult = await _context.SaveChangesAsync();
                if (updateResult <= 0)
                {
                    await CleanupUploads(identityCardPath, passportPath, userPhotoPath);
                    return "Failed to enable traveler mode.";
                }

                // 🧩 4. Save identity documents (all three images)
                // Note: AI verification will be implemented in the future
                var docs = new List<UserIdentityDoc>
                {
                    new UserIdentityDoc
                    {
                        UserId = userId,
                        DocumentType = "IdentityCard",
                        FrontImageUrl = identityCardPath,
                        Status = "Pending", // Will be verified by AI in the future
                        IsVerified = false,
                        Notes = "Awaiting AI verification"
                    },
                    new UserIdentityDoc
                    {
                        UserId = userId,
                        DocumentType = "Passport",
                        FrontImageUrl = passportPath,
                        Status = "Pending", // Will be verified by AI in the future
                        IsVerified = false,
                        Notes = "Awaiting AI verification"
                    },
                    new UserIdentityDoc
                    {
                        UserId = userId,
                        DocumentType = "UserPhoto",
                        FrontImageUrl = userPhotoPath,
                        Status = "Pending", // Will be used for face matching in the future
                        IsVerified = false,
                        Notes = "For face matching verification"
                    }
                };

                await _context.UserIdentityDocs.AddRangeAsync(docs);
                await _context.SaveChangesAsync();
                // Ensure AvatarUrl persisted: if somehow user.AvatarUrl is empty after saves, set and save it explicitly.
                if (string.IsNullOrWhiteSpace(user.AvatarUrl) && !string.IsNullOrWhiteSpace(userPhotoPath))
                {
                    user.AvatarUrl = userPhotoPath;
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                return "";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await CleanupUploads(identityCardPath, passportPath, userPhotoPath);
                return $"Unexpected error: {ex.Message}";
            }
        }



        /// <summary>
        /// Safely deletes uploaded files.
        /// </summary>
        private async Task CleanupUploads(params string?[] paths)
        {
            foreach (var path in paths.Where(p => !string.IsNullOrWhiteSpace(p)))
            {
                try { await _photoTransferService.DeleteFileAsync(path!); }
                catch { /* ignore cleanup errors */ }
            }
        }


        public async Task<string> GetCurrentModeAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return "User not found";

            return user.ActiveMode ?? "Buyer";
        }

        public async Task<string> AddUserAddressAsync(string userId, AddAddressModel model)
        {
            var address = new UserAddress
            {
                UserId = userId,
                Label = model.Label,
                Country = model.Country,
                City = model.City,
                Line1 = model.Line1,
                Line2 = model.Line2,
                PostalCode = model.PostalCode,
                IsDefault = model.IsDefault,
                Address = BuildAddressString(model.Line1, model.Line2, model.City, model.Country, model.PostalCode)
            };

            // If setting as default, unset other defaults
            if (model.IsDefault)
            {
                var existingDefaults = await _context.UserAddresses
                    .Where(a => a.UserId == userId && a.IsDefault)
                    .ToListAsync();

                foreach (var existing in existingDefaults)
                {
                    existing.IsDefault = false;
                }
            }

            // If this is the first address, make it default
            var addressCount = await _context.UserAddresses.CountAsync(a => a.UserId == userId);
            if (addressCount == 0)
                address.IsDefault = true;

            _context.UserAddresses.Add(address);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<UserAddressModel>> GetUserAddressesAsync(string userId)
        {
            return await _context.UserAddresses
                .Where(a => a.UserId == userId)
                .Select(a => new UserAddressModel
                {
                    Id = a.Id.ToString(),
                    Label = a.Label,
                    Country = a.Country,
                    City = a.City,
                    Line1 = a.Line1,
                    Line2 = a.Line2,
                    PostalCode = a.PostalCode,
                    IsDefault = a.IsDefault
                })
                .ToListAsync();
        }

        public async Task<string> UpdateUserAddressAsync(string userId, Guid addressId, UpdateAddressModel model)
        {
            var address = await _context.UserAddresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

            if (address == null)
                return "Address not found";

            address.Label = model.Label;
            address.Country = model.Country;
            address.City = model.City;
            address.Line1 = model.Line1;
            address.Line2 = model.Line2;
            address.PostalCode = model.PostalCode;
            address.Address = BuildAddressString(model.Line1, model.Line2, model.City, model.Country, model.PostalCode);

            // Handle default address logic
            if (model.IsDefault)
            {
                var existingDefaults = await _context.UserAddresses
                    .Where(a => a.UserId == userId && a.IsDefault && a.Id != addressId)
                    .ToListAsync();

                foreach (var existing in existingDefaults)
                {
                    existing.IsDefault = false;
                }
                address.IsDefault = true;
            }

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteUserAddressAsync(string userId, Guid addressId)
        {
            var address = await _context.UserAddresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

            if (address == null)
                return "Address not found";

            _context.UserAddresses.Remove(address);
            await _context.SaveChangesAsync();

            // If this was the default address, set another as default
            if (address.IsDefault)
            {
                var remainingAddress = await _context.UserAddresses
                    .FirstOrDefaultAsync(a => a.UserId == userId);

                if (remainingAddress != null)
                {
                    remainingAddress.IsDefault = true;
                    await _context.SaveChangesAsync();
                }
            }

            return "";
        }

        public async Task<string> SetDefaultAddressAsync(string userId, Guid addressId)
        {
            var address = await _context.UserAddresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

            if (address == null)
                return "Address not found";

            // Unset all other defaults
            var existingDefaults = await _context.UserAddresses
                .Where(a => a.UserId == userId && a.IsDefault)
                .ToListAsync();

            foreach (var existing in existingDefaults)
            {
                existing.IsDefault = false;
            }

            address.IsDefault = true;
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> AddUserLanguageAsync(string userId, AddLanguageModel model)
        {
            // Check if language already exists for user
            var existing = await _context.UserLanguages
                .FirstOrDefaultAsync(l => l.UserId == userId && l.LanguageCode == model.LanguageCode);

            if (existing != null)
                return "Language already added";

            var language = new UserLanguage
            {
                UserId = userId,
                LanguageCode = model.LanguageCode,
                Fluency = model.Fluency
            };

            _context.UserLanguages.Add(language);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<IEnumerable<UserLanguageModel>> GetUserLanguagesAsync(string userId)
        {
            return await _context.UserLanguages
                .Where(l => l.UserId == userId)
                .Select(l => new UserLanguageModel
                {
                    Id = l.Id.ToString(),
                    LanguageCode = l.LanguageCode,
                    Fluency = l.Fluency
                })
                .ToListAsync();
        }

        public async Task<string> UpdateUserLanguageAsync(string userId, Guid languageId, UpdateLanguageModel model)
        {
            var language = await _context.UserLanguages
                .FirstOrDefaultAsync(l => l.Id == languageId && l.UserId == userId);

            if (language == null)
                return "Language not found";

            language.LanguageCode = model.LanguageCode;
            language.Fluency = model.Fluency;

            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> DeleteUserLanguageAsync(string userId, Guid languageId)
        {
            var language = await _context.UserLanguages
                .FirstOrDefaultAsync(l => l.Id == languageId && l.UserId == userId);

            if (language == null)
                return "Language not found";

            _context.UserLanguages.Remove(language);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<string> AddIdentityDocumentAsync(string userId, AddIdentityDocModel model)
        {
            string? frontPath = null;
            string? backPath = null;

            try
            {
                if (model.FrontImage == null || model.FrontImage.Length == 0)
                    return "Front image is required";

                // Upload
                frontPath = await _photoTransferService.GetPhotoPathAsync(model.FrontImage);
                if (string.IsNullOrWhiteSpace(frontPath) || frontPath.StartsWith("error"))
                    return "Failed to upload front image";

                if (model.BackImage != null && model.BackImage.Length > 0)
                {
                    backPath = await _photoTransferService.GetPhotoPathAsync(model.BackImage);
                    if (string.IsNullOrWhiteSpace(backPath) || backPath.StartsWith("error"))
                    {
                        await _photoTransferService.DeleteFileAsync(frontPath);
                        return "Failed to upload back image";
                    }
                }

                var doc = new UserIdentityDoc
                {
                    UserId = userId,
                    DocumentType = model.DocumentType,
                    DocumentNumber = model.DocumentNumber,
                    FrontImageUrl = frontPath,
                    BackImageUrl = backPath,
                    Status = "Pending"
                };

                _context.UserIdentityDocs.Add(doc);
                await _context.SaveChangesAsync();
                return "";
            }
            catch (Exception ex)
            {
                // rollback
                if (!string.IsNullOrWhiteSpace(frontPath))
                    await _photoTransferService.DeleteFileAsync(frontPath);
                if (!string.IsNullOrWhiteSpace(backPath))
                    await _photoTransferService.DeleteFileAsync(backPath);

                return $"Unexpected error: {ex.Message}";
            }
        }

        public async Task<IEnumerable<UserIdentityDocModel>> GetUserIdentityDocsAsync(string userId)
        {
            // Use .AsNoTracking() to always get fresh data from the database,
            // preventing stale URLs from being returned after updates.
            var docs = await _context.UserIdentityDocs
                .AsNoTracking()
                .Where(d => d.UserId == userId)
                .Select(d => new UserIdentityDocModel
                {
                    Id = d.Id.ToString(),
                    DocumentType = d.DocumentType,
                    DocumentNumber = d.DocumentNumber,
                    FrontImageUrl = d.FrontImageUrl,
                    BackImageUrl = d.BackImageUrl,
                    Status = d.Status,
                    CreatedAt = d.CreatedAt
                })
                .ToListAsync();

            // Convert relative paths to full URLs for response
            foreach (var doc in docs)
            {
                doc.FrontImageUrl = _urlHelper.GetFullUrl(doc.FrontImageUrl);
                doc.BackImageUrl = _urlHelper.GetFullUrl(doc.BackImageUrl);
            }

            return docs;
        }

        public async Task<string> UpdateIdentityDocumentAsync(string userId, Guid docId, UpdateIdentityDocModel model)
        {
            string? newFrontPath = null;
            string? newBackPath = null;
            string? userPhotoPath = null;

            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return "User not found";

                var doc = await _context.UserIdentityDocs
                    .FirstOrDefaultAsync(d => d.Id == docId && d.UserId == userId);

                if (doc == null)
                    return "Document not found";

                // For IdentityCard updates, require user photo and AI verification
                if (doc.DocumentType == "IdentityCard" || model.DocumentType == "IdentityCard")
                {
                    // Check if user is updating the front image
                    if (model.FrontImage != null && model.FrontImage.Length > 0)
                    {
                        // User photo is required for identity card verification
                        if (model.UserPhoto == null || model.UserPhoto.Length == 0)
                            return "User photo is required to verify identity card updates";

                        // Upload user photo
                        userPhotoPath = await _photoTransferService.GetPhotoPathAsync(model.UserPhoto);
                        if (string.IsNullOrWhiteSpace(userPhotoPath) || userPhotoPath.StartsWith("error"))
                            return "Failed to upload user photo";

                        // Upload new front image
                        newFrontPath = await _photoTransferService.GetPhotoPathAsync(model.FrontImage);
                        if (string.IsNullOrWhiteSpace(newFrontPath) || newFrontPath.StartsWith("error"))
                        {
                            await _photoTransferService.DeleteFileAsync(userPhotoPath);
                            return "Failed to upload new identity card image";
                        }

                        // AI Validation - Verify identity card is valid
                        var identityValidation = await _aiService.ValidateIdentityCardAsync(newFrontPath);
                        if (!identityValidation.IsValid)
                        {
                            await _photoTransferService.DeleteFileAsync(userPhotoPath);
                            await _photoTransferService.DeleteFileAsync(newFrontPath);
                            return "Invalid identity card: " + identityValidation.Reason;
                        }

                        // AI Validation - Verify face match
                        var faceMatch = await _aiService.VerifyFaceMatchAsync(userPhotoPath, newFrontPath);
                        if (!faceMatch.IsMatch)
                        {
                            await _photoTransferService.DeleteFileAsync(userPhotoPath);
                            await _photoTransferService.DeleteFileAsync(newFrontPath);
                            return "Face verification failed: " + faceMatch.Reason;
                        }

                        // Delete old front image after successful verification
                        if (!string.IsNullOrWhiteSpace(doc.FrontImageUrl))
                            await _photoTransferService.DeleteFileAsync(doc.FrontImageUrl);

                        doc.FrontImageUrl = newFrontPath;

                        // Clean up user photo after verification (we don't need to store it)
                        await _photoTransferService.DeleteFileAsync(userPhotoPath);
                        userPhotoPath = null;
                    }
                }
                else
                {
                    // For non-IdentityCard documents, no AI verification needed
                    if (model.FrontImage != null && model.FrontImage.Length > 0)
                    {
                        newFrontPath = await _photoTransferService.GetPhotoPathAsync(model.FrontImage);
                        if (string.IsNullOrWhiteSpace(newFrontPath) || newFrontPath.StartsWith("error"))
                            return "Failed to upload new front image";

                        // Delete old one only after success
                        if (!string.IsNullOrWhiteSpace(doc.FrontImageUrl))
                            await _photoTransferService.DeleteFileAsync(doc.FrontImageUrl);

                        doc.FrontImageUrl = newFrontPath;
                    }
                }

                // Update document type and number
                doc.DocumentType = model.DocumentType;
                doc.DocumentNumber = model.DocumentNumber;

                // Handle back image (no AI verification needed for back image)
                if (model.BackImage != null && model.BackImage.Length > 0)
                {
                    newBackPath = await _photoTransferService.GetPhotoPathAsync(model.BackImage);
                    if (string.IsNullOrWhiteSpace(newBackPath) || newBackPath.StartsWith("error"))
                    {
                        if (!string.IsNullOrWhiteSpace(newFrontPath))
                            await _photoTransferService.DeleteFileAsync(newFrontPath);
                        return "Failed to upload new back image";
                    }

                    if (!string.IsNullOrWhiteSpace(doc.BackImageUrl))
                        await _photoTransferService.DeleteFileAsync(doc.BackImageUrl);

                    doc.BackImageUrl = newBackPath;
                }

                await _context.SaveChangesAsync();
                return "";
            }
            catch (Exception ex)
            {
                // Cleanup uploaded files on error
                if (!string.IsNullOrWhiteSpace(newFrontPath))
                    await _photoTransferService.DeleteFileAsync(newFrontPath);
                if (!string.IsNullOrWhiteSpace(newBackPath))
                    await _photoTransferService.DeleteFileAsync(newBackPath);
                if (!string.IsNullOrWhiteSpace(userPhotoPath))
                    await _photoTransferService.DeleteFileAsync(userPhotoPath);

                return $"Unexpected error: {ex.Message}";
            }
        }


        public async Task<string> DeleteIdentityDocumentAsync(string userId, Guid docId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return "User not found";

            var doc = await _context.UserIdentityDocs
                .FirstOrDefaultAsync(d => d.Id == docId && d.UserId == userId);

            if (doc == null)
                return "Document not found";

            // Prevent travelers from deleting their identity card
            if (user.IsTravelerEnabled && doc.DocumentType == "IdentityCard")
                return "Travelers cannot delete their identity card. You can only update it to maintain verification status.";

            // Delete the image files
            if (!string.IsNullOrWhiteSpace(doc.FrontImageUrl))
                await _photoTransferService.DeleteFileAsync(doc.FrontImageUrl);

            if (!string.IsNullOrWhiteSpace(doc.BackImageUrl))
                await _photoTransferService.DeleteFileAsync(doc.BackImageUrl);

            _context.UserIdentityDocs.Remove(doc);
            await _context.SaveChangesAsync();
            return "";
        }

        public async Task<UserStatsModel> GetUserStatsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var totalRequests = await _context.BuyerRequests
                .CountAsync(r => r.BuyerId == userId && !r.IsDeleted);

            var completedDeliveries = await _context.Matches
                .CountAsync(m => m.TravelerId == userId && m.Status == "Delivered");

            var activeTrips = await _context.TravelerTrips
                .CountAsync(t => t.TravelerId == userId && t.Status == "Open" && !t.IsDeleted);

            var totalEarnings = await _context.Payouts
                .Where(p => p.TravelerId == userId && p.Status == "Completed")
                .SumAsync(p => p.Amount);

            var ratings = await _context.Ratings
                .Where(r => r.ToUserId == userId)
                .ToListAsync();

            var averageRating = ratings.Any() ? (decimal)ratings.Average(r => r.Score) : 0;

            return new UserStatsModel
            {
                TotalRequests = totalRequests,
                CompletedDeliveries = completedDeliveries,
                ActiveTrips = activeTrips,
                TotalEarnings = totalEarnings,
                AverageRating = averageRating,
                TotalRatings = ratings.Count
            };
        }

        public async Task<IEnumerable<UserRatingModel>> GetUserRatingsAsync(string userId)
        {
            return await _context.Ratings
                .Where(r => r.ToUserId == userId)
                .Join(_context.Users, r => r.FromUserId, u => u.Id, (r, u) => new { r, u })
                .Select(x => new UserRatingModel
                {
                    Id = x.r.Id.ToString(),
                    FromUserName = x.u.FirstName + " " + x.u.LastName,
                    RoleContext = x.r.RoleContext,
                    Rating = x.r.Score,
                    Comment = x.r.Comment,
                    CreatedAt = x.r.CreatedAt
                })
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Builds a formatted address string from address components.
        /// </summary>
        private string BuildAddressString(string? line1, string? line2, string? city, string? country, string? postalCode)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(line1))
                parts.Add(line1);

            if (!string.IsNullOrWhiteSpace(line2))
                parts.Add(line2);

            if (!string.IsNullOrWhiteSpace(city))
                parts.Add(city);

            if (!string.IsNullOrWhiteSpace(country))
                parts.Add(country);

            if (!string.IsNullOrWhiteSpace(postalCode))
                parts.Add(postalCode);

            return parts.Any() ? string.Join(", ", parts) : "N/A";
        }
    }
}
