# DeliverySystemMicroServicesApiNet

Distributed delivery system with **6 independent microservices**, each following **Clean Architecture** for independent deployability. Each service has its own database and can be developed, scaled, and deployed separately.

## Microservices

| Service | Port | Description |
|---|---|---|
| **UsersManagement** | 5005 | Authentication, users, JWT tokens |
| **Restaurants** | 5001 | Restaurants, categories, menu items |
| **Cart** | 5002 | Shopping cart management |
| **Orders** | 5003 | Order creation, payment, lifecycle |
| **Payment** | 5004 | Payment processing (Stripe) |
| **Notification** | 5006 | Email (Brevo) and WhatsApp (OpenWA) messaging |

## Architecture

### Clean Architecture (4 layers per service)

Each microservice shares the same 4-layer structure with **full code duplication** (no shared libraries) to guarantee independent deployability.

```
MicroService/
  MicroService.Domain/       # Entities, enums, repository interfaces
  MicroService.Application/  # Use cases, DTOs, service interfaces
  MicroService.Infrastructure/  # EF Core, repositories, external HTTP services
  MicroService.Api/          # Controllers, middleware, startup
  MicroService.UnitTests/    # xUnit + Moq + FluentAssertions
  MicroService.IntegrationTests/  # WebApplicationFactory + SQLite
```

### Technical Decisions

- **Single Domain Model**: No CQRS — same model for read and write to keep complexity low
- **Repository Pattern**: `IRepository` interfaces in Domain, implementations in Infrastructure
- **Database Selection**: SQL Server (production), SQLite (tests), with MySQL/PostgreSQL support via config
- **Security**: JWT Bearer tokens, PBKDF2 password hashing, role-based authorization (`Admin` / `Customer`)
- **Payment**: Stripe integration via Payment microservice
- **Email**: Brevo (Sendinblue) integration via Notification microservice
- **WhatsApp**: OpenWA Docker container for WhatsApp Web automation

### Service Dependencies

```
Cart → Restaurants (menu items)
Orders → UsersManagement (user info), Notification (email)
Payment → Orders (order data), Notification (email)
Cart/Orders/Payment → Notification (order status emails)
```

## Data Model

### Main Entities

- **User** (UsersManagement): Email, Name, PasswordHash, Role, IsActive
- **Restaurant** (Restaurants): Name, Description, Address, Phone, IsActive
- **MenuItem** (Restaurants): RestaurantId, Name, Price, Category, Stock, IsAvailable
- **Category** (Restaurants): Name, Description, IsActive
- **Cart** (Cart): UserEmail, TotalPrice, Enabled — has many **CartItems** (MenuItemId, Quantity, UnitPrice)
- **Order** (Orders): UserId, RestaurantId, Status, TotalAmount, DeliveryAddress — has many **OrderItems**
- **Order Statuses**: Pending → Confirmed → Paid → Preparing → InDelivery → Delivered | Cancelled
- **EmailQueue** (Notification): ToEmail, Subject, Body, Status, RetryCount
- **NotificationQueue** (Notification): PhoneNumber, Message, OrderId, Status, RetryCount

### Seed Data

On first run, each service auto-seeds its database via `EnsureCreatedAsync()` + `SeedData`:

- **UsersManagement**: Admin user (`luis@mail.com` / `123456`)
- **Restaurants**: Pizza Palace (3 menu items) + Burger House (3 menu items)

## API Endpoints

### Auth (`/api/auth`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/login` | — | Login, returns JWT |
| POST | `/register` | — | Register new user |
| POST | `/change-password` | Required | Change current user password |
| POST | `/session/reset` | Required | Reset OpenWA WhatsApp session |
| GET | `/qr/{sessionId}` | Required | Get WhatsApp QR code (base64) |

### Users (`/api/users`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/` | Admin | List all users |
| GET | `/my` | Required | Get current user profile |
| GET | `/{email}` | Admin | Get user by email |
| PUT | `/{email}` | Admin | Update user |
| DELETE | `/{email}` | Admin | Delete user |

### Restaurants (`/api/restaurants`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/` | — | List all restaurants |
| GET | `/{id}` | — | Get restaurant by ID |
| POST | `/` | Admin | Create restaurant |
| PUT | `/{id}` | Admin | Update restaurant |
| DELETE | `/{id}` | Admin | Delete restaurant |

### MenuItems (`/api/menuitems`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/` | — | List all menu items |
| GET | `/{id}` | — | Get menu item by ID |
| GET | `/restaurant/{restaurantId}` | — | Items by restaurant |
| POST | `/` | Admin | Create menu item |
| PUT | `/{id}` | Admin | Update menu item |
| DELETE | `/{id}` | Admin | Delete menu item |

### Cart (`/api/cart`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/` | Required | Get current user's cart |
| GET | `/admin` | Admin | Get all carts |
| POST | `/items` | Required | Add item to cart |
| PUT | `/items` | Required | Update cart item quantity |
| DELETE | `/items/{cartItemId}` | Required | Remove item from cart |
| DELETE | `/` | Required | Clear cart |
| POST | `/checkout` | Required | Checkout (disables cart) |

