# Apparel Store - E-Commerce Application

A full-stack e-commerce application for selling apparel, built with React, TypeScript, .NET 8.0, and SQL Server. This project demonstrates clean architecture, comprehensive testing, and modern development practices.

## 🎯 NEW: No Database Required!

**Run the entire application with ZERO setup** using In-Memory Database Mode:

```bash
# Backend (uses in-memory database instead of SQL Server)
cd backend/ApparelStore.API
dotnet run

# Frontend
cd frontend
npm install
npm run dev
```

✅ No SQL Server installation
✅ No database migrations  
✅ No database setup required
✅ Instant startup with 500 products, 100 users
✅ Full API functionality - all endpoints work

👉 **See [backend/IN_MEMORY_MODE.md](backend/IN_MEMORY_MODE.md) for details**

---

## 📚 Documentation

### Getting Started
- **[backend/IN_MEMORY_MODE.md](backend/IN_MEMORY_MODE.md)** - Run without SQL Server (recommended for quick start!)
- **[SETUP.md](SETUP.md)** - Complete setup and deployment guide
- **[ARCHITECTURE.md](ARCHITECTURE.md)** - Detailed architecture documentation
- **[REQUIREMENTS.md](REQUIREMENTS.md)** - Functional and technical requirements

### 🧪 Testing Documentation (NEW!)
This project includes **comprehensive testing** across all layers - perfect for learning testing!

- **[TESTING_ROADMAP.md](TESTING_ROADMAP.md)** - 🗺️ **START HERE!** 8-week structured learning path
- **[TESTING_GUIDE.md](TESTING_GUIDE.md)** - 📖 Complete guide to all testing types (Unit, E2E, Performance, API)
- **[TESTING_QUICKSTART.md](TESTING_QUICKSTART.md)** - 🚀 Hands-on tutorial - run your first tests in 5 minutes!
- **[TESTING_CHEATSHEET.md](TESTING_CHEATSHEET.md)** - ⚡ Quick reference for commands and patterns
- **[TESTING_INTERVIEW_PREP.md](TESTING_INTERVIEW_PREP.md)** - 💼 Interview questions and career guidance

**Perfect for**: QA Engineers, SDETs, Test Automation Engineers, and anyone starting a career in testing!

## ✨ Features

- 🛍️ Product browsing with search and filters
- 🛒 Shopping cart management
- 🔐 User authentication and authorization (JWT)
- 📦 Order management and tracking
- ⭐ Product reviews and ratings
- 📱 Responsive design
- 🎨 Modern UI/UX

## 🚀 Quick Start

### Prerequisites
- Node.js 18+
- .NET 8.0 SDK
- SQL Server (LocalDB included with Visual Studio)

### Run Backend
```bash
cd backend/ApparelStore.API
dotnet run
```
API runs on: `http://localhost:5000`

### Run Frontend
```bash
cd frontend
npm install
npm run dev
```
Frontend runs on: `http://localhost:3000`

👉 **For detailed setup instructions, see [SETUP.md](SETUP.md)**

## 🏗️ Tech Stack

### Frontend
- **React 18** with **TypeScript** - Type-safe UI development
- **Vite** - Lightning-fast build tool
- **React Router** - Client-side routing
- **Zustand** - Lightweight state management
- **TanStack Query** - Server state management
- **Axios** - HTTP client with interceptors

### Backend
- **.NET 8.0** - Modern cross-platform framework
- **ASP.NET Core Web API** - RESTful API
- **Entity Framework Core** - ORM with code-first approach
- **SQL Server** - Relational database
- **ASP.NET Identity** - User management
- **JWT Bearer** - Stateless authentication
- **Bogus** - Mock data generation

### Architecture
- **Clean Architecture** - Separation of concerns
- **Repository Pattern** - Data access abstraction
- **Unit of Work Pattern** - Transaction management
- **Dependency Injection** - Loose coupling

