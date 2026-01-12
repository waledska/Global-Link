using globalLink.DataAndContext;
using globalLink.DataAndContext.ModelsForIdentity;
using globalLink.DataAndContext.ModelsForProject;
using globalLink.Helpers;
using globalLink.middlewares;
using globalLink.Services;
using Microsoft.AspNetCore.HttpOverrides;


using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// --------------------------- Logging ---------------------------
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// --------------------------- Options binding ---------------------------
builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));
builder.Services.Configure<usedDataForEmailSender>(builder.Configuration.GetSection("usedDataForEmailSender"));
builder.Services.Configure<AmountOfTimeUserAbleToCancellOrder>(builder.Configuration.GetSection("AmountOfTimeUserAbleToCancellOrder"));

// --------------------------- DbContext ---------------------------
// [UPDATE] Ensure this matches your actual DbContext class name:
var connectionString = builder.Configuration.GetConnectionString("defaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// --------------------------- Identity ---------------------------
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(opt =>
    {
        opt.User.RequireUniqueEmail = true;
        opt.Password.RequiredLength = 8;
        opt.Password.RequireDigit = true;
        opt.Password.RequireLowercase = true;
        opt.Password.RequireUppercase = false;
        opt.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// --------------------------- Custom services ---------------------------
// [UPDATE] Token service to mint JWT with DB-backed claims
builder.Services.AddScoped<ITokenService, TokenService>();

// [UPDATE] Needed by your JwtMiddleware (blacklist checker)
builder.Services.AddScoped<IAuthService, AuthService>();

// [NEW] GlobalLink Services
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
builder.Services.AddScoped<IBuyerRequestService, BuyerRequestService>();
builder.Services.AddScoped<ITravelerTripService, TravelerTripService>();
builder.Services.AddScoped<IOfferService, OfferService>();
builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IRatingService, RatingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IAIIntegrationService, AIIntegrationService>();
builder.Services.AddHttpClient<AIIntegrationService>();

builder.Services.AddScoped<ITransferPhotosToPathWithStoreService, TransferPhotosToPathWithStoreService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<IUrlHelperService, UrlHelperService>();
builder.Services.AddScoped<IStoredFileService, StoredFileService>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

// --------------------------- JWT Auth ---------------------------
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(o =>
{
    o.RequireHttpsMetadata = !builder.Environment.IsDevelopment(); // true in Production, false in Development
    o.SaveToken = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!))
    };

    // [NEW] Enable JWT authentication for SignalR
    // SignalR sends the token via query string instead of Authorization header
    o.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            // If the request is for our SignalR hub and has a token
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chatHub"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// --------------------------- Policies (claims-based) ---------------------------
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("BuyerEnabled", policy => policy.RequireAssertion(ctx =>
        ctx.User.HasClaim("BuyerEnabled", "true")
        && !ctx.User.HasClaim("Status", "Suspended")));

    options.AddPolicy("TravelerEnabled", policy => policy.RequireAssertion(ctx =>
        ctx.User.HasClaim("TravelerEnabled", "true")
        && !ctx.User.HasClaim("Status", "Suspended")));
});

// --------------------------- Tokens lifespan (OTP, etc.) ---------------------------
builder.Services.Configure<DataProtectionTokenProviderOptions>(op =>
{
    op.TokenLifespan = TimeSpan.FromHours(1);
});

// --------------------------- Controllers & JSON ---------------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
        options.JsonSerializerOptions.WriteIndented = true;
        // Serialize enums as strings instead of numbers
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// --------------------------- CORS (configured for SignalR with credentials) ---------------------------
// Get BaseUrl from appsettings.json for ngrok support
var baseUrl = builder.Configuration["BaseUrl"];
var frontendUrl = builder.Configuration["FrontendUrl"] ?? "https://global-link-bbqs1b5pi-hypershadic839-2638s-projects.vercel.app";

// Get additional frontend URLs from configuration
var additionalFrontendUrls = builder.Configuration.GetSection("AdditionalFrontendUrls").Get<List<string>>() ?? new List<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        // SignalR requires AllowCredentials, which cannot be used with AllowAnyOrigin
        // So we specify allowed origins explicitly
        var origins = new List<string>
        {
            frontendUrl,                            // Primary Vercel frontend URL
            "https://global-link-two.vercel.app",   // Additional Vercel frontend URL (explicitly secured)
            "http://localhost:3000",                // React default
            "http://localhost:5173",                // Vite default
            "http://localhost:4200"                 // Angular default
        };

        // Add additional frontend URLs from configuration
        foreach (var url in additionalFrontendUrls)
        {
            if (!string.IsNullOrWhiteSpace(url) && !origins.Contains(url))
            {
                origins.Add(url);
            }
        }

        // Add ngrok URL if configured
        if (!string.IsNullOrEmpty(baseUrl))
        {
            origins.Add(baseUrl);
        }

        policy.WithOrigins(origins.ToArray())
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();                  // Required for SignalR with auth
    });
});

