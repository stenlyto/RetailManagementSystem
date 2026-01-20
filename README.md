# Retail Management System

A distributed retail management system consisting of two separate applications:

- **Store Application** - Individual store instances (e.g., Billa Lyulin, Billa Dianabad)
- **Central Application** - Headquarters system that synchronizes with all stores

## Architecture Overview

```
┌─────────────────────┐     ┌─────────────────────┐
│   Store App         │     │   Store App         │
│   (Billa Lyulin)    │     │   (Billa Dianabad)  │
│   Port: 5100        │     │   Port: 5101        │
│   DB: RetailStore_  │     │   DB: RetailStore_  │
│       Lyulin        │     │       Dianabad      │
└──────────┬──────────┘     └──────────┬──────────┘
           │                           │
           │                           │
           ▼                           ▼
┌───────────────────────────────────────────────────┐
│                    Apache Kafka                   │
│              (Asynchronous Messaging)             │
│                                                   │
│  Topics:                                          │
│  • store-to-central-product-sync                  │
│  • central-to-store-product-sync                  │
└───────────────────────────────────────────────────┘
           │                           │
           │                           │
           ▼                           ▼
┌─────────────────────────────────────────────────────┐
│                  Central API                        │
│                  Port: 5001                         │
│                  DB: RetailCentral                  │
│                                                     │
│  • Receives syncs from all stores via Kafka         │
│  • Pushes updates to specific stores via Kafka      │
│  • Many-to-many: Products can be in multiple stores │
└─────────────────────────────────────────────────────┘
```

## Technical Stack

- **.NET 9.0** - Server framework
- **Blazor Web App** - Interactive server-side web UI
- **Clean Architecture** - Domain-driven layered architecture
- **MediatR** - CQRS pattern with Commands and Queries
- **Entity Framework Core 9.0** - ORM with SQL Server (Code-First Migrations)
- **SQL Server** - Database (separate database per store + central)
- **Apache Kafka** - Asynchronous message broker for synchronization
- **Confluent.Kafka** - .NET Kafka client
- **AutoMapper** - Object-to-object mapping
- **Swagger/OpenAPI** - API documentation
- **Docker Compose** - Container orchestration
- **xUnit + Moq + FluentAssertions** - Unit testing

## Solution Structure

```
RetailManagementSystem/
├── RetailManagementSystem.Domain/              # Domain layer (entities, interfaces)
│   ├── Entities/
│   │   ├── Product.cs                          # Store product entity
│   │   ├── CentralProduct.cs                   # Central product entity
│   │   ├── Store.cs                            # Store entity
│   │   └── StoreProduct.cs                     # Many-to-many junction entity
│   ├── Repositories/                           # Repository interfaces
│   │   ├── IProductRepository.cs
│   │   ├── ICentralProductRepository.cs
│   │   └── IStoreRepository.cs
│   └── Services/                               # Domain service interfaces
│       ├── IProductService.cs
│       ├── ICentralProductService.cs
│       ├── IStoreService.cs
│       ├── ICentralSyncService.cs
│       ├── IStoreSyncService.cs
│       └── IMessagePublisher.cs
│
├── RetailManagementSystem.Application/         # Application layer (CQRS, mappings)
│   ├── Extensions/
│   │   └── ServiceCollectionExtensions.cs      # DI configuration
│   ├── Mappings/
│   │   └── ApiContractsMappingProfile.cs       # Domain → Response mappings
│   └── UseCases/
│       ├── Store/                              # Store API use cases
│       │   ├── Commands/                       # Create, Update, Delete
│       │   └── Queries/                        # Get, GetAll
│       └── Central/                            # Central API use cases
│           ├── Products/
│           │   ├── Commands/
│           │   └── Queries/
│           └── Stores/
│               ├── Commands/
│               └── Queries/
│
├── RetailManagementSystem.Infrastructure/      # Infrastructure layer
│   ├── Database/
│   │   ├── Models/                             # Database entities (*DbModel)
│   │   ├── Mappings/                           # AutoMapper profiles
│   │   ├── StoreDbContext.cs
│   │   └── CentralDbContext.cs
│   ├── Messaging/
│   │   ├── Consumers/                          # Kafka consumers
│   │   ├── Events/                             # Kafka event DTOs
│   │   ├── KafkaMessagePublisher.cs
│   │   └── Topics.cs
│   ├── Repositories/                           # Repository implementations
│   ├── Services/                               # Domain service implementations
│   └── Extensions/
│       ├── ServiceCollectionExtensions.cs      # Infrastructure DI
│       └── WebApplicationExtensions.cs         # Migrations & seeding
│
├── RetailManagementSystem.Api.Contracts/       # Shared API contracts
│   ├── Requests/
│   └── Responses/
│
├── RetailManagementSystem.Store.Api/           # Store application API
│   └── Controllers/
│
├── RetailManagementSystem.Central.Api/         # Central application API
│   └── Controllers/
│
├── RetailManagementSystem.Tests/               # Unit tests
│
├── RetailManagementSystem.Web/                 # Blazor Web UI
│   ├── Components/
│   │   ├── Layout/                             # Main layout, navigation
│   │   └── Pages/                              # Razor pages (Home, Stores, Products)
│   └── Services/
│       └── CentralApiService.cs                # HTTP client for Central API
│
├── docker-compose.yml                          # Docker orchestration
└── docker-compose.override.yml                 # Development overrides
```

