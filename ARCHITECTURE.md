# Apparel Store - Architecture Documentation

## Table of Contents
1. [System Overview](#system-overview)
2. [Architecture Patterns](#architecture-patterns)
3. [Backend Architecture](#backend-architecture)
4. [Frontend Architecture](#frontend-architecture)
5. [Data Model](#data-model)
6. [API Design](#api-design)
7. [Security](#security)
8. [Testing Strategy](#testing-strategy)

## System Overview

The Apparel Store is a full-stack e-commerce application built with a modern tech stack, following clean architecture principles and best practices.

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    Client Layer                          │
│  ┌──────────────────────────────────────────────────┐  │
│  │   React Frontend (SPA)                            │  │
│  │   - React Router (Navigation)                     │  │
│  │   - Zustand (State Management)                    │  │
│  │   - TanStack Query (Data Fetching)                │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │ HTTP/JSON
                          ▼
┌─────────────────────────────────────────────────────────┐
│                 API/Presentation Layer                   │
│  ┌──────────────────────────────────────────────────┐  │
│  │   ASP.NET Core Web API                            │  │
│  │   - Controllers                                    │  │
│  │   - DTOs                                           │  │
│  │   - JWT Authentication                             │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│                   Business Logic Layer                   │
│  ┌──────────────────────────────────────────────────┐  │
│  │   Service Layer                                    │  │
│  │   - ProductService                                 │  │
│  │   - CartService                                    │  │
│  │   - OrderService                                   │  │
│  │   - AuthService                                    │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│                    Data Access Layer                     │
│  ┌──────────────────────────────────────────────────┐  │
│  │   Repository Pattern + Unit of Work               │  │
│  │   - Generic Repository                             │  │
│  │   - Specialized Repositories                       │  │
│  │   - EF Core DbContext                              │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│                    Data Storage Layer                    │
│  ┌──────────────────────────────────────────────────┐  │
│  │   SQL Server Database                              │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
```

## Architecture Patterns

### Backend: Clean Architecture

The backend follows Clean Architecture (Onion Architecture) principles:

1. **Core Layer** (`ApparelStore.Core`)
   - Domain entities
   - Business interfaces
   - DTOs (Data Transfer Objects)
   - **Dependencies**: None (pure domain logic)

2. **Infrastructure Layer** (`ApparelStore.Infrastructure`)
   - Data access implementation
   - Repository implementations
   - Service implementations
   - External service integrations
   - **Dependencies**: Core

3. **API Layer** (`ApparelStore.API`)
   - HTTP endpoints (Controllers)
   - Middleware
   - Dependency injection configuration
   - **Dependencies**: Core, Infrastructure

4. **Test Layer** (`ApparelStore.Tests`)
   - Unit tests
   - Integration tests
   - **Dependencies**: All layers

### Repository Pattern

Implements the Repository pattern with:
- Generic `IRepository<T>` for common CRUD operations
- Specialized repositories for complex queries:
  - `IProductRepository` - Product-specific queries
  - `ICartRepository` - Cart management
  - `IOrderRepository` - Order processing

### Unit of Work Pattern

Ensures atomic transactions across multiple repositories:
```csharp
using (var unitOfWork = new UnitOfWork(context))
{
    unitOfWork.Products.Add(product);
    unitOfWork.Orders.Create(order);
    await unitOfWork.SaveChangesAsync();
}
```

### Frontend: Component-Based Architecture

```
src/
├── components/          # Reusable UI components
│   ├── Header.tsx       # Navigation & auth status
│   ├── Footer.tsx       # Site footer
│   └── ProductCard.tsx  # Product display card
├── pages/               # Route-based pages
│   ├── HomePage.tsx
│   ├── ProductListPage.tsx
│   ├── ProductDetailPage.tsx
│   ├── CartPage.tsx
│   ├── CheckoutPage.tsx
│   ├── LoginPage.tsx
│   ├── RegisterPage.tsx
│   ├── OrdersPage.tsx
│   └── ProfilePage.tsx
├── services/            # API integration
│   ├── api.ts           # Axios client
│   ├── authService.ts
│   ├── productService.ts
│   ├── cartService.ts
│   └── orderService.ts
├── store/               # Global state (Zustand)
│   ├── authStore.ts     # Authentication state
│   └── cartStore.ts     # Cart state
└── types/               # TypeScript definitions
    └── index.ts
```

## Backend Architecture

### Project Structure

#### ApparelStore.Core
**Purpose**: Domain model and business contracts

```
ApparelStore.Core/
├── Entities/
│   ├── User.cs              # User account (IdentityUser)
│   ├── Product.cs           # Product information
│   ├── ProductVariant.cs    # Size/color variations
│   ├── ProductImage.cs      # Product images
│   ├── Category.cs          # Product categories
│   ├── Cart.cs              # Shopping cart
│   ├── CartItem.cs          # Cart line items
│   ├── Order.cs             # Customer orders
│   ├── OrderItem.cs         # Order line items
│   ├── Address.cs           # Shipping addresses
│   └── Review.cs            # Product reviews
├── DTOs/
│   ├── ProductDtos.cs
│   ├── CategoryDtos.cs
│   ├── CartDtos.cs
│   ├── OrderDtos.cs
│   ├── AddressDtos.cs
│   ├── AuthDtos.cs
│   └── ReviewDtos.cs
└── Interfaces/
    ├── IRepository.cs       # Generic repository
    ├── IProductRepository.cs
    ├── ICartRepository.cs
    ├── IOrderRepository.cs
    ├── IUnitOfWork.cs
    ├── IProductService.cs
    ├── ICartService.cs
    ├── IOrderService.cs
    └── IAuthService.cs
```

#### ApparelStore.Infrastructure
**Purpose**: Data access and external services

```
ApparelStore.Infrastructure/
├── Data/
│   ├── ApparelStoreDbContext.cs  # EF Core context
│   └── DataSeeder.cs              # Mock data generation
├── Repositories/
│   ├── Repository.cs              # Generic implementation
│   ├── ProductRepository.cs
│   ├── CartRepository.cs
│   ├── OrderRepository.cs
│   └── UnitOfWork.cs
└── Services/
    ├── ProductService.cs
    ├── CartService.cs
    ├── OrderService.cs
    └── AuthService.cs
```

#### ApparelStore.API
**Purpose**: HTTP API endpoints

```
ApparelStore.API/
├── Controllers/
│   ├── ProductsController.cs    # Product endpoints
│   ├── AuthController.cs        # Authentication
│   ├── CartController.cs        # Shopping cart
│   ├── OrdersController.cs      # Order management
│   └── UsersController.cs       # User profile
├── Program.cs                    # App configuration
└── appsettings.json             # Configuration
```

### Key Design Decisions

1. **Async/Await Throughout**: All I/O operations are asynchronous
2. **Dependency Injection**: All services registered in DI container
3. **JWT Authentication**: Stateless token-based auth
4. **DTOs for API**: Separation between domain and API models
5. **FluentAPI Configuration**: Database schema defined in code

### Data Flow Example: Create Order

```
1. Client sends POST /api/orders with order data
   ↓
2. OrdersController receives request
   ↓
3. OrdersController calls IOrderService.CreateOrderAsync()
   ↓
4. OrderService:
   - Validates cart items
   - Calculates totals
   - Creates Order entity
   ↓
5. OrderService calls IOrderRepository.CreateOrderAsync()
   ↓
6. OrderRepository:
   - Adds order to DbContext
   - Calls UnitOfWork.SaveChangesAsync()
   ↓
7. EF Core generates SQL INSERT statements
   ↓
8. SQL Server persists data
   ↓
9. Response flows back up the chain
   ↓
10. Client receives OrderDto
```

## Frontend Architecture

### State Management

**Zustand Stores**:
- **authStore**: User authentication state
  - `user`: Current user object
  - `isAuthenticated`: Boolean flag
  - `login()`: Set user state
  - `logout()`: Clear user state
  - `initializeAuth()`: Load from localStorage

- **cartStore**: Shopping cart state
  - `cart`: Cart object with items
  - `setCart()`: Update cart
  - `clearCart()`: Empty cart
  - `getItemCount()`: Calculate total items

### Data Fetching Strategy

**TanStack Query** for server state:
- Automatic caching
- Background refetching
- Optimistic updates
- Loading/error states

Example:
```typescript
const { data: products, isLoading } = useQuery({
  queryKey: ['products'],
  queryFn: productService.getAll,
});
```

### Routing Structure

```
/ (HomePage)
├── /products (ProductListPage)
│   └── /products/:id (ProductDetailPage)
├── /cart (CartPage)
├── /checkout (CheckoutPage)
├── /orders (OrdersPage)
├── /login (LoginPage)
├── /register (RegisterPage)
└── /profile (ProfilePage)
```

### API Integration

**Axios Instance** with interceptors:
- Automatic auth token injection
- 401 error handling (redirect to login)
- Base URL configuration
- Request/response transformation

## Data Model

### Entity Relationships

```
User (1) ──────< (N) Order
  │
  │ (1)
  │
  └──────< (N) Cart (1) ──────< (N) CartItem (N) >────── (1) ProductVariant
                                                                    │
                                                                    │ (N)
                                                                    │
Category (1) ──────< (N) Product (1) ──────< (N) ProductVariant    │
                            │                                       │
                            │ (1)                                   │
                            │                                       │
                            └──────< (N) ProductImage               │
                            │                                       │
                            │ (1)                                   │
                            │                                       │
                            └──────< (N) Review (N) >───────────────┘

Order (1) ──────< (N) OrderItem (N) >────── (1) ProductVariant

User (1) ──────< (N) Address
User (1) ──────< (N) Review
```

### Key Entities

**User** (Identity Framework)
- Email (unique)
- PasswordHash
- FirstName, LastName
- PhoneNumber
- EmailConfirmed
- Navigation: Orders, Reviews, Addresses, Cart

**Product**
- Name, Description
- Price, DiscountPrice
- SKU (unique)
- IsFeatured, IsActive
- CategoryId (FK)
- Navigation: Category, Variants, Images, Reviews

**ProductVariant**
- ProductId (FK)
- Size, Color
- Stock quantity
- Additional price modifier
- SKU (unique)

**Order**
- UserId (FK)
- OrderDate
- Status (Pending, Processing, Shipped, Delivered, Cancelled)
- Subtotal, ShippingCost, Tax, Total
- ShippingAddressId (FK)
- Navigation: Items, User, ShippingAddress

**Cart**
- UserId (FK, unique)
- CreatedDate, UpdatedDate
- Navigation: Items, User

## API Design

### RESTful Conventions

All endpoints follow REST principles:
- `GET` - Retrieve resources
- `POST` - Create resources
- `PUT` - Update resources
- `DELETE` - Remove resources

### Response Format

**Success (200/201)**:
```json
{
  "id": 1,
  "name": "Product Name",
  "price": 49.99
}
```

**Error (400/401/404/500)**:
```json
{
  "message": "Error description",
  "errors": {
    "field": ["Validation error"]
  }
}
```

### Authentication Flow

1. **Register**: `POST /api/auth/register`
   - Input: Email, Password, FirstName, LastName
   - Output: JWT token + User object

2. **Login**: `POST /api/auth/login`
   - Input: Email, Password
   - Output: JWT token + User object

3. **Authenticated Requests**:
   - Header: `Authorization: Bearer <token>`
   - Token validated on each request

### Pagination

List endpoints support pagination:
```
GET /api/products?page=1&pageSize=20
```

Response includes metadata:
```json
{
  "items": [...],
  "totalCount": 500,
  "page": 1,
  "pageSize": 20
}
```

## Security

### Authentication & Authorization

1. **Password Hashing**: ASP.NET Identity with PBKDF2
2. **JWT Tokens**: 
   - Expiration: 7 days
   - Signed with secret key
   - Contains user ID and email claims
3. **HTTPS**: Production environment requires HTTPS
4. **CORS**: Configured for specific origins only

### Data Validation

- **Input Validation**: Data annotations on DTOs
- **Model State**: Automatic validation in controllers
- **SQL Injection**: EF Core parameterized queries
- **XSS Protection**: Output encoding by default

### Secret Management

- Development: `appsettings.Development.json` (not committed)
- Production: Environment variables or Azure Key Vault

## Testing Strategy

### Unit Tests (XUnit)

**Backend Services**: 17 tests
- ProductService: CRUD, search, filtering
- CartService: Add/remove items, calculations
- OrderService: Create, cancel, validation
- Repositories: Data access logic

**Mocking**: Moq library for dependencies
```csharp
var mockRepo = new Mock<IProductRepository>();
mockRepo.Setup(r => r.GetByIdAsync(1))
        .ReturnsAsync(new Product { Id = 1 });
```

### Frontend Tests (Jest + Testing Library)

**Component Tests**: 19 tests
- ProductCard: Rendering, props
- Header: Navigation, auth states
- Service layer: API calls, localStorage

**Test Philosophy**:
- Test user behavior, not implementation
- Use semantic queries (getByRole, getByText)
- Mock API calls

### E2E Tests (Playwright)

**23 scenarios across 5 files**:
- Authentication flows
- Product browsing
- Cart management
- Checkout process
- Navigation & accessibility

**Multi-browser**: Chrome, Firefox, Safari, Mobile

### Performance Tests (JMeter)

**Load Testing**:
- 100 concurrent users
- 5-minute duration
- Target: <500ms response time
- Target: >99% success rate

## Scalability Considerations

### Current Architecture
- Single server deployment
- Monolithic API
- Direct database access

### Future Enhancements
1. **Caching**: Redis for product catalog
2. **CDN**: Static assets delivery
3. **Database**: Read replicas for queries
4. **Microservices**: Split by domain (products, orders, payments)
5. **Message Queue**: Async order processing
6. **Container Orchestration**: Kubernetes deployment

## Monitoring & Logging

### Logging
- **Serilog**: Structured logging
- **Log Levels**: Debug, Info, Warning, Error
- **Sinks**: Console, File, Application Insights

### Health Checks
- Database connectivity
- External service availability
- Disk space

### Metrics
- Request rate
- Response times
- Error rates
- Database query performance