// [NEW] SignalR for real-time chat with detailed errors for debugging
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true; // Helpful for debugging
});

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();

// --------------------------- Swagger + Bearer ---------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "GlobalLink API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// --------------------------- Auto-migrate + seed ---------------------------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    try
    {
        await SeedRolesAndAdminAsync(services); // [UPDATE] seed ONLY Admin role + admin user
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error seeding admin.");
    }
}

// --------------------------- Pipeline ---------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

// --------------------------- Security Headers (to establish trust and prevent false positives) ---------------------------
app.Use(async (context, next) =>
{
    // Add security headers to help establish trust with browsers and prevent false positive warnings
    if (!context.Response.Headers.ContainsKey("X-Content-Type-Options"))
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";

    if (!context.Response.Headers.ContainsKey("X-Frame-Options"))
        context.Response.Headers["X-Frame-Options"] = "DENY";

    if (!context.Response.Headers.ContainsKey("X-XSS-Protection"))
        context.Response.Headers["X-XSS-Protection"] = "1; mode=block";

    if (!context.Response.Headers.ContainsKey("Referrer-Policy"))
        context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

    if (!context.Response.Headers.ContainsKey("Permissions-Policy"))
        context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";

    // Content Security Policy - helps establish legitimacy
    if (!context.Response.Headers.ContainsKey("Content-Security-Policy"))
    {
        var allowedOrigins = new List<string>
        {
            "https://global-link-bbqs1b5pi-hypershadic839-2638s-projects.vercel.app",
            "https://global-link-two.vercel.app"
        };
        var csp = $"default-src 'self'; script-src 'self' 'unsafe-inline' 'unsafe-eval'; style-src 'self' 'unsafe-inline'; img-src 'self' data: https:; font-src 'self' data:; connect-src 'self' {string.Join(" ", allowedOrigins)}; frame-ancestors 'none';";
        context.Response.Headers["Content-Security-Policy"] = csp;
    }

    await next();
});

// NOTE: Static file serving for Images and Attachments is REMOVED.
// Files are now served by FileServingController endpoints:
// GET /Images/{fileName} and GET /Attachments/{fileName}
// which retrieve files from the StoredFiles database table.
// This maintains the same URL structure while storing files in the database.

app.UseRouting();

app.UseCors("AllowAll"); // ✅ Add here — before authentication & authorization

app.UseAuthentication();
app.UseAuthorization();

// keep your custom JWT blacklist check
app.UseMiddleware<JwtMiddleware>();

app.MapControllers();

// [NEW] SignalR Hub mapping
app.MapHub<globalLink.Hubs.ChatHub>("/chatHub");

app.Run();


// --------------------------- Seeding ---------------------------
static async Task SeedRolesAndAdminAsync(IServiceProvider sp)
{
    var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

    // Create all roles you’ll assign anywhere in the app:
    string[] roles = { "Admin", "User" };
    foreach (var r in roles)
    {
        if (!await roleManager.RoleExistsAsync(r))
            await roleManager.CreateAsync(new IdentityRole(r));
    }

    // Seed admin user (example)
    const string adminEmail = "admin@globallink.local";
    var admin = await userManager.FindByEmailAsync(adminEmail);
    if (admin is null)
    {
        admin = new ApplicationUser
        {
            UserName = "admin",
            Email = adminEmail,
            EmailConfirmed = true,
            FirstName = "Global",
            LastName = "Admin",
            IsBuyerEnabled = true,
            IsTravelerEnabled = true,
            Status = "Active",
            ActiveMode = "Buyer",
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        var res = await userManager.CreateAsync(admin, "Admin!23456");
        if (!res.Succeeded)
            throw new Exception(string.Join(", ", res.Errors.Select(e => e.Description)));
    }

    // Ensure admin has at least Admin role
    if (!await userManager.IsInRoleAsync(admin, "Admin"))
        await userManager.AddToRoleAsync(admin, "Admin");
}