## Database Schema

### Store Database

**Products Table**
| Field | Type |
|-------|------|
| Id | uniqueidentifier (PK) |
| Name | nvarchar(100) |
| Description | nvarchar(500) |
| Price | decimal(18,2) |
| MinPrice | decimal(18,2) |
| CreatedOn | datetime2 |
| UpdatedOn | datetime2 |

### Central Database

**Products Table**
| Field | Type |
|-------|------|
| Id | uniqueidentifier (PK) |
| Name | nvarchar(100) |
| Description | nvarchar(500) |
| Price | decimal(18,2) |
| MinPrice | decimal(18,2) |
| CreatedOn | datetime2 |
| UpdatedOn | datetime2 |

**Stores Table**
| Field | Type |
|-------|------|
| Id | uniqueidentifier (PK) |
| Code | nvarchar(50) (unique) |
| Name | nvarchar(100) |
| ApiUrl | nvarchar(500) |
| IsActive | bit |
| CreatedOn | datetime2 |

**StoreProducts Table** (Many-to-Many Junction)
| Field | Type |
|-------|------|
| StoreId | uniqueidentifier (FK → Stores) |
| ProductId | uniqueidentifier (FK → Products) |
| CreatedFromCentral | bit |
| CreatedOn | datetime2 |

## Running the Application

### Prerequisites

- .NET 9.0 SDK
- Docker Desktop

### Option 1: Run with Docker Compose (Full Stack)

```bash
# Start all services (APIs + Infrastructure)
docker-compose up -d

# View logs
docker-compose logs -f

# Stop all services
docker-compose down

# Stop and remove volumes (clean slate)
docker-compose down -v
```

### Option 2: Run Locally (Development)

1. **Start Infrastructure** (SQL Server, Kafka, Zookeeper):

```bash
docker-compose up -d sqlserver kafka zookeeper kafka-ui
```

2. **Run Central API** (in one terminal):

```bash
dotnet run --project RetailManagementSystem.Central.Api
# Runs on http://localhost:5001
```

3. **Run Store API** (in another terminal):

```bash
dotnet run --project RetailManagementSystem.Store.Api
# Runs on http://localhost:5100
```

4. **Run Web UI** (optional, in another terminal):

```bash
dotnet run --project RetailManagementSystem.Web
# Runs on http://localhost:5200
```

### Services & Ports

| Service        | Port | Description                 |
| -------------- | ---- | --------------------------- |
| SQL Server     | 1433 | Database server             |
| Zookeeper      | 2181 | Kafka coordination          |
| Kafka          | 9092 | Message broker              |
| Kafka UI       | 8080 | Web UI for Kafka monitoring |
| Central API    | 5001 | Headquarters API            |
| Store Lyulin   | 5100 | Billa Lyulin store          |
| Store Dianabad | 5101 | Billa Dianabad store        |
| Web UI         | 5300 | Blazor management dashboard |

### Web Interfaces

- **Management Dashboard**: http://localhost:5300 (Blazor Web UI)
- **Central API Swagger**: http://localhost:5001/swagger
- **Store Lyulin Swagger**: http://localhost:5100/swagger
- **Store Dianabad Swagger**: http://localhost:5101/swagger
- **Kafka UI**: http://localhost:8080

## API Endpoints

### Store API

| Method | Endpoint               | Description                       |
| ------ | ---------------------- | --------------------------------- |
| GET    | /api/products          | Get all products in this store    |
| GET    | /api/products/{id}     | Get product by ID                 |
| POST   | /api/products          | Create product (syncs to Central) |
| PUT    | /api/products/{id}     | Update product (syncs to Central) |
| DELETE | /api/products/{id}     | Delete product (syncs to Central) |
| POST   | /api/sync/receive      | Receive product from Central      |
| DELETE | /api/sync/receive/{id} | Receive delete from Central       |