### Testing
- **XUnit** (17 tests) - Backend unit/integration tests
- **Moq** - Mocking framework
- **Jest** (19 tests) - Frontend unit tests
- **Testing Library** - Component testing
- **Playwright** (23 tests) - Cross-browser E2E tests
- **JMeter** - Performance and load testing


## 📁 Project Structure

```
ECommerce/
├── backend/                     # .NET Backend
│   ├── ApparelStore.Core/      # Domain entities, DTOs, interfaces
│   ├── ApparelStore.Infrastructure/  # Data access, repositories, services
│   ├── ApparelStore.API/       # Web API controllers, startup
│   ├── ApparelStore.Tests/     # XUnit tests (17 tests)
│   └── ApparelStore.sln        # Solution file
│
├── frontend/                    # React Frontend
│   ├── src/
│   │   ├── components/         # Reusable UI components
│   │   ├── pages/              # Route-based page components
│   │   ├── services/           # API integration layer
│   │   ├── store/              # Zustand state stores
│   │   └── types/              # TypeScript definitions
│   ├── __tests__/              # Jest tests (19 tests)
│   ├── package.json
│   └── vite.config.ts
│
├── e2e-tests/                   # Playwright E2E Tests
│   ├── tests/                  # Test specifications (23 tests)
│   ├── playwright.config.ts    # Multi-browser configuration
│   └── package.json
│
├── performance-tests/           # JMeter Performance Tests
│   ├── load-test.jmx           # Load testing configuration
│   ├── test-data/              # CSV test data
│   └── README.md               # Performance testing guide
│
├── ARCHITECTURE.md              # Architecture documentation
├── SETUP.md                     # Setup and deployment guide
├── REQUIREMENTS.md              # Project requirements
└── README.md                    # This file
```

## 🗄️ Database

### Entities
- **User** - Customer accounts (ASP.NET Identity)
- **Product** - Product catalog with variants
- **Category** - Product categorization
- **Cart** - Shopping cart with items
- **Order** - Customer orders with items
- **Review** - Product reviews and ratings
- **Address** - Shipping addresses

### Sample Data
Automatically seeded on first run:
- 500 products across 10 categories
- 100 user accounts
- 1000+ product reviews
- 200 addresses
- Multiple product variants (sizes, colors)

## 🧪 Testing

### Run All Tests
```bash
# Backend tests
cd backend
dotnet test

# Frontend tests
cd frontend
npm test

# E2E tests (requires app running)
cd e2e-tests
npx playwright test

# Performance tests
cd performance-tests
jmeter -n -t load-test.jmx -l results.jtl
```

### Test Coverage
- **Backend**: 17 tests covering services and repositories
- **Frontend**: 19 tests covering components, services, and stores
- **E2E**: 23 tests covering complete user workflows
- **Performance**: Load, stress, and endurance testing

