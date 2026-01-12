using globalLink.DataAndContext.ModelsForIdentity;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.Helpers;
using globalLink.vModels;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using globalLink.DataAndContext;
using System.Collections.Concurrent;
using globalLink.EmailForms;

namespace globalLink.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JWT _jwt;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMemoryCache _memoryCache;
        private readonly IEmailSender _emailSender;
        private readonly ITransferPhotosToPathWithStoreService _transferPhotosToPath;
        private readonly ApplicationDbContext _context;
        private readonly IAIIntegrationService _aiService;
        private readonly IUrlHelperService _urlHelper;

        // Thread-safe blacklist
        private static readonly ConcurrentDictionary<string, bool> _blacklistedTokens = new();

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<JWT> jwtOptions,
            IHttpContextAccessor httpContextAccessor,
            IMemoryCache memoryCache,
            IEmailSender emailSender,
            ITransferPhotosToPathWithStoreService transferPhotosToPath,
            ApplicationDbContext context,
            IAIIntegrationService aiService,
            IUrlHelperService urlHelper
        )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwt = jwtOptions.Value;
            _httpContextAccessor = httpContextAccessor;
            _memoryCache = memoryCache;
            _transferPhotosToPath = transferPhotosToPath;
            _context = context;
            _aiService = aiService;
            _urlHelper = urlHelper;
            _emailSender = emailSender;
        }

        public string getUserId()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst("uid")?.Value;
            return userId ?? "";
        }

        // ---------------- LOGIN ----------------
        public async Task<AuthResultModel> LoginAsync(LoginModel model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email.ToLower());
                if (user == null)
                    return new AuthResultModel { IsSuccess = false, Message = "Invalid email or password" };

                if (!await _userManager.CheckPasswordAsync(user, model.Password))
                    return new AuthResultModel { IsSuccess = false, Message = "Invalid email or password" };

                if (!user.EmailConfirmed)
                    return new AuthResultModel { IsSuccess = false, Message = "Please confirm your email before logging in" };

                if (user.IsDeleted)
                    return new AuthResultModel { IsSuccess = false, Message = "Account has been deactivated" };

                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                var token = await CreateJwtTokenAsync(user);
                return new AuthResultModel
                {
                    IsSuccess = true,
                    Message = "Login successful",
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                    User = new UserProfileModel
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email!,
                        PhoneNumber = user.PhoneNumber,
                        AvatarUrl = _urlHelper.GetFullUrl(user.AvatarUrl),
                        IsBuyerEnabled = user.IsBuyerEnabled,
                        IsTravelerEnabled = user.IsTravelerEnabled,
                        ActiveMode = user.ActiveMode ?? "Buyer",
                        Status = user.Status,
                        CreatedAt = user.CreatedAt,
                        LastLoginAt = user.LastLoginAt,
                        IsEmailConfirmed = user.EmailConfirmed
                    }
                };
            }
            catch (Exception ex)
            {
                return new AuthResultModel { IsSuccess = false, Message = ex.Message };
            }
        }

        // ---------------- LOGOUT ----------------
        public async Task<string> LogoutAsync()
        {
            try
            {
                var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"]
                    .FirstOrDefault()?.Split(" ").Last();

                if (!string.IsNullOrEmpty(token))
                    BlacklistToken(token);

                return "Logout successful";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // ---------------- REGISTRATION ----------------
        public async Task<OtpResultModel> SendOtpForRegistrationAsync(SendOtpModel model)
        {
            try
            {
                var existingUser = await _userManager.FindByEmailAsync(model.Email.ToLower());
                if (existingUser != null)
                    return new OtpResultModel { IsSuccess = false, Message = "User with this email already exists" };

                var otp = generateOtp();
                var cacheKey = $"registration_otp_{model.Email.ToLower()}";
                var expiresAt = DateTime.UtcNow.AddMinutes(10);

                _memoryCache.Set(cacheKey, otp, TimeSpan.FromMinutes(10));
                await sendOtpToUserAsync(model.Email, otp, "Registration");

                return new OtpResultModel
                {
                    IsSuccess = true,
                    Message = "OTP sent successfully to your email",
                    Otp = otp,
                    ExpiresAt = expiresAt
                };
            }
            catch (Exception ex)
            {
                return new OtpResultModel { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<AuthResultModel> RegisterBuyerAsync(RegisterBuyerModel model)
        {
            try
            {
                // 1️⃣ Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(model.Email.ToLower());
                if (existingUser != null)
                    return new AuthResultModel { IsSuccess = false, Message = "User with this email already exists" };

                // 2️⃣ Validate OTP
                if (!await IsValidOtpForUserAsync(model.Email, model.OtpForEmailConfirmation, "registration"))
                    return new AuthResultModel { IsSuccess = false, Message = "Invalid or expired OTP" };

                // 3️⃣ Password match validation
                if (model.Password != model.ConfirmPassword)
                    return new AuthResultModel { IsSuccess = false, Message = "Passwords do not match" };

                // 4️⃣ Create new user
                var user = new ApplicationUser
                {
                    UserName = model.Email.ToLower(),
                    Email = model.Email.ToLower(),
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber,
                    EmailConfirmed = false, // will confirm properly below
                    IsBuyerEnabled = true,
                    IsTravelerEnabled = false,
                    ActiveMode = "Buyer",
                    Status = "Active",
                    LastLoginAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                {
                    return new AuthResultModel
                    {
                        IsSuccess = false,
                        Message = "Registration failed",
                        Errors = result.Errors.Select(e => e.Description).ToArray()
                    };
                }

                // 5️⃣ Confirm email using Identity’s internal flow (persisted properly)
                var confirmToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var confirmResult = await _userManager.ConfirmEmailAsync(user, confirmToken);
                if (!confirmResult.Succeeded)
                {
                    return new AuthResultModel
                    {
                        IsSuccess = false,
                        Message = "Failed to confirm email automatically",
                        Errors = confirmResult.Errors.Select(e => e.Description).ToArray()
                    };
                }

                // 6️⃣ Assign role
                await _userManager.AddToRoleAsync(user, "User");

                // 7️⃣ Add address (save once)
                if (!string.IsNullOrEmpty(model.Address))
                {
                    _context.UserAddresses.Add(new UserAddress
                    {
                        UserId = user.Id,
                        Address = model.Address ?? "Not specified",
                        City = model.City ?? "Unknown",
                        Country = model.Country ?? "Unknown",
                        IsDefault = true
                    });

                    await _context.SaveChangesAsync();
                }

                // 8️⃣ Consume OTP (remove from cache)
                await UseOtpForUserAsync(model.Email, model.OtpForEmailConfirmation, "registration");

                // 9️⃣ Refresh user state from DB to ensure EmailConfirmed is true
                var refreshedUser = await _userManager.FindByIdAsync(user.Id);

                // 🔟 Generate JWT token
                var token = await CreateJwtTokenAsync(refreshedUser);

                // ✅ Return success response
                return new AuthResultModel
                {
                    IsSuccess = true,
                    Message = "Buyer registration successful",
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                    User = new UserProfileModel
                    {
                        Id = refreshedUser.Id,
                        FirstName = refreshedUser.FirstName,
                        LastName = refreshedUser.LastName,
                        Email = refreshedUser.Email!,
                        PhoneNumber = refreshedUser.PhoneNumber,
                        AvatarUrl = _urlHelper.GetFullUrl(refreshedUser.AvatarUrl),
                        IsBuyerEnabled = refreshedUser.IsBuyerEnabled,
                        IsTravelerEnabled = refreshedUser.IsTravelerEnabled,
                        ActiveMode = refreshedUser.ActiveMode ?? "Buyer",
                        Status = refreshedUser.Status,
                        CreatedAt = refreshedUser.CreatedAt,
                        LastLoginAt = refreshedUser.LastLoginAt,
                        IsEmailConfirmed = refreshedUser.EmailConfirmed
                    }
                };
            }
            catch (Exception ex)
            {
                return new AuthResultModel { IsSuccess = false, Message = ex.Message };
            }
        }



        public async Task<AuthResultModel> RegisterTravelerAsync(RegisterTravelerModel model)
        {
            string? identityCardPath = null;
            string? passportPath = null;
            string? userPhotoPath = null;

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 🧩 1. Validate OTP
                if (!await IsValidOtpForUserAsync(model.Email, model.OtpForEmailConfirmation, "registration"))
                    return new AuthResultModel { IsSuccess = false, Message = "Invalid or expired OTP" };

                // 🧩 2. Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(model.Email.ToLower());
                if (existingUser != null)
                    return new AuthResultModel { IsSuccess = false, Message = "User with this email already exists" };

                // 🧩 3. Check passwords match
                if (model.Password != model.ConfirmPassword)
                    return new AuthResultModel { IsSuccess = false, Message = "Passwords do not match" };

                // 🧩 4. Upload images safely
                var uploadErrors = new List<string>();

                async Task<string?> TryUploadAsync(IFormFile? file, string label)
                {
                    if (file == null || file.Length == 0)
                        return null;

                    var path = await _transferPhotosToPath.GetPhotoPathAsync(file);
                    if (string.IsNullOrWhiteSpace(path) || path.StartsWith("error"))
                    {
                        uploadErrors.Add($"{label} upload failed");
                        return null;
                    }
                    return path;
                }

                identityCardPath = await TryUploadAsync(model.IdentityCardImage, "Identity card image");
                passportPath = await TryUploadAsync(model.PassportImage, "Passport image");
                userPhotoPath = await TryUploadAsync(model.UserPhoto, "User photo");

                // Validate all required images were uploaded successfully
                if (uploadErrors.Any() || identityCardPath == null || passportPath == null || userPhotoPath == null)
                {
                    await CleanupUploads(identityCardPath, passportPath, userPhotoPath);
                    return new AuthResultModel
                    {
                        IsSuccess = false,
                        Message = uploadErrors.Any() 
                            ? "Image upload failed: " + string.Join(", ", uploadErrors)
                            : "All images (Identity Card, Passport, User Photo) are required"
                    };
                }

                // 🧩 5. Create user
                var user = new ApplicationUser
                {
                    UserName = model.Email.ToLower(),
                    Email = model.Email.ToLower(),
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber,
                    AvatarUrl = userPhotoPath, // Set avatar URL from uploaded user photo
                    EmailConfirmed = true,
                    IsBuyerEnabled = true,
                    IsTravelerEnabled = true,
                    ActiveMode = "Traveler",
                    Status = "Active",
                    LastLoginAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                {
                    await CleanupUploads(identityCardPath, passportPath, userPhotoPath);
                    return new AuthResultModel
                    {
                        IsSuccess = false,
                        Message = "Registration failed",
                        Errors = result.Errors.Select(e => e.Description).ToArray()
                    };
                }

                await _userManager.AddToRoleAsync(user, "User");

                // 🧩 6. Save address if provided
                if (!string.IsNullOrEmpty(model.Address))
                {
                    _context.UserAddresses.Add(new UserAddress
                    {
                        UserId = user.Id,
                        Address = model.Address,
                        City = model.City ?? "Unknown",
                        Country = model.Country ?? "Unknown",
                        IsDefault = true
                    });
                }

                // 🧩 7. Save identity documents (all three images)
                // Note: AI verification will be implemented in the future
                var docs = new List<UserIdentityDoc>
                {
                    new UserIdentityDoc
                    {
                        UserId = user.Id,
                        DocumentType = "IdentityCard",
                        FrontImageUrl = identityCardPath,
                        Status = "Pending", // Will be verified by AI in the future
                        IsVerified = false,
                        Notes = "Awaiting AI verification"
                    },
                    new UserIdentityDoc
                    {
                        UserId = user.Id,
                        DocumentType = "Passport",
                        FrontImageUrl = passportPath,
                        Status = "Pending", // Will be verified by AI in the future
                        IsVerified = false,
                        Notes = "Awaiting AI verification"
                    },
                    new UserIdentityDoc
                    {
                        UserId = user.Id,
                        DocumentType = "UserPhoto",
                        FrontImageUrl = userPhotoPath,
                        Status = "Pending", // Will be used for face matching in the future
                        IsVerified = false,
                        Notes = "For face matching verification"
                    }
                };

                await _context.UserIdentityDocs.AddRangeAsync(docs);

                // 🧩 8. Commit all DB changes safely
                try
                {
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception dbEx)
                {
                    await transaction.RollbackAsync();
                    await CleanupUploads(identityCardPath, passportPath, userPhotoPath);

                    return new AuthResultModel
                    {
                        IsSuccess = false,
                        Message = $"Database save failed: {dbEx.InnerException?.Message ?? dbEx.Message}"
                    };
                }

                // 🧩 9. Clean OTP after successful registration
                await UseOtpForUserAsync(model.Email, model.OtpForEmailConfirmation, "registration");

                // 🧩 10. Generate JWT token
                var token = await CreateJwtTokenAsync(user);

                // Fetch saved identity docs to return in response
                var savedDocs = await _context.UserIdentityDocs
                    .Where(d => d.UserId == user.Id)
                    .Select(d => new UserIdentityDocModel
                    {
                        Id = d.Id.ToString(),
                        DocumentType = d.DocumentType,
                        DocumentNumber = d.DocumentNumber,
                        FrontImageUrl = _urlHelper.GetFullUrl(d.FrontImageUrl),
                        BackImageUrl = _urlHelper.GetFullUrl(d.BackImageUrl),
                        Status = d.Status,
                        CreatedAt = d.CreatedAt
                    })
                    .ToListAsync();

                return new AuthResultModel
                {
                    IsSuccess = true,
                    Message = "Traveler registration successful",
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                    User = new UserProfileModel
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email!,
                        PhoneNumber = user.PhoneNumber,
                        AvatarUrl = _urlHelper.GetFullUrl(userPhotoPath),
                        IsBuyerEnabled = user.IsBuyerEnabled,
                        IsTravelerEnabled = user.IsTravelerEnabled,
                        ActiveMode = user.ActiveMode,
                        Status = user.Status,
                        CreatedAt = user.CreatedAt,
                        LastLoginAt = user.LastLoginAt,
                        IsEmailConfirmed = user.EmailConfirmed,
                        IdentityDocs = savedDocs
                    }
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await CleanupUploads(identityCardPath, passportPath, userPhotoPath);
                return new AuthResultModel { IsSuccess = false, Message = $"Unexpected error: {ex.Message}" };
            }
        }

        /// <summary>
        /// Deletes all uploaded files safely.
        /// </summary>
        private async Task CleanupUploads(params string?[] paths)
        {
            foreach (var path in paths.Where(p => p != null))
            {
                try { await _transferPhotosToPath.DeleteFileAsync(path!); }
                catch { /* swallow cleanup errors safely */ }
            }
        }


        // ---------------- PASSWORD RESET ----------------
        public async Task<OtpResultModel> SendOtpForPasswordResetAsync(SendOtpModel model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email.ToLower());
                if (user == null)
                    return new OtpResultModel { IsSuccess = false, Message = "User not found" };

                var otp = generateOtp();
                var cacheKey = $"reset_password_otp_{model.Email.ToLower()}";
                _memoryCache.Set(cacheKey, otp, TimeSpan.FromMinutes(10));
                await sendOtpToUserAsync(model.Email, otp, "Password Reset");

                return new OtpResultModel
                {
                    IsSuccess = true,
                    Message = "OTP sent successfully",
                    Otp = otp,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(10)
                };
            }
            catch (Exception ex)
            {
                return new OtpResultModel { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<string> ResetPasswordAsync(ResetPasswordModel model)
        {
            try
            {
                if (!await IsValidOtpForUserAsync(model.Email, model.Otp, "reset_password"))
                    return "Invalid or expired OTP";

                if (model.NewPassword != model.ConfirmNewPassword)
                    return "Passwords do not match";

                var user = await _userManager.FindByEmailAsync(model.Email.ToLower());
                if (user == null)
                    return "User not found";

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                if (!result.Succeeded)
                    return string.Join(", ", result.Errors.Select(e => e.Description));

                await UseOtpForUserAsync(model.Email, model.Otp, "reset_password");
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // ---------------- ROLES ----------------
        public async Task<string> AddRoleAdminToUserAsync(string userEmail)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(userEmail.ToLower());
                if (user == null) return "User not found";
                await _userManager.AddToRoleAsync(user, "Admin");
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> RemoveRoleAdminFromUserAsync(string userEmail)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(userEmail.ToLower());
                if (user == null) return "User not found";
                await _userManager.RemoveFromRoleAsync(user, "Admin");
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<IList<string>> GetUserRolesAsync(string userEmail)
        {
            var user = await _userManager.FindByEmailAsync(userEmail.ToLower());
            if (user == null) return new List<string>();
            return await _userManager.GetRolesAsync(user);
        }

        // ---------------- TOKEN + OTP HELPERS ----------------
        public void BlacklistToken(string token) => _blacklistedTokens.TryAdd(token, true);
        public bool IsTokenBlacklisted(string token) => _blacklistedTokens.ContainsKey(token);

        private string generateOtp() => new Random().Next(100000, 999999).ToString();

        private async Task sendOtpToUserAsync(string email, string otp, string purpose)
        {
            var subject = purpose == "Registration" ? "Email Verification - GlobalLink" : "Password Reset - GlobalLink";
            var message = GenerateMail.GenerateOtpEmail(otp, purpose);
            await _emailSender.SendEmailAsync(email, subject, message);
        }

        private async Task<bool> IsValidOtpForUserAsync(string email, string otp, string purpose)
        {
            var cacheKey = $"{purpose.ToLower()}_otp_{email.ToLower()}";
            return _memoryCache.Get<string>(cacheKey) == otp;
        }

        private async Task UseOtpForUserAsync(string email, string otp, string purpose)
        {
            var cacheKey = $"{purpose.ToLower()}_otp_{email.ToLower()}";
            _memoryCache.Remove(cacheKey);
        }

        private async Task<string> CreateJwtTokenAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new Claim("uid", user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