### Central API

| Method       | Endpoint                            | Description                                     |
| ------------ | ----------------------------------- | ----------------------------------------------- |
| **Stores**   |
| GET          | /api/stores                         | Get all registered stores                       |
| GET          | /api/stores/{id}                    | Get store by ID                                 |
| POST         | /api/stores                         | Register a new store                            |
| DELETE       | /api/stores/{id}                    | Remove a store                                  |
| **Products** |
| GET          | /api/products                       | Get all products                                |
| GET          | /api/products/{id}                  | Get product by ID                               |
| GET          | /api/products/by-store/{storeId}    | Get products for a specific store               |
| POST         | /api/products                       | Create product for stores (syncs to stores)     |
| PUT          | /api/products/{id}                  | Update product (syncs to all associated stores) |
| DELETE       | /api/products/{id}                  | Delete product (syncs to all associated stores) |
| POST         | /api/products/{id}/stores/{storeId} | Add product to a store                          |
| DELETE       | /api/products/{id}/stores/{storeId} | Remove product from a store                     |
| POST         | /api/sync/receive                   | Receive product from a store                    |
| DELETE       | /api/sync/receive/{id}              | Receive delete from a store                     |

## Web UI (Blazor)

The project includes a Blazor Web App that provides a management dashboard for the Central API.

### Features

- **Dashboard** - Overview of stores and products count, API connection status
- **Stores Management** - View, create, and delete stores
- **Products Management** - Full CRUD operations for products
  - Create products and assign to multiple stores
  - Edit product details (name, description, price, min price)
  - Manage store associations (add/remove products from stores)
  - Delete products

### Running the Web UI

```bash
dotnet run --project RetailManagementSystem.Web
# Opens on http://localhost:5200
```

The Web UI connects to the Central API at `http://localhost:5001` by default. This can be configured in `appsettings.json`:

```json
{
  "CentralApi": {
    "BaseUrl": "http://localhost:5001"
  }
}
```

## Synchronization Flow

### Store → Central (via Kafka)

1. Store creates/updates/deletes a product
2. Event published to `store-to-central-product-sync` topic
3. Central API consumes event and updates its database
4. If product updated, Central propagates to all OTHER stores with this product

### Central → Store (via Kafka)

1. Central creates/updates/deletes a product for specific stores
2. Event published to `central-to-store-product-sync` topic
3. Target Store APIs consume events filtered by their store code
4. Store updates local database

## Testing

Run unit tests:

```bash
dotnet test RetailManagementSystem.Tests
```

Tests include:

- `StoreProductServiceTests` - Store product CRUD operations
- `CentralProductServiceTests` - Central product operations with multi-store sync

## Environment Variables

| Variable                             | Description           | Example                                            |
| ------------------------------------ | --------------------- | -------------------------------------------------- |
| `ConnectionStrings__StoreDatabase`   | Store DB connection   | `Server=sqlserver;Database=RetailStore_Lyulin;...` |
| `ConnectionStrings__CentralDatabase` | Central DB connection | `Server=sqlserver;Database=RetailCentral;...`      |
| `Store__Code`                        | Store identifier      | `BILLA-LYULIN`                                     |
| `Store__Name`                        | Store display name    | `Billa Lyulin`                                     |
| `Kafka__BootstrapServers`            | Kafka broker address  | `kafka:29092`                                      |

## Troubleshooting

### Database Connection Issues

```bash
# Check if SQL Server container is running and healthy
docker ps --filter "name=retail-sqlserver"

# View SQL Server logs
docker logs retail-sqlserver
```

### Kafka Issues

```bash
# Check Kafka container status
docker ps --filter "name=retail-kafka"

# View Kafka logs
docker logs retail-kafka

# List topics via Kafka UI
# Open http://localhost:8080
```

### Clean Restart

```bash
# Stop everything and remove volumes
docker-compose down -v

# Start fresh
docker-compose up -d sqlserver kafka zookeeper kafka-ui
```

## Notes

- Databases are auto-created via EF Core Migrations on startup
- Demo stores (Billa Lyulin, Billa Dianabad) are seeded automatically in Central
- Swagger UI available at `/swagger` for all APIs
- No authentication implemented (demo purposes)
- Kafka topics are auto-created on first message
- Products can belong to multiple stores (many-to-many relationship)
