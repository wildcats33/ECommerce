# JSON Mode - No Database Required! 🚀

The application now supports **JSON Mode**, allowing you to run the entire backend without SQL Server. All data is stored in simple JSON files.

## Quick Start

### 1. The backend is already configured for JSON mode!

No additional setup needed. Just run:

```bash
cd backend/ApparelStore.API
dotnet run
```

You'll see: **🚀 Running in JSON MODE - No database required!**

### 2. Start the frontend

```bash
cd frontend
npm install
npm run dev
```

### 3. That's it! ✅

- No SQL Server installation needed
- No database migrations
- No Entity Framework configuration
- Instant startup

## How It Works

### Data Storage

All data is stored in **JSON files** in `backend/mock-data/`:

```
backend/mock-data/
├── products.json      # 5 sample products
├── variants.json      # Product size/color variants
├── categories.json    # 5 product categories
├── users.json         # Demo user accounts
├── carts.json         # Shopping carts (auto-created)
└── orders.json        # Customer orders (auto-created)
```

### Demo User Accounts

Pre-configured accounts (password: anything works in JSON mode):

| Email | First Name | Last Name |
|-------|------------|-----------|
| demo@example.com | Demo | User |
| john@example.com | John | Doe |

### Sample Products

5 pre-loaded products:
1. Classic Cotton T-Shirt ($29.99, on sale $24.99)
2. Premium Hoodie ($79.99, on sale $59.99)
3. Denim Jacket ($89.99)
4. Slim Fit Jeans ($69.99)
5. Graphic Tee ($34.99, on sale $27.99)

## Features Supported

✅ **Fully Working:**
- Browse products
- Search products
- View product details with variants
- User registration & login (simplified)
- Add items to cart
- Update cart quantities
- Remove items from cart
- Create orders
- View order history
- Cancel orders

❌ **Not Available in JSON Mode:**
- Product CRUD operations (read-only catalog)
- User password hashing (demo mode - any password works)
- Complex database queries
- Database transactions

## Switching Between Modes

### JSON Mode (Default)
```json
// appsettings.json
{
  "UseJsonMode": true
}
```

### Database Mode
```json
// appsettings.json
{
  "UseJsonMode": false
}
```

When switching to database mode, you'll need:
- SQL Server installed
- Database created (`dotnet ef database update`)
- Connection string configured

## Adding More Sample Data

### Add Products
Edit `backend/mock-data/products.json`:
```json
{
  "id": 6,
  "name": "New Product",
  "description": "Product description",
  "price": 49.99,
  "discountPrice": null,
  "sku": "PROD-006",
  "categoryId": 1,
  "isFeatured": false,
  "isActive": true,
  "createdDate": "2026-02-07T00:00:00Z"
}
```

### Add Variants
Edit `backend/mock-data/variants.json`:
```json
{
  "id": 10,
  "productId": 6,
  "size": "M",
  "color": "Blue",
  "stock": 100,
  "sku": "PROD-006-BLU-M",
  "additionalPrice": 0.0
}
```

### Add Categories
Edit `backend/mock-data/categories.json`:
```json
{
  "id": 6,
  "name": "New Category",
  "description": "Category description"
}
```

## Data Persistence

- **Products, Categories, Variants, Users**: Pre-loaded, read-only
- **Carts**: Automatically saved when modified
- **Orders**: Automatically saved when created/updated

Data persists between restarts since it's stored in JSON files.

## Reset Data

To reset carts and orders to empty state:

```bash
# Windows
echo [] > backend/mock-data/carts.json
echo [] > backend/mock-data/orders.json

# Linux/Mac
echo "[]" > backend/mock-data/carts.json
echo "[]" > backend/mock-data/orders.json
```

## Testing with JSON Mode

All tests work with JSON mode:

```bash
# Frontend tests
cd frontend
npm test

# E2E tests (with backend running in JSON mode)
cd e2e-tests
npx playwright test
```

## Performance

JSON mode is **faster** for small datasets:
- ✅ No database connection overhead
- ✅ No ORM queries
- ✅ Instant startup
- ✅ In-memory operations

Perfect for:
- 🎓 Learning and demos
- 🧪 Testing and development
- 📱 Prototyping
- 🚀 Quick deployments

## Limitations

⚠️ **Not recommended for production:**
- No concurrent write safety
- No data validation at storage level
- Limited query capabilities
- No relationships enforcement
- Manual data management

## API Endpoints

All API endpoints work exactly the same:

```bash
# Get products
GET http://localhost:5000/api/products

# Login (any password works)
POST http://localhost:5000/api/auth/login
{
  "email": "demo@example.com",
  "password": "any_password"
}

# Add to cart (requires auth token)
POST http://localhost:5000/api/cart/items
Authorization: Bearer <token>
{
  "productId": 1,
  "variantId": 2,
  "quantity": 1
}
```

## Troubleshooting

### "Products endpoint returns empty array"

Check that `backend/mock-data/products.json` exists and has data.

### "Cannot find mock-data folder"

The path is relative to `backend/ApparelStore.API/`. Ensure structure:
```
backend/
├── mock-data/
│   └── *.json files
└── ApparelStore.API/
    └── Program.cs
```

### "Cart not saving"

Check write permissions on `backend/mock-data/carts.json`

### "Invalid JSON error"

Ensure all JSON files have valid syntax. Use a JSON validator.

## Advantages of JSON Mode

| Feature | JSON Mode | Database Mode |
|---------|-----------|---------------|
| Setup Time | 0 minutes | 15-30 minutes |
| Dependencies | None | SQL Server |
| Startup Speed | Instant | DB connection delay |
| Data Visibility | Plain text files | SQL queries needed |
| Debugging | Easy (view JSON) | Complex (DB tools) |
| Sharing | Copy files | Dump & restore |
| Version Control | Git-friendly | Not recommended |

## Production Deployment

For production, switch to database mode:

1. Set `"UseJsonMode": false` in appsettings.json
2. Configure production database
3. Run migrations: `dotnet ef database update`
4. Deploy with proper security

## Summary

JSON mode gives you:
- ✅ Zero configuration
- ✅ No SQL Server required
- ✅ Instant development
- ✅ Easy data management
- ✅ Perfect for demos

Write code, test features, and deploy—without database headaches!
