# API Reference

## Base URL
- Development: `http://localhost:5000`
- Production: `https://your-domain.com`

## Authentication

All authenticated endpoints require a JWT token in the Authorization header:
```
Authorization: Bearer <your-jwt-token>
```

Get token by calling `/api/auth/login` or `/api/auth/register`

---

## Authentication Endpoints

### Register New User
```http
POST /api/auth/register
Content-Type: application/json
```

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response (201 Created):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": "user-id-guid",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

**Errors:**
- `400` - Validation errors (email already exists, weak password)

---

### Login
```http
POST /api/auth/login
Content-Type: application/json
```

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": "user-id-guid",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

**Errors:**
- `401` - Invalid credentials

---

## Product Endpoints

### Get All Products
```http
GET /api/products
```

**Query Parameters:**
- `page` (int, optional) - Page number (default: 1)
- `pageSize` (int, optional) - Items per page (default: 20)

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Classic Cotton T-Shirt",
    "description": "Comfortable everyday t-shirt",
    "price": 29.99,
    "discountPrice": 24.99,
    "categoryId": 1,
    "categoryName": "T-Shirts",
    "imageUrl": "https://example.com/images/tshirt.jpg",
    "isFeatured": true,
    "isActive": true,
    "averageRating": 4.5,
    "reviewCount": 127,
    "variants": [
      {
        "id": 1,
        "size": "M",
        "color": "Blue",
        "stock": 50,
        "sku": "TSHIRT-BLU-M"
      }
    ]
  }
]
```

---

### Get Product by ID
```http
GET /api/products/{id}
```

**Path Parameters:**
- `id` (int) - Product ID

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "Classic Cotton T-Shirt",
  "description": "Comfortable everyday t-shirt made from 100% cotton",
  "price": 29.99,
  "discountPrice": 24.99,
  "categoryId": 1,
  "categoryName": "T-Shirts",
  "images": [
    {
      "id": 1,
      "url": "https://example.com/images/tshirt-front.jpg",
      "altText": "T-Shirt Front View",
      "isPrimary": true
    }
  ],
  "variants": [
    {
      "id": 1,
      "size": "M",
      "color": "Blue",
      "stock": 50,
      "sku": "TSHIRT-BLU-M"
    }
  ],
  "reviews": [
    {
      "id": 1,
      "userId": "user-id",
      "userName": "John Doe",
      "rating": 5,
      "comment": "Great quality!",
      "createdDate": "2026-01-15T10:30:00Z"
    }
  ]
}
```

**Errors:**
- `404` - Product not found

---

### Search Products
```http
GET /api/products/search?q={searchTerm}
```

**Query Parameters:**
- `q` (string, required) - Search term
- `page` (int, optional) - Page number
- `pageSize` (int, optional) - Items per page

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Classic Cotton T-Shirt",
    "price": 29.99,
    "imageUrl": "https://example.com/images/tshirt.jpg"
  }
]
```

---

### Get Featured Products
```http
GET /api/products/featured?count={n}
```

**Query Parameters:**
- `count` (int, optional) - Number of products to return (default: 10)

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Premium Hoodie",
    "price": 79.99,
    "discountPrice": 59.99,
    "imageUrl": "https://example.com/images/hoodie.jpg"
  }
]
```

---

### Get Products by Category
```http
GET /api/products/category/{categoryId}
```

