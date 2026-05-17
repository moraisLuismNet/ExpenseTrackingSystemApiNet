# ExpenseTrackingSystemApiNet

Expense tracking API built with .NET 8 following Clean Architecture principles. Supports multiple database providers (SQL Server, MySQL, PostgreSQL, SQLite, MongoDB) with JWT authentication, PDF/CSV export, and budget alert emails.

## Key Features

- **Expense Management** — CRUD with pagination, filtering by month/year/category, and search
- **Category Management** — CRUD with automatic expense count tracking
- **Budget Management** — Monthly budgets with percentage tracking and overspend detection
- **Export** — CSV and PDF export with optional month/year/category filtering
- **Email Alerts** — Automatic budget warning emails at 75% and 100% via Brevo (Sendinblue)
- **Audit Logging** — Automatic audit trail for all entity changes
- **Authentication** — JWT-based registration, login, and password change
- **Rate Limiting** — Per-IP rate limiting (configurable)
- **Request Logging** — Automatic HTTP request/response logging

## Technology Stack

| Layer | Technology |
|---|---|
| **Runtime** | .NET 8.0 |
| **ORM** | Entity Framework Core 8.0 |
| **NoSQL** | MongoDB.Driver 2.29 |
| **Auth** | Microsoft.AspNetCore.Authentication.JwtBearer + BCrypt.Net |
| **PDF** | QuestPDF 2024.12 (Community License) |
| **Mapping** | AutoMapper 13.0 |
| **Validation** | FluentValidation 11.11 |
| **Testing** | xUnit, Moq, FluentAssertions, Microsoft.AspNetCore.Mvc.Testing |

## Project Structure

```
ExpenseTrackingSystemApiNet.sln
├── ExpenseTrackingSystemApiNet.Domain/       # Entities, enums, repository interfaces
│   ├── Entities/        (User, Expense, Category, Budget, AuditLog)
│   ├── Enums/           (AuditAction, DatabaseProvider)
│   ├── Interfaces/      (IExpenseRepository, ICategoryRepository, ...)
│   └── ValueObjects/    (Money)
│
├── ExpenseTrackingSystemApiNet.Application/  # Business logic, DTOs, interfaces
│   ├── DTOs/            (Auth, Expense, Category, Budget, Common)
│   ├── Interfaces/      (IExpenseService, IAuthService, IExportService, ...)
│   ├── Profiles/        (MappingProfile - AutoMapper)
│   ├── Services/        (ExpenseService, CategoryService, BudgetService)
│   └── Validators/      (FluentValidation validators)
│
├── ExpenseTrackingSystemApiNet.Infrastructure/  # Persistence, external services
│   ├── Auth/            (JwtService)
│   ├── Persistence/
│   │   ├── Relational/  (EF Core - AppDbContext, repositories, configurations)
│   │   └── Mongo/       (MongoDB - MongoDbContext, repositories)
│   └── Services/        (AuthService, EmailService, ExportService, AuditService)
│
├── ExpenseTrackingSystemApiNet.Api/          # API endpoints (controllers, middleware)
│   ├── Controllers/     (Auth, Expenses, Categories, Budgets, Export)
│   └── Middlewares/     (ExceptionHandling, RequestLogging, RateLimiting)
│
├── ExpenseTrackingSystemApiNet.UnitTests/     # Unit tests
└── ExpenseTrackingSystemApiNet.IntegrationTests/  # Integration tests
```

## Database

Supports **5 database providers** configured via `appsettings.json`:

| Provider | Key | Connection String Key |
|---|---|---|
| SQL Server | `SqlServer` (default) | `SqlServer` / `DefaultConnection` |
| MySQL | `MySql` | `MySql` |
| PostgreSQL | `PostgreSQL` | `PostgreSQL` |
| SQLite | `SQLite` | `SQLite` |
| MongoDB | `MongoDB` | `MongoDb` |


## Screenshots