### Orders (`/api/orders`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/` | Admin | List all orders |
| GET | `/my` | Customer | Get current user's orders |
| GET | `/{id}` | Required | Get order by ID |
| POST | `/` | Customer | Create order |
| POST | `/{id}/confirm` | Customer | Confirm order |
| POST | `/{id}/pay` | Customer | Process payment |
| PUT | `/{id}/status` | Admin | Update order status |
| DELETE | `/{id}` | Required | Cancel order |
| GET | `/payment/success` | — | Payment success callback |
| GET | `/payment/cancel` | — | Payment cancel callback |

### Payment (`/api/payment`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/create-payment-intent` | Customer | Create Stripe payment intent |
| POST | `/webhook` | — | Stripe webhook handler |

### Messages (`/api/messages`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/` | Admin | List all messages (email + WhatsApp) |
| POST | `/` | Admin | Create message (`type: "email"` or `"whatsapp"`) |

## Configuration

The `appsettings.json` per service supports the following structure:

```json
{
  "JWTKey": "your-256-bit-secret",
  "DatabaseSettings": {
    "Provider": "SqlServer",
    "ConnectionStrings": {
      "SqlServer": "Server=.;Database=ServiceDB;Trusted_Connection=True;TrustServerCertificate=True;",
      "SQLite": "Data Source=ServiceDB.db;"
    }
  },
  "Stripe": {
    "SecretKey": "sk_test_...",
    "WebhookSecret": "whsec_..."
  },
  "Brevo": {
    "ApiKey": "xkeysib-..."
  },
  "Microservices": {
    "OpenWA": "http://localhost:3000",
    "RestaurantsApi": "http://localhost:5001",
    "OrdersApi": "http://localhost:5003"
  }
}
```

### Database

Each service independently supports:
- **SqlServer** (default for production)
- **SQLite** (default for tests)
- **MySQL** / **PostgreSQL** (via config)

Schema is auto-created on startup via `EnsureCreatedAsync()`.

### JWT

Shared `JWTKey` across all services. Token contains user email (ClaimTypes.Name) and roles.

### Stripe

- `POST /api/payment/create-payment-intent`: Creates a Stripe PaymentIntent
- `POST /api/payment/webhook`: Listens for `payment_intent.succeeded` / `payment_intent.payment_failed` events

### Brevo

Transactional email API used by Notification service for order confirmations, payment receipts, etc.

### OpenWA

Docker-based WhatsApp Web automation running on `localhost:3000`. Used by Auth endpoints for QR code generation and session management.

## Running

### Prerequisites

- .NET 8 SDK
- Docker Desktop (for OpenWA)
- SQL Server (optional, can use SQLite)

### Quick Start

```bash
./start-services.sh
```

This automatically:
1. Clones and starts OpenWA Docker container (`localhost:3000`)
2. Builds and starts all 6 microservices (ports 5001–5006)
3. Opens Swagger UIs in the browser

### Stop

Press `Ctrl+C` to stop all services gracefully.

## Tests

### Unit Tests (xUnit + Moq + FluentAssertions)

Test service logic and controllers with mocked dependencies.

```bash
dotnet test **/*.UnitTests.csproj
```

| Service | Tests |
|---|---|
| Restaurants | 31 |
| Cart | 10 |
| Orders | 26 |
| Payment | 7 |
| UsersManagement | 20 |
| Notification | 12 |
| **Total** | **106** |

### Integration Tests (WebApplicationFactory + SQLite)

End-to-end HTTP tests with in-memory SQLite database and `Program` class integration.

```bash
dotnet test **/*.IntegrationTests.csproj
```

| Service | Tests |
|---|---|
| Restaurants | 6 (pre-existing serialization issue) |
| Cart | 3 |
| Orders | 5 |
| Payment | 2 |
| UsersManagement | 6 |
| Notification | 2 |
| **Total** | **24** |

> Note: Restaurants integration tests fail due to `ReferenceHandler.Preserve` JSON serialization mismatch between controller config and test deserialization — pre-existing issue.

## Screenshots

<img src="img/CartMicroServiceApiNet.png" width="90%" alt="CartMicroServiceApiNet">
<img src="img/NotificationMicroServiceApiNet.png" width="90%" alt="NotificationMicroServiceApiNet">
<img src="img/OrdersMicroServiceApiNet.png" width="90%" alt="OrdersMicroServiceApiNet">
<img src="img/PaymentMicroServiceApiNet.png" width="90%" alt="PaymentMicroServiceApiNet">
<img src="img/RestaurantsMicroServiceApiNet.png" width="90%" alt="RestaurantsMicroServiceApiNet">
<img src="img/UsersManagementMicroServiceApiNet.png" width="90%" alt="UsersManagementMicroServiceApiNet">

[DeepWiki moraisLuismNet/DeliverySystemMicroServicesApiNet](https://deepwiki.com/moraisLuismNet/DeliverySystemMIcroServicesApiNet)