👉 **For detailed testing instructions, see [SETUP.md](SETUP.md#testing)**

## 🔐 Authentication Flow

1. User registers/logs in via `/api/auth/register` or `/api/auth/login`
2. Backend returns JWT token + user data
3. Frontend stores token in localStorage
4. Token included in `Authorization: Bearer <token>` header for authenticated requests
5. Token validated on each API request

## 🌐 API Endpoints

### Products
- `GET /api/products` - List all products
- `GET /api/products/{id}` - Get product details
- `GET /api/products/search?q={query}` - Search products
- `GET /api/products/featured` - Get featured products

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user

### Cart (Authenticated)
- `GET /api/cart` - Get user's cart
- `POST /api/cart/items` - Add item to cart
- `PUT /api/cart/items/{id}` - Update quantity
- `DELETE /api/cart/items/{id}` - Remove item

### Orders (Authenticated)
- `POST /api/orders` - Create order from cart
- `GET /api/orders` - List user orders
- `GET /api/orders/{id}` - Get order details
- `PUT /api/orders/{id}/cancel` - Cancel order

### Users (Authenticated)
- `GET /api/users/profile` - Get user profile
- `PUT /api/users/profile` - Update profile
- `GET /api/users/addresses` - List addresses
- `POST /api/users/addresses` - Add address

👉 **Interactive API docs:** `http://localhost:5000/swagger` (when backend is running)

## 🎨 Frontend Pages

- **Home** - Hero section and featured products
- **Products** - Product listing with search
- **Product Detail** - Full product information with variants
- **Cart** - Shopping cart management
- **Checkout** - Order placement
- **Login/Register** - Authentication
- **Orders** - Order history
- **Profile** - User profile settings

## 🏛️ Architecture Highlights

### Backend (Clean Architecture)
```
API Layer (Controllers)
    ↓
Business Logic (Services)
    ↓
Data Access (Repositories)
    ↓
Database (SQL Server)
```

- **Core**: Domain entities and interfaces (no dependencies)
- **Infrastructure**: Data access and service implementations
- **API**: HTTP endpoints and configuration
- **Tests**: Unit and integration tests

### Frontend (Component Architecture)
- **Pages**: Route-based components
- **Components**: Reusable UI elements
- **Services**: API integration
- **Store**: Global state with Zustand
- **Types**: TypeScript definitions

👉 **For detailed architecture, see [ARCHITECTURE.md](ARCHITECTURE.md)**

## 🚀 Development Workflow

### Backend Development
```bash
cd backend/ApparelStore.API
dotnet watch run  # Auto-restart on changes
```

### Frontend Development
```bash
cd frontend
npm run dev  # Hot module replacement
```

### Code Quality
```bash
# Backend formatting
dotnet format

# Frontend linting
npm run lint

# Type checking
npm run type-check
```

## 📊 Performance Metrics

### Target Metrics
- **Response Time**: < 500ms average
- **Throughput**: > 100 requests/second
- **Error Rate**: < 1%
- **Availability**: > 99.9%

### Load Test Results
Run performance tests to validate:
```bash
cd performance-tests
jmeter -n -t load-test.jmx -l results.jtl -e -o report/
```

## 🔧 Configuration

### Backend
- **appsettings.json** - Database connection, JWT settings
- **CORS** - Configured for frontend origins
- **Logging** - Console and file logging
- **Swagger** - Enabled in development

### Frontend
- **.env** - API base URL configuration
- **Vite proxy** - Development API proxying
- **Path aliases** - `@/` maps to `src/`

## 📈 Scalability Considerations

Current implementation supports:
- **Single server deployment**
- **Vertical scaling** (increase resources)

Future enhancements:
- Redis caching for product catalog
- Read replicas for database scaling
- CDN for static assets
- Microservices architecture
- Container orchestration with Kubernetes

## 🐛 Troubleshooting

Common issues and solutions:

### Backend won't start
```bash
# Check .NET version
dotnet --version

# Rebuild solution
dotnet clean
dotnet build
```

### Frontend won't start
```bash
# Clear node modules
rm -rf node_modules
npm install

# Clear cache
npm cache clean --force
```

### Database connection fails
```bash
# Check SQL Server
sqlcmd -S "(localdb)\mssqllocaldb" -Q "SELECT @@VERSION"

# Recreate database
dotnet ef database drop
dotnet ef database update
```

👉 **For complete troubleshooting guide, see [SETUP.md](SETUP.md#troubleshooting)**

## 📝 License

MIT License - feel free to use this project for learning and development.

## 🤝 Contributing

This is a demonstration project. For production use:
1. Change JWT secret keys
2. Configure production database
3. Enable HTTPS
4. Add comprehensive logging
5. Implement rate limiting
6. Add input validation
7. Set up monitoring
8. Configure backups

## 📚 Learning Resources

- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Repository Pattern](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design)
- [React Best Practices](https://react.dev/learn)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/handbook/intro.html)

---

**Built with ❤️ using modern web technologies**