<kbd><img src="img/01.png" width="90%" height="90%" alt="ExpenseTrackingSystemApiNet_01"></kbd>
<kbd><img src="img/02.png" width="90%" height="90%" alt="ExpenseTrackingSystemApiNet_02"></kbd>

### Entity Changes (Migrations)

For relational databases, EF Core migrations are applied via `EnsureCreated()` on startup (development). For production, use standard `dotnet ef migrations` commands:

```bash
dotnet ef migrations add MigrationName --project src/Infrastructure --startup-project src/Api
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

For MongoDB, indexes are auto-created on startup via `MongoDbContext`.

## API Endpoints

All endpoints except `POST /api/auth/register` and `POST /api/auth/login` require JWT Bearer token.

### Auth (`/api/auth`)
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/register` | No | Register new user |
| POST | `/login` | No | Login, returns JWT |
| POST | `/change-password` | Yes | Change password |

### Expenses (`/api/expenses`)
| Method | Endpoint | Description |
|---|---|---|
| GET | `/` | Paginated list (page, pageSize, month, year, categoryId, search) |
| GET | `/{id}` | Get by ID |
| POST | `/` | Create expense |
| PUT | `/{id}` | Update expense |
| DELETE | `/{id}` | Delete expense |
| GET | `/summary` | Current month summary |
| GET | `/summary/{month}/{year}` | Monthly summary |
| GET | `/months` | List months that have expenses |

### Categories (`/api/categories`)
| Method | Endpoint |
|---|---|
| GET | `/` |
| GET | `/{id}` |
| POST | `/` |
| PUT | `/{id}` |
| DELETE | `/{id}` |

### Budgets (`/api/budgets`)
| Method | Endpoint | Description |
|---|---|---|
| GET | `/` | All user budgets |
| GET | `/current` | Current month budget |
| GET | `/{monthYear}` | Get by monthYear (e.g., "2026-05") |
| POST | `/` | Create budget |
| PUT | `/{monthYear}` | Update budget |
| DELETE | `/{monthYear}` | Delete budget |

### Export (`/api/export`)
| Method | Endpoint | Params | Returns |
|---|---|---|---|
| GET | `/csv` | month?, year?, categoryId? | `text/csv` |
| GET | `/pdf` | month?, year?, categoryId? | `application/pdf` |

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (or any supported database)
- Optional: MongoDB (if using MongoDB provider)

### Configuration

Edit `appsettings.json` in `ExpenseTrackingSystemApiNet.Api`:

```json
{
  "DatabaseProvider": "SqlServer",
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=ExpenseTrackingDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
  },
  "Jwt": {
    "Key": "YourSecretKeyAtLeast32CharactersLong!",
    "Issuer": "ExpenseTrackingSystemApi",
    "Audience": "ExpenseTrackingSystemClient",
    "ExpirationInMinutes": "60"
  }
}
```

### Running the Application

#### Backend

```bash
cd ExpenseTrackingSystemApiNet.Api
dotnet run
```

The API starts at `http://localhost:5144`. Swagger UI is available at `http://localhost:5144/swagger`.

#### Frontend (Angular)

```bash
cd ExpenseTrackingSystemAngular
npm install
ng serve
```

The Angular app runs at `http://localhost:4200` and connects to `http://localhost:5144/api`.

### Email Flow

Budget warning emails are sent automatically via Brevo when:
- Total monthly spending reaches **75%** of the budget
- Total monthly spending reaches **100%** of the budget

Each warning is sent only once per budget (tracked via `Warning75Sent` / `Warning100Sent` flags).

Configure Brevo in `appsettings.json`:

```json
"Brevo": {
  "ApiKey": "your-brevo-api-key",
  "FromEmail": "sender@example.com",
  "FromName": "ExpenseTrackingSystemApiNet"
}
```

---

[DeepWiki moraisLuismNet/ExpenseTrackingSystemApiNet](https://deepwiki.com/moraisLuismNet/ExpenseTrackingSystemApiNet)
