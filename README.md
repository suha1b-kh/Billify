# Billify — Multi-Tenant SaaS Billing Platform

> A production-ready, multi-tenant billing management system built with **.NET 8**, following **Clean Architecture** and **CQRS** principles. Features real-time dashboard updates via **SignalR** and enterprise-grade patterns for scalability and maintainability.

---

## Project Overview

Billify is a full-stack billing platform that enables SaaS businesses to manage customers, services, invoices, payments, and subscriptions — all within a secure, tenant-isolated environment. Each tenant operates in complete data isolation, ensuring no cross-tenant data leakage.

### Key Features

- **Multi-Tenant Architecture** — Complete data isolation using EF Core global query filters
- **Customer & Service Management** — Create billable customer accounts and define services with flexible pricing (Flat / Usage-Based)
- **Invoice Generation** — Multi-line invoices with automatic tax calculation
- **Payment Processing** — Idempotent payments with outstanding balance validation and partial payment support
- **Real-Time Dashboard** — Live metrics powered by SignalR WebSockets (no polling)
- **Subscription Billing** — Plans and subscriptions for recurring revenue tracking
- **JWT Authentication** — Secure API with role-based access control
- **Admin Panel** — Modern dark-themed single-page UI served as static files

---

## Tech Stack

| Category | Technology |
|----------|------------|
| **Language** | C# 12, .NET 8 |
| **Architecture** | Clean Architecture, CQRS |
| **API** | ASP.NET Core Web API, RESTful endpoints |
| **ORM** | Entity Framework Core 8 |
| **Database** | SQL Server / PostgreSQL |
| **Real-Time** | SignalR (WebSockets) |
| **Mediator / CQRS** | MediatR (Commands, Queries) |
| **Validation** | FluentValidation |
| **Object Mapping** | AutoMapper |
| **Authentication** | JWT Bearer Tokens |
| **Password Hashing** | BCrypt.Net |
| **Logging** | Serilog (Console + File sinks) |
| **API Documentation** | Swagger / OpenAPI |
| **Frontend** | Vanilla HTML/CSS/JS, MUI-inspired design |
| **Health Checks** | ASP.NET Core Health Checks |

---

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Billify.Api                              │
│  Controllers, SignalR Hub, Middleware, Static Files (UI)     │
├─────────────────────────────────────────────────────────────┤
│                  Billify.Application                         │
│  CQRS Commands/Queries, Handlers, Validators,               │
│  DTOs, Interfaces                                           │
├─────────────────────────────────────────────────────────────┤
│                   Billify.Domain                             │
│  Entities, Value Objects, Enums                             │
├─────────────────────────────────────────────────────────────┤
│                Billify.Infrastructure                        │
│  EF Core DbContext, Repositories, Configurations,           │
│  Services, Migrations, Database Seeder                      │
└─────────────────────────────────────────────────────────────┘
```

### Design Patterns Used

| Pattern | Implementation |
|---------|---------------|
| **Clean Architecture** | 4-layer project structure with dependency inversion |
| **CQRS** | Separate Command and Query models via MediatR |
| **Repository Pattern** | Generic `IRepository<T>` with EF Core |
| **Unit of Work** | Transaction management via `IUnitOfWork` |
| **Global Query Filters** | Automatic tenant data isolation at DB level |
| **Middleware Pipeline** | Global exception handling + tenant resolution |

---

## Domain Model

```
Tenant
 ├── Users
 ├── CustomerAccounts
 ├── Services
 ├── Plans
 ├── Subscriptions ──→ Invoices
 └── Invoices
      ├── InvoiceLines ──→ Service
      └── Payments
