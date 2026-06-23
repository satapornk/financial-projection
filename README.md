# Financial Projection Platform

Personal financial tracking and projection web app — record income, expenses, assets, and debts monthly; view financial health ratios; simulate future net worth.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | ASP.NET Core 9 Web API |
| Database | SQL Server + EF Core 9 |
| Auth | Google OAuth2 → JWT (Bearer) |
| Frontend | React 19 + TypeScript + Vite 8 |
| Styling | Tailwind CSS 4 |
| State | TanStack Query 5 + Zustand 5 |
| Charts | ApexCharts (react-apexcharts) |
| Deployment | IIS (ASP.NET Core Module v2) |

## Project Structure

```
FinancialProjection/
├── src/
│   ├── FinancialProjection.API/        # ASP.NET Core Web API
│   │   ├── Controllers/                # Auth, LineItems, Entries, Dashboard, Projection
│   │   ├── Data/AppDbContext.cs
│   │   ├── DTOs/
│   │   ├── Models/                     # ApplicationUser, LineItem, MonthlyEntry, ProjectionSettings
│   │   ├── Services/                   # FinancialRatioService, ProjectionService, SeedDataService, TokenService
│   │   └── Program.cs
│   └── FinancialProjection.Web/        # React + Vite frontend
│       └── src/
│           ├── api/                    # Axios API clients
│           ├── components/             # YearGrid, RatioCards, Charts, ProjectionForm, Layout
│           ├── hooks/                  # useAuth, useEntries, useLineItems, useRatios, useProjection, useDashboardTrend
│           ├── pages/                  # LoginPage, DataEntryPage, DashboardPage, ProjectionPage, AuthCallback
│           └── types/index.ts
├── tests/
│   └── FinancialProjection.Tests/      # xUnit — 45 tests total
├── tasks/
│   ├── plan.md                         # Implementation plan
│   └── todo.md                         # Task checklist (all phases done)
└── SPEC.md                             # Product specification
```

## Prerequisites

- .NET 9 SDK
- Node.js 20+
- SQL Server (LocalDB works for dev)
- Google OAuth2 credentials

## Local Development

### 1. Database

```bash
cd src/FinancialProjection.API
dotnet ef database update
```

### 2. Backend config

Edit `src/FinancialProjection.API/appsettings.json` (or use `appsettings.Development.json`):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FinancialProjection;Trusted_Connection=True"
  },
  "Jwt": {
    "Key": "<32+ char random string>",
    "Issuer": "FinancialProjection",
    "Audience": "FinancialProjection",
    "ExpiryDays": 30
  },
  "Authentication": {
    "Google": {
      "ClientId": "<your-client-id>",
      "ClientSecret": "<your-client-secret>"
    }
  },
  "Cors": {
    "AllowedOrigins": [ "http://localhost:5173" ]
  }
}
```

### 3. Install frontend dependencies

```bash
npm install --prefix src/FinancialProjection.Web
```

### 4. Run (from repo root)

Open two terminals:

```bash
# Terminal 1 — API at https://localhost:7001
npm run backend

# Terminal 2 — Frontend at http://localhost:5173
npm run dev
```

The Vite dev server proxies `/api/*` to the backend automatically.

### 5. Run tests

```bash
cd tests/FinancialProjection.Tests
dotnet test
# 45 tests — FinancialRatioServiceTests (17), ProjectionServiceTests (12), LineItemSeedTests (16)
```

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/health` | Health check |
| GET | `/api/v1/auth/google` | Initiate Google OAuth |
| GET | `/api/v1/auth/callback` | OAuth callback → JWT |
| GET | `/api/v1/lineitems` | Get line items by tab/year |
| POST | `/api/v1/lineitems` | Create custom line item |
| DELETE | `/api/v1/lineitems/{id}` | Delete line item |
| POST | `/api/v1/lineitems/copy-to-year` | Copy items to next year |
| GET | `/api/v1/entries/grid` | Get monthly grid data |
| PUT | `/api/v1/entries` | Upsert a cell value |
| GET | `/api/v1/dashboard/ratios` | Financial ratios for a month |
| GET | `/api/v1/dashboard/trend` | Trend data (year or all-time) |
| GET | `/api/v1/projection/settings` | Get projection settings |
| PUT | `/api/v1/projection/settings` | Save projection settings |
| GET | `/api/v1/projection/scenario` | Run scenario projection |
| GET | `/api/v1/projection/goal` | Calculate goal PMT |

## IIS Deployment

Build artifacts:

```bash
# API
dotnet publish src/FinancialProjection.API -c Release -o ./publish/api

# Frontend
cd src/FinancialProjection.Web
npm run build
# output: dist/
```

Both `src/FinancialProjection.API/web.config` and `src/FinancialProjection.Web/public/web.config` are included for IIS configuration (ASP.NET Core Module v2 + SPA rewrite rules).

Set production config via environment variables or `appsettings.Production.json` — never commit secrets.