**Path Parameters:**
- `categoryId` (int) - Category ID

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Cotton T-Shirt",
    "categoryId": 1,
    "price": 29.99
  }
]
```

---

## Cart Endpoints (Authenticated)

### Get User Cart
```http
GET /api/cart
Authorization: Bearer {token}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "userId": "user-id-guid",
  "items": [
    {
      "id": 1,
      "productId": 10,
      "productName": "Classic T-Shirt",
      "variantId": 15,
      "size": "M",
      "color": "Blue",
      "quantity": 2,
      "price": 29.99,
      "totalPrice": 59.98,
      "imageUrl": "https://example.com/images/tshirt.jpg"
    }
  ],
  "subtotal": 59.98,
  "itemCount": 2
}
```

**Errors:**
- `401` - Not authenticated
- `404` - Cart not found (creates new cart automatically)

---

### Add Item to Cart
```http
POST /api/cart/items
Authorization: Bearer {token}
Content-Type: application/json
```

**Request Body:**
```json
{
  "productId": 10,
  "variantId": 15,
  "quantity": 2
}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "items": [
    {
      "id": 1,
      "productId": 10,
      "variantId": 15,
      "quantity": 2,
      "price": 29.99,
      "totalPrice": 59.98
    }
  ],
  "subtotal": 59.98
}
```

**Errors:**
- `401` - Not authenticated
- `400` - Invalid product/variant or insufficient stock
- `404` - Product not found

---

### Update Cart Item Quantity
```http
PUT /api/cart/items/{itemId}
Authorization: Bearer {token}
Content-Type: application/json
```

**Path Parameters:**
- `itemId` (int) - Cart item ID

**Request Body:**
```json
{
  "quantity": 3
}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "items": [
    {
      "id": 1,
      "quantity": 3,
      "totalPrice": 89.97
    }
  ],
  "subtotal": 89.97
}
```

**Errors:**
- `401` - Not authenticated
- `404` - Item not found
- `400` - Invalid quantity or insufficient stock

---

### Remove Item from Cart
```http
DELETE /api/cart/items/{itemId}
Authorization: Bearer {token}
```

**Path Parameters:**
- `itemId` (int) - Cart item ID

**Response (204 No Content)**

**Errors:**
- `401` - Not authenticated
- `404` - Item not found

---

## Order Endpoints (Authenticated)

### Create Order
```http
POST /api/orders
Authorization: Bearer {token}
Content-Type: application/json
```

**Request Body:**
```json
{
  "shippingAddressId": 5,
  "paymentMethod": "CreditCard"
}
```

**Response (201 Created):**
```json
{
  "id": 100,
  "orderNumber": "ORD-2026-0001",
  "orderDate": "2026-02-07T14:30:00Z",
  "status": "Pending",
  "items": [
    {
      "id": 1,
      "productId": 10,
      "productName": "Classic T-Shirt",
      "variantId": 15,
      "size": "M",
      "color": "Blue",
      "quantity": 2,
      "unitPrice": 29.99,
      "totalPrice": 59.98
    }
  ],
  "subtotal": 59.98,
  "shippingCost": 5.99,
  "tax": 6.60,
  "total": 72.57,
  "shippingAddress": {
    "street": "123 Main St",
    "city": "Springfield",
    "state": "IL",
    "zipCode": "62701",
    "country": "USA"
  }
}
```

**Errors:**
- `401` - Not authenticated
- `400` - Empty cart or invalid address
- `404` - Address not found

---

### Get User Orders
```http
GET /api/orders
Authorization: Bearer {token}
```

**Query Parameters:**
- `page` (int, optional) - Page number
- `pageSize` (int, optional) - Items per page

**Response (200 OK):**
```json
[
  {
    "id": 100,
    "orderNumber": "ORD-2026-0001",
    "orderDate": "2026-02-07T14:30:00Z",
    "status": "Shipped",
    "itemCount": 3,
    "total": 72.57
  }
]
```

**Errors:**
- `401` - Not authenticated

---

### Get Order Details
```http
GET /api/orders/{id}
Authorization: Bearer {token}
```

**Path Parameters:**
- `id` (int) - Order ID

**Response (200 OK):**
```json
{
  "id": 100,
  "orderNumber": "ORD-2026-0001",
  "orderDate": "2026-02-07T14:30:00Z",
  "status": "Shipped",
  "items": [
    {
      "productName": "Classic T-Shirt",
      "size": "M",
      "color": "Blue",
      "quantity": 2,
      "unitPrice": 29.99,
      "totalPrice": 59.98
    }
  ],
  "subtotal": 59.98,
  "shippingCost": 5.99,
  "tax": 6.60,
  "total": 72.57,
  "shippingAddress": {
    "street": "123 Main St",
    "city": "Springfield",
    "state": "IL",
    "zipCode": "62701"
  },
  "trackingNumber": "1Z999AA10123456784"
}
```

**Errors:**
- `401` - Not authenticated
- `403` - Not authorized (order belongs to another user)
- `404` - Order not found

---

### Cancel Order
```http
PUT /api/orders/{id}/cancel
Authorization: Bearer {token}
```

**Path Parameters:**
- `id` (int) - Order ID

**Response (200 OK):**
```json
{
  "id": 100,
  "status": "Cancelled",
  "message": "Order cancelled successfully"
}
```

**Errors:**
- `401` - Not authenticated
- `403` - Not authorized
- `400` - Order cannot be cancelled (already shipped)
- `404` - Order not found

---

## User Endpoints (Authenticated)

### Get User Profile
```http
GET /api/users/profile
Authorization: Bearer {token}
```

**Response (200 OK):**
```json
{
  "id": "user-id-guid",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890",
  "emailConfirmed": true,
  "createdDate": "2026-01-01T00:00:00Z"
}
```

**Errors:**
- `401` - Not authenticated

---

### Update User Profile
```http
PUT /api/users/profile
Authorization: Bearer {token}
Content-Type: application/json
```

**Request Body:**
```json
{
  "firstName": "John",
  "lastName": "Smith",
  "phoneNumber": "+1234567890"
}
```

**Response (200 OK):**
```json
{
  "id": "user-id-guid",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Smith",
  "phoneNumber": "+1234567890"
}
```

**Errors:**
- `401` - Not authenticated
- `400` - Validation errors

---

### Get User Addresses
```http
GET /api/users/addresses
Authorization: Bearer {token}
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "street": "123 Main St",
    "city": "Springfield",
    "state": "IL",
    "zipCode": "62701",
    "country": "USA",
    "isDefault": true
  }
]
```

**Errors:**
- `401` - Not authenticated

---

### Add Address
```http
POST /api/users/addresses
Authorization: Bearer {token}
Content-Type: application/json
```

**Request Body:**
```json
{
  "street": "456 Oak Ave",
  "city": "Chicago",
  "state": "IL",
  "zipCode": "60601",
  "country": "USA",
  "isDefault": false
}
```

**Response (201 Created):**
```json
{
  "id": 2,
  "street": "456 Oak Ave",
  "city": "Chicago",
  "state": "IL",
  "zipCode": "60601",
  "country": "USA",
  "isDefault": false
}
```

**Errors:**
- `401` - Not authenticated
- `400` - Validation errors

---

## Category Endpoints

### Get All Categories
```http
GET /api/categories
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "T-Shirts",
    "description": "Casual and comfortable t-shirts",
    "productCount": 85
  },
  {
    "id": 2,
    "name": "Hoodies",
    "description": "Warm and cozy hoodies",
    "productCount": 42
  }
]
```

---

## Error Responses

All error responses follow this format:

**400 Bad Request:**
```json
{
  "message": "Validation failed",
  "errors": {
    "Email": ["Email is required"],
    "Password": ["Password must be at least 6 characters"]
  }
}
```

**401 Unauthorized:**
```json
{
  "message": "Invalid credentials"
}
```

**403 Forbidden:**
```json
{
  "message": "You do not have permission to access this resource"
}
```

**404 Not Found:**
```json
{
  "message": "Resource not found"
}
```

**500 Internal Server Error:**
```json
{
  "message": "An error occurred while processing your request",
  "details": "Error details (only in development)"
}
```

---

## Rate Limiting

Currently no rate limiting is implemented. For production:
- Recommended: 100 requests per minute per IP
- Authentication endpoints: 5 requests per minute
- Use `X-RateLimit-*` headers

---

## Pagination

List endpoints support pagination with:
- `page` - Page number (1-based)
- `pageSize` - Items per page (max: 100)

Response headers include:
```
X-Total-Count: 500
X-Page: 1
X-Page-Size: 20
X-Total-Pages: 25
```

---

## Testing the API

### Using cURL

```bash
# Register
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!","firstName":"Test","lastName":"User"}'

# Login and save token
TOKEN=$(curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!"}' \
  | jq -r '.token')

# Get cart
curl http://localhost:5000/api/cart \
  -H "Authorization: Bearer $TOKEN"
```

### Using Swagger UI

Visit `http://localhost:5000/swagger` when the API is running.

1. Click "Authorize" button
2. Register/Login to get token
3. Enter token in format: `Bearer <your-token>`
4. Try any endpoint

---

## CORS Configuration

Allowed origins (Development):
- `http://localhost:3000` (React dev server)
- `http://localhost:5173` (Vite default port)

For production, update `Program.cs` with your frontend domain.
