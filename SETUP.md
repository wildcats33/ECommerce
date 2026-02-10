# Setup & Deployment Guide

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Initial Setup](#initial-setup)
3. [Backend Setup](#backend-setup)
4. [Frontend Setup](#frontend-setup)
5. [Database Setup](#database-setup)
6. [Running the Application](#running-the-application)
7. [Testing](#testing)
8. [Troubleshooting](#troubleshooting)
9. [Production Deployment](#production-deployment)

## Prerequisites

### Required Software

| Software | Minimum Version | Download Link |
|----------|----------------|---------------|
| Node.js | 18.0.0 | https://nodejs.org/ |
| npm | 9.0.0 | (included with Node.js) |
| .NET SDK | 8.0.0 | https://dotnet.microsoft.com/download |
| SQL Server | 2019 or LocalDB | https://www.microsoft.com/sql-server |
| Git | 2.30.0 | https://git-scm.com/ |

### Optional Software

| Software | Purpose | Download Link |
|----------|---------|---------------|
| Visual Studio 2022 | Backend IDE | https://visualstudio.microsoft.com/ |
| VS Code | Frontend IDE | https://code.visualstudio.com/ |
| SQL Server Management Studio | Database management | https://docs.microsoft.com/sql/ssms |
| Postman | API testing | https://www.postman.com/ |
| Apache JMeter | Performance testing | https://jmeter.apache.org/ |

### Verify Installation

```bash
# Check Node.js
node --version
# Expected: v18.0.0 or higher

# Check npm
npm --version
# Expected: 9.0.0 or higher

# Check .NET
dotnet --version
# Expected: 8.0.0 or higher

# Check SQL Server (Windows)
sqlcmd -?
# Should display help information
```

## Initial Setup

### 1. Clone or Navigate to Repository

```bash
cd d:\Code\Experiments\ECommerce
```

### 2. Project Structure Verification

Ensure you have the following structure:
```
ECommerce/
├── backend/
│   ├── ApparelStore.API/
│   ├── ApparelStore.Core/
│   ├── ApparelStore.Infrastructure/
│   ├── ApparelStore.Tests/
│   └── ApparelStore.sln
├── frontend/
│   ├── src/
│   ├── package.json
│   └── vite.config.ts
├── e2e-tests/
│   ├── tests/
│   ├── package.json
│   └── playwright.config.ts
└── performance-tests/
    ├── load-test.jmx
    └── README.md
```

## Backend Setup

### Step 1: Navigate to Backend Directory

```bash
cd backend
```

### Step 2: Restore NuGet Packages

```bash
dotnet restore ApparelStore.sln
```

**Expected Output:**
```
Restore completed in X.XXs for...
```

### Step 3: Build Solution

```bash
dotnet build ApparelStore.sln
```

**Expected Output:**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

**Common Issues:**
- ❌ **Error**: "SDK not found" → Install .NET 8.0 SDK
- ❌ **Error**: Missing packages → Run `dotnet restore` again

### Step 4: Configure Database Connection

**Option A: Use LocalDB (Default - Recommended for Development)**

No changes needed. The default connection string uses LocalDB:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ApparelStoreDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

**Option B: Use SQL Server Express/Full**

Edit `backend/ApparelStore.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ApparelStoreDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

**Option C: Use SQL Server with Authentication**

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ApparelStoreDb;User Id=your_user;Password=your_password;MultipleActiveResultSets=true"
}
```

### Step 5: Update JWT Configuration (Optional)

Edit `backend/ApparelStore.API/appsettings.json`:
```json
"Jwt": {
  "Key": "YourSuperSecretKeyHere_MustBe32CharactersOrMore",
  "Issuer": "ApparelStoreAPI",
  "Audience": "ApparelStoreClient",
  "ExpirationDays": 7
}
```

⚠️ **Security Note**: Change the key in production!

### Step 6: Apply Database Migrations

**Create Initial Migration (if not exists):**
```bash
cd ApparelStore.API
dotnet ef migrations add InitialCreate
```

**Update Database:**
```bash
dotnet ef database update
```

**Expected Output:**
```
Applying migration '20240207_InitialCreate'.
Done.
```

**Verify Database Creation:**
```bash
# Connect to database
sqlcmd -S "(localdb)\mssqllocaldb" -d ApparelStoreDb -Q "SELECT COUNT(*) FROM Products"
```

### Step 7: Seed Sample Data (Optional but Recommended)

The database seeder runs automatically on first startup. To manually seed:

Edit `Program.cs` and ensure seeding is enabled:
```csharp
// Seed data
await DataSeeder.SeedDataAsync(context);
```

First run will create:
- 500 products
- 100 users
- 10 categories
- 1000+ reviews
- 200 addresses

### Step 8: Run Backend API

```bash
cd ApparelStore.API
dotnet run
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

**Verify API is Running:**

Open browser to: `http://localhost:5000/api/products`

You should see JSON response with products.

### Backend Environment Variables (Optional)

Create `appsettings.Development.json` (git-ignored):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your Development Connection String"
  },
  "Jwt": {
    "Key": "Your Development JWT Key"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## Frontend Setup

### Step 1: Navigate to Frontend Directory

```bash
cd frontend
```

### Step 2: Install Dependencies

```bash
npm install
```

**Expected Output:**
```
added 568 packages in XXs
```

**Common Issues:**
- ❌ **Error**: "Cannot find module" → Delete `node_modules` and run `npm install` again
- ❌ **WARN**: Deprecated packages → Safe to ignore for now

### Step 3: Configure Environment Variables

**Create `.env` file:**
```bash
# Copy example file
copy .env.example .env
```

**Edit `.env`:**
```env
VITE_API_URL=http://localhost:5000
```

### Step 4: Run Development Server

```bash
npm run dev
```

**Expected Output:**
```
  VITE v5.4.21  ready in XXX ms

  ➜  Local:   http://localhost:3000/
  ➜  Network: use --host to expose
  ➜  press h + enter to show help
```

**Verify Frontend is Running:**

Open browser to: `http://localhost:3000`

You should see the Apparel Store homepage.

### Frontend Build for Production

```bash
npm run build
```

**Expected Output:**
```
vite v5.4.21 building for production...
✓ XXX modules transformed.
dist/index.html                   0.XX kB
dist/assets/index-XXXXX.css      XX.XX kB
dist/assets/index-XXXXX.js      XXX.XX kB
✓ built in X.XXs
```

Output folder: `frontend/dist/`

## Database Setup

### Option 1: Automatic Setup (Recommended)

The application automatically creates and seeds the database on first run.

### Option 2: Manual Setup

#### Create Database Manually

```sql
-- Connect to SQL Server
sqlcmd -S "(localdb)\mssqllocaldb"

-- Create database
CREATE DATABASE ApparelStoreDb;
GO

-- Verify
SELECT name FROM sys.databases WHERE name = 'ApparelStoreDb';
GO
```

#### Run Migrations

```bash
cd backend/ApparelStore.API
dotnet ef database update
```

#### Verify Tables

```sql
USE ApparelStoreDb;
GO

-- List all tables
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE';
GO

-- Expected tables:
-- Products, ProductVariants, ProductImages
-- Categories, Reviews
-- Carts, CartItems
-- Orders, OrderItems
-- Addresses
-- AspNetUsers, AspNetRoles, etc.
```

### Database Reset (Clean Slate)

```bash
# Drop database
cd backend/ApparelStore.API
dotnet ef database drop

# Recreate
dotnet ef database update
```

## Running the Application

### Development Mode (Both Frontend & Backend)

**Terminal 1 - Backend:**
```bash
cd backend/ApparelStore.API
dotnet run
```
Wait for: "Now listening on: http://localhost:5000"

**Terminal 2 - Frontend:**
```bash
cd frontend
npm run dev
```
Wait for: "Local: http://localhost:3000/"

**Terminal 3 - Watch Mode (Optional):**
```bash
cd backend/ApparelStore.API
dotnet watch run
```
Auto-restarts on code changes.

### Testing the Full Stack

1. **Open Browser**: `http://localhost:3000`
2. **Register Account**: Click "Register" → Fill form
3. **Browse Products**: View homepage with featured products
4. **Search**: Try searching for "shirt"
5. **Add to Cart**: Click product → Add to Cart
6. **View Cart**: Cart icon shows count
7. **Checkout**: Proceed to checkout

### API Testing with Swagger

1. **Open**: `http://localhost:5000/swagger`
2. **Expand** any endpoint
3. **Try it out**: Test endpoints directly
4. **Authorize**: Click "Authorize" → Login first to get token

## Testing

### Backend Tests (XUnit)

```bash
cd backend
dotnet test
```

**Expected Output:**
```
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17
```

**Run Specific Test:**
```bash
dotnet test --filter "FullyQualifiedName~ProductServiceTests"
```

**With Code Coverage:**
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Frontend Tests (Jest)

```bash
cd frontend
npm test
```

**Expected Output:**
```
Test Suites: 5 passed, 5 total
Tests:       19 passed, 19 total
```

**Run Specific Test:**
```bash
npm test -- ProductCard
```

**Watch Mode:**
```bash
npm test -- --watch
```

**Coverage Report:**
```bash
npm test -- --coverage
```

### E2E Tests (Playwright)

#### First Time Setup

```bash
cd e2e-tests
npm install
npx playwright install
```

#### Run Tests

**Prerequisites:**
- Backend running on `http://localhost:5000`
- Frontend running on `http://localhost:3000`

**All Tests:**
```bash
npx playwright test
```

**Headed Mode (Watch Tests Run):**
```bash
npx playwright test --headed
```

**UI Mode (Interactive):**
```bash
npx playwright test --ui
```

**Specific Browser:**
```bash
npx playwright test --project=chromium
```

**Single Test File:**
```bash
npx playwright test tests/auth.spec.ts
```

**Expected Output:**
```
Running 23 tests using 5 workers
  23 passed (30s)
```

**View Report:**
```bash
npx playwright show-report
```

### Performance Tests (JMeter)

#### Prerequisites

Install Java 8+ and Apache JMeter:
```bash
java -version  # Verify Java installation
```

#### Run Load Test

**GUI Mode (Development):**
```bash
cd performance-tests
jmeter -t load-test.jmx
```

**CLI Mode (Recommended):**
```bash
jmeter -n -t load-test.jmx -l results/load-test-results.jtl -e -o results/report
```

**View HTML Report:**
Open `performance-tests/results/report/index.html` in browser.

**Expected Metrics:**
- Average Response Time: < 500ms
- 95th Percentile: < 1000ms
- Error Rate: < 1%
- Throughput: > 100 req/sec

## Troubleshooting

### Backend Issues

#### Port Already in Use

**Error**: "Failed to bind to address http://localhost:5000"

**Solution:**
```bash
# Find process using port 5000
netstat -ano | findstr :5000

# Kill process (replace PID)
taskkill /PID <process_id> /F

# Or change port in launchSettings.json
```

#### Database Connection Failed

**Error**: "Cannot open database"

**Check:**
1. SQL Server running: `sqlcmd -S "(localdb)\mssqllocaldb" -Q "SELECT @@VERSION"`
2. Connection string in `appsettings.json`
3. Database exists: `sqlcmd -S "(localdb)\mssqllocaldb" -Q "SELECT name FROM sys.databases"`

**Fix:**
```bash
# Recreate database
dotnet ef database drop
dotnet ef database update
```

#### Migration Errors

**Error**: "Unable to create migration"

**Solution:**
```bash
# Ensure in API project directory
cd backend/ApparelStore.API

# Remove bad migration
dotnet ef migrations remove

# Create new migration
dotnet ef migrations add InitialCreate
```

### Frontend Issues

#### Module Not Found

**Error**: "Cannot find module 'react'"

**Solution:**
```bash
# Clear cache
rm -rf node_modules
rm package-lock.json

# Reinstall
npm install
```

#### API Connection Failed

**Error**: "Network Error" or CORS errors

**Check:**
1. Backend running on port 5000
2. `.env` has correct `VITE_API_URL`
3. CORS configured in backend `Program.cs`

**Fix CORS in Program.cs:**
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

#### Build Fails

**Error**: TypeScript compilation errors

**Solution:**
```bash
# Check for errors
npm run build

# Clear dist folder
rm -rf dist

# Rebuild
npm run build
```

### E2E Test Issues

#### Tests Timeout

**Error**: "Test timeout of 30000ms exceeded"

**Check:**
1. Both backend and frontend running
2. Correct URLs in `playwright.config.ts`
3. No firewall blocking localhost

**Solution:**
```bash
# Increase timeout in playwright.config.ts
timeout: 60000  // 60 seconds
```

#### Browser Installation Failed

**Solution:**
```bash
# Reinstall browsers
npx playwright install --force
```

### Database Issues

#### LocalDB Not Starting

**Error**: "LocalDB instance not found"

**Solution:**
```bash
# List instances
sqllocaldb info

# Create new instance
sqllocaldb create mssqllocaldb

# Start instance
sqllocaldb start mssqllocaldb
```

#### Database Locked

**Error**: "Database in use"

**Solution:**
```bash
# Stop all connections
ALTER DATABASE ApparelStoreDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

# Reset to multi-user
ALTER DATABASE ApparelStoreDb SET MULTI_USER;
GO
```

## Production Deployment

### Backend Deployment

#### 1. Publish Application

```bash
cd backend
dotnet publish -c Release -o publish
```

#### 2. Configure Production Settings

Create `appsettings.Production.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Production connection string"
  },
  "Jwt": {
    "Key": "ProductionSecretKey_MinimumLength32Characters",
    "Issuer": "https://yourdomain.com",
    "Audience": "https://yourfrontend.com"
  },
  "AllowedHosts": "*"
}
```

#### 3. Deploy to IIS / Azure / Docker

**IIS:**
- Copy `publish` folder to IIS directory
- Create new site pointing to publish folder
- Set Application Pool to "No Managed Code"

**Azure App Service:**
```bash
az webapp up --name apparel-store-api --resource-group YourResourceGroup
```

**Docker:**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY publish/ .
ENTRYPOINT ["dotnet", "ApparelStore.API.dll"]
```

### Frontend Deployment

#### 1. Build for Production

```bash
cd frontend
npm run build
```

#### 2. Update Environment Variables

Create `.env.production`:
```env
VITE_API_URL=https://your-api-domain.com
```

#### 3. Deploy Static Files

**Azure Static Web Apps:**
```bash
# Install SWA CLI
npm install -g @azure/static-web-apps-cli

# Deploy
swa deploy ./dist
```

**Netlify:**
```bash
# Install Netlify CLI
npm install -g netlify-cli

# Deploy
netlify deploy --prod --dir=dist
```

**S3 + CloudFront:**
```bash
aws s3 sync dist/ s3://your-bucket-name
```

### Production Checklist

- [ ] Change JWT secret key
- [ ] Update CORS allowed origins
- [ ] Configure HTTPS/SSL
- [ ] Set environment to "Production"
- [ ] Configure production database
- [ ] Enable error logging
- [ ] Set up monitoring
- [ ] Configure automated backups
- [ ] Review security headers
- [ ] Test all endpoints
- [ ] Load test application
- [ ] Set up CI/CD pipeline

### Health Check Endpoint

Verify deployment:
```bash
# Backend
curl https://your-api.com/health

# Expected: { "status": "healthy" }
```

## Additional Resources

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [React Documentation](https://react.dev/)
- [Playwright Documentation](https://playwright.dev/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [Vite Documentation](https://vitejs.dev/)

## Support

For issues or questions:
1. Check existing documentation
2. Review error logs
3. Search for similar issues
4. Create detailed issue report with:
   - Error message
   - Steps to reproduce
   - Environment details
   - Relevant logs