```

### Core Entities

| Entity | Description |
|--------|-------------|
| **Tenant** | Root entity — complete data isolation per tenant |
| **CustomerAccount** | Billable customer with credit limit and status |
| **Service** | Billable offering (Flat or Usage-Based pricing) |
| **Invoice** | Financial claim with status lifecycle (Draft → Issued → Paid/Overdue) |
| **InvoiceLine** | Line items on an invoice (ServiceId × Quantity × UnitPrice) |
| **Payment** | Idempotent payment with method tracking |

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user (creates tenant) |
| POST | `/api/auth/login` | Login → JWT token |
| GET | `/api/dashboard` | Real-time billing metrics |
| POST | `/api/customeraccounts` | Create customer account |
| GET | `/api/customeraccounts` | List customers with balances |
| POST | `/api/services` | Create billable service |
| GET | `/api/services` | List services |
| POST | `/api/invoices` | Create multi-line invoice |
| GET | `/api/invoices` | List invoices with lines |
| POST | `/api/payments` | Process payment |
| POST | `/api/plans` | Create subscription plan |
| POST | `/api/subscriptions` | Create subscription |
| WS | `/hubs/revenue` | SignalR real-time events |

---

## Dashboard Metrics

| Metric | Calculation |
|--------|-------------|
| **Total Invoiced** | Sum of all issued/paid invoice amounts |
| **Total Paid** | Sum of all completed payments |
| **Outstanding Balance** | Total Invoiced − Total Paid |
| **MRR** | Monthly Recurring Revenue from active subscriptions |
| **Active Customers** | Count of active customer accounts |
| **Overdue Invoices** | Count of invoices past due date |

---

## Real-Time Events (SignalR)

| Event | Trigger |
|-------|---------|
| `InvoiceCreated` | New invoice issued |
| `InvoicePaid` | Payment processed successfully |
| `DashboardUpdated` | Any financial change |
| `CustomerCreated` | New customer account added |
| `CustomerBalanceUpdated` | Payment affects customer balance |

---

## Business Flows

### Invoice Creation Flow
```
Validate Customer (active?) → Validate Services (exist & active?)
→ Calculate Line Totals → Calculate Tax
→ Create Invoice (status: Issued) → Create InvoiceLines
→ Broadcast via SignalR
```

### Payment Processing Flow
```
Check Idempotency Key → Validate Invoice (not paid/cancelled?)
→ Validate Amount ≤ Outstanding Balance
→ Create Payment → Mark Invoice Paid (if fully paid)
→ Broadcast via SignalR
```

---

## Data Integrity Rules

- ✅ **Idempotent Payments** — Duplicate `IdempotencyKey` returns existing payment
- ✅ **Paid Invoice Protection** — Cannot cancel or re-pay a paid invoice
- ✅ **Outstanding Balance Validation** — Payment amount cannot exceed remaining balance
- ✅ **Tenant Isolation** — Global query filters enforce data boundaries at DB level

---

## How to Run

```bash
# 1. Apply database migration
dotnet ef database update --project Billify.Infrastructure --startup-project Billify.Api

# 2. Run the API (serves UI + API + SignalR)
dotnet run --project Billify.Api --urls "http://localhost:5000"

# 3. Open browser
# → http://localhost:5000          (Admin UI)
# → http://localhost:5000/swagger  (API docs)
```

### Test Credentials (Seeded Data)
| Email | Password | Role |
|-------|----------|------|
| admin@billify.com | Admin@123 | Admin |
| member@test.com | Member@123 | Member |

---

## Project Structure

```
Billify/
├── Billify.Api/                    # Presentation Layer
│   ├── Controllers/                # REST API endpoints
│   ├── Hubs/                       # SignalR hubs
│   ├── Middleware/                  # Exception + Tenant resolution
│   ├── Services/                   # SignalR notifier implementation
│   └── wwwroot/                    # Static files (Admin UI)
│
├── Billify.Application/            # Application Layer
│   ├── Common/Interfaces/          # Abstractions (DbContext, Tenant, Notifier)
│   ├── Common/Behaviours/          # MediatR pipeline (Validation)
│   ├── Features/                   # CQRS Commands, Queries, Handlers
│   │   ├── CustomerAccounts/
│   │   ├── Services/
│   │   ├── Invoices/
│   │   ├── Payments/
│   │   ├── Dashboard/
│   │   ├── Plans/
│   │   └── Subscriptions/
│   └── Mappings/                   # AutoMapper profiles
│
├── Billify.Domain/                 # Domain Layer
│   ├── Common/                     # BaseEntity
│   └── Entities/                   # Domain entities
│
└── Billify.Infrastructure/         # Infrastructure Layer
    ├── Configurations/             # EF Core entity configs
    ├── Persistence/                # DbContext, Repository, UoW
    ├── Services/                   # Tenant service
    └── Migrations/                 # EF Core migrations
```

---

## Skills Demonstrated

- Clean Architecture & SOLID principles
- CQRS with MediatR
- Entity Framework Core (Code-First, Migrations, Query Filters)
- ASP.NET Core Web API development
- Real-time communication with SignalR
- JWT authentication & authorization
- Design patterns (Repository, UoW, Mediator)
- Multi-tenancy implementation
- Financial domain modeling (Invoicing, Subscriptions)
- Frontend development (HTML/CSS/JS)
