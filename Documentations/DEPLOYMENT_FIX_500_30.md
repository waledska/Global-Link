# ASP.NET Core Deployment Fix Guide - HTTP Error 500.30

## Root Cause Analysis

Your `HTTP Error 500.30 - ASP.NET Core app failed to start` is caused by:

### 1. **Wrong .NET Version** (CRITICAL)
- ❌ You published with: `dotnet publish -c Release -f net7.0`
- ✅ Your project targets: `net6.0` (per .csproj)
- **Fix**: Republish WITHOUT the `-f net7.0` flag or install .NET 7 runtime on server

### 2. **Hardcoded localhost SQL Connection** (CRITICAL)
```json
"defaultConnection": "Server=localhost,1433;Database=GlobalLinkDb;User Id=sa;Password=YourPassword123;..."
```
- This points to your LOCAL machine, not the hosted server
- The server cannot connect to `localhost` from there

### 3. **Hardcoded ngrok URL** (CRITICAL)
```json
"BaseUrl": "https://unceriferous-eda-nonseasonally.ngrok-free.dev"
```
- Ngrok URLs expire and are temporary
- This breaks CORS, JWT validation, and API endpoints

---

## Solution Steps

### Step 1: Republish with Correct .NET Version
```bash
cd /Users/a/Desktop/GraduationProject/globalLinkProjectByCursor/globalLink
dotnet clean
dotnet restore
dotnet publish -c Release -o ~/Desktop/globalLink_publish
```
**Remove the `-f net7.0` flag** — it will use `net6.0` from your .csproj automatically.

### Step 2: Update Configuration for Production
The `appsettings.Production.json` file has been created in your project. You must configure:

**Replace these values:**
```json
{
  "ConnectionStrings": {
    "defaultConnection": "Server=YOUR_HOSTED_SQL_SERVER_ADDRESS;Database=GlobalLinkDb;User Id=YOUR_SQL_USERNAME;Password=YOUR_SQL_PASSWORD;Encrypt=true;TrustServerCertificate=false;"
  },
  "BaseUrl": "https://admin.monsterasp.net"
}
```

**How to get your connection string:**
- Contact your hosting provider (they should give you a SQL Server connection string)
- It typically looks like: `Server=tcp:sqlserver.database.windows.net,1433;Initial Catalog=YourDatabase;...`
- Use `Encrypt=true;TrustServerCertificate=false;` for production

### Step 3: Update appsettings.Production.json
Edit `/globalLink/appsettings.Production.json` and set:
- `defaultConnection`: Your hosted SQL Server address & credentials
- `BaseUrl`: `https://admin.monsterasp.net` (or your actual domain)
- Database name, username, password

### Step 4: Upload Published Files
1. Delete old files from `wwwroot` on the hosting server
2. Copy **all contents** from `~/Desktop/globalLink_publish` to `wwwroot`
3. Include `appsettings.Production.json` in the root folder

### Step 5: Verify Server Environment
On your hosting control panel:
- ✅ Ensure **.NET 6 runtime** is installed (check if you see an option to select/install runtime)
- ✅ Set **ASPNETCORE_ENVIRONMENT** to `Production` (some hosts have a settings panel for this)
- ✅ Ensure **SQL Server access** is allowed from your hosting IP

### Step 6: Check Logs (Critical!)
Ask your hosting provider to show you:
1. **Application Event Log** (Windows Server logs)
2. **stdout logs** for ASP.NET Core
3. **Database connection errors**

Common log locations:
- `C:\home\site\LogFiles\Application\` (IIS)
- Check hosting control panel → Logs section

---

## Program.cs Configuration Review

Your `Program.cs` uses:
```csharp
var connectionString = builder.Configuration.GetConnectionString("defaultConnection");
```

This correctly reads from `appsettings.json` and `appsettings.Production.json` (auto-selected by ASP.NET Core based on `ASPNETCORE_ENVIRONMENT`).

**Key settings that are correct:**
- ✅ Database migration runs automatically on startup: `db.Database.Migrate();`
- ✅ Admin user seeding works
- ✅ ForwardedHeaders configured for reverse proxy
- ✅ CORS configured for your frontends
- ⚠️ `RequireHttpsMetadata = false` is OK for testing, set to `true` in production

---

## Testing After Deployment

1. **Test basic connectivity:**
   ```
   https://admin.monsterasp.net/swagger/index.html
   ```
   Should show Swagger UI

2. **Test health check:**
   ```
   curl https://admin.monsterasp.net/api/health
   ```
   (If you have a health endpoint)

3. **Test database:**
   ```
   https://admin.monsterasp.net/api/Auth/send-otp-registration
   ```
   Should return valid response (not 500)

---

## Additional Recommendations

1. **Enable detailed error logging** in Production to diagnose issues:
   ```json
   "Logging": {
     "LogLevel": {
       "Default": "Information",
       "Microsoft.EntityFrameworkCore": "Information"
     }
   }
   ```

2. **Create a health endpoint** for monitoring:
   ```csharp
   app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
   ```

3. **Set up HTTPS redirect** properly:
   ```csharp
   if (!app.Environment.IsDevelopment())
   {
       app.UseHttpsRedirection();
   }
   ```

---

## Quick Checklist

- [ ] Correct .NET 6 runtime installed on server
- [ ] `appsettings.Production.json` uploaded with real SQL connection string
- [ ] `ASPNETCORE_ENVIRONMENT=Production` set on hosting panel
- [ ] Files from publish folder (not source code) uploaded to `wwwroot`
- [ ] Database migrations can run (server can access SQL Server)
- [ ] Swagger loads at `/swagger/index.html`

---

## Contact Hosting Support

If you still get 500.30 after these steps, provide them:
1. Full error from Application Event Log
2. stdout output from app startup
3. Confirmation that .NET 6 is installed
4. Database connectivity test result
