# In-Memory Database Mode

## Overview

The Apparel Store API can run with an **in-memory database** instead of SQL Server, making it perfect for:

- 🚀 **Quick demos** - No database setup required
- 💻 **Development** - Instant startup with sample data
- 🧪 **Testing** - Clean state on each run
- 📝 **Learning** - Explore the API without infrastructure

## How It Works

Instead of connecting to SQL Server, the application uses **Entity Framework Core's InMemory provider** which stores all data in RAM. On startup, the application automatically seeds 500 products, 100 users, and related data.

## Quick Start

### 1. Enable In-Memory Mode (Default)

In `appsettings.json`, ensure this setting is `true`:

```json
{
  "UseInMemoryDatabase": true
}
```

### 2. Run the Application

```bash
cd backend/ApparelStore.API
dotnet run
```

You'll see:

```
🚀 Running with IN-MEMORY DATABASE - No SQL Server required!
✅ Sample data loaded (500 products, 100 users)
Now listening on: http://localhost:5000
```

### 3. Test the API

```bash
# Get products
curl http://localhost:5000/api/products

# Get categories
curl http://localhost:5000/api/categories
```

## Sample Data Included

The in-memory database is automatically populated with:

- **500 Products** - Clothing items with realistic names, descriptions, prices
- **~6500 Product Variants** - Size/color combinations with stock quantities
- **~1500 Product Images** - Placeholder images from picsum.photos
- **100 Users** - Test user accounts (password: `Test123!`)
- **11 Categories** - Men's, Women's, Kids', Accessories, etc.

### Demo User Accounts

Two special demo accounts are created:

**Account 1:**
- Email: `demo@example.com`
- Password: `Demo123!`

**Account 2:**
- Email: `john@example.com`
- Password: `John123!`

## Switching to SQL Server

To use SQL Server instead:

### 1. Update Configuration

```jsonc
{
  "UseInMemoryDatabase": false,  // Switch to SQL Server
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ApparelStoreDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### 2. Run Migrations

```bash
cd backend/ApparelStore.Infrastructure
dotnet ef database update --startup-project ../ApparelStore.API
```

### 3. Seed Data (Optional)

The DataSeeder will run automatically if the database is empty.

## Trade-offs

### In-Memory Database

✅ **Pros:**
- Zero setup - works instantly
- Fast - all data in RAM
- Clean state - resets on restart
- No dependencies - no SQL Server needed

❌ **Cons:**
- Data lost on restart
- Limited to single instance
- No persistence across sessions
- Not suitable for production

### SQL Server

✅ **Pros:**
- Data persists across restarts
- Production-ready
- Better performance for large datasets
- Supports multiple instances

❌ **Cons:**
- Requires SQL Server installation
- Need to run migrations
- More setup complexity

## Technical Details

### Implementation

The in-memory mode is implemented in [Program.cs](ApparelStore.API/Program.cs):

```csharp
var useInMemoryDb = builder.Configuration.GetValue<bool>("UseInMemoryDatabase");

if (useInMemoryDb)
{
    builder.Services.AddDbContext<ApparelStoreDbContext>(options =>
        options.UseInMemoryDatabase("ApparelStoreDb"));
    Console.WriteLine("🚀 Running with IN-MEMORY DATABASE - No SQL Server required!");
}
else
{
    builder.Services.AddDbContext<ApparelStoreDbContext>(options =>
        options.UseSqlServer(connectionString));
}
```

### Auto-Seeding

Data is seeded automatically on startup when using in-memory mode:

```csharp
if (useInMemoryDb)
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApparelStoreDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        await DataSeeder.SeedDataAsync(context, userManager);
        Console.WriteLine("✅ Sample data loaded (500 products, 100 users)");
    }
}
```

### Data Generation

Sample data is generated using **[Bogus](https://github.com/bchavez/Bogus)** library in [DataSeeder.cs](ApparelStore.Infrastructure/Data/DataSeeder.cs):

- Realistic product names, descriptions, brands
- Random but sensible prices ($20-$300)
- Stock quantities (0-100 per variant)
- Product ratings and review counts
- Multiple product images per item

## API Endpoints

All API endpoints work identically in both modes:

### Products
- `GET /api/products` - Get all products (paginated)
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/category/{slug}` - Get products by category

### Categories
- `GET /api/categories` - Get all categories
- `GET /api/categories/{slug}` - Get category by slug

### Cart
- `GET /api/cart` - Get current user's cart
- `POST /api/cart/items` - Add item to cart
- `PUT /api/cart/items/{id}` - Update cart item quantity
- `DELETE /api/cart/items/{id}` - Remove item from cart

### Orders
- `POST /api/orders` - Create order from cart
- `GET /api/orders` - Get user's orders
- `GET /api/orders/{id}` - Get order details

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token

## Troubleshooting

### Port Already in Use

If you see "address already in use" error:

```bash
# Windows
Get-Process -Name dotnet | Stop-Process -Force

# Linux/Mac
killall dotnet
```

### No Data Returned

If API returns empty results, check the console for data seeding confirmation:

```
✅ Sample data loaded (500 products, 100 users)
```

If missing, verify `UseInMemoryDatabase` is set to `true` in appsettings.json.

### Reset Data

Simply restart the application - all data is recreated fresh on each startup.

## Next Steps

- Explore the API with Swagger UI at http://localhost:5000/swagger
- Test authentication with demo accounts
- Build a frontend that connects to the API
- Switch to SQL Server when ready for production

---

**Note:** This in-memory mode is perfect for development and demos, but should not be used in production. Always use a proper database (SQL Server, PostgreSQL, etc.) for production deployments.
