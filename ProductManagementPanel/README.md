# 🏭 Product Management Panel

A production-like **ASP.NET Core 8 MVC** admin panel for a machinery company —
manage products, categories, suppliers, stock movements and users, with a
dashboard, audit logging, full **EN/TR localization**, a **JWT-protected REST API**,
security hardening and an automated **test suite**.

Built to be **clean, realistic and interview-ready**: layered architecture, SOLID
where it earns its keep, and no overengineering.

> **Stack:** ASP.NET Core 8 MVC · EF Core 8 (SQLite) · ASP.NET Core Identity · JWT + Swagger · Bootstrap 5 · Chart.js · SweetAlert2 · ClosedXML · xUnit

---

## ✨ Features

**Authentication & authorization**
- Register, login, logout, **forgot / reset password** (Base64Url-safe tokens)
- Cookie auth for the MVC UI, **JWT Bearer** for the API
- Role-based authorization (**Admin / User**), account lockout, last-login tracking
- **User & role management** (admin): assign roles, activate/deactivate accounts — with guards (no self-lockout, keep ≥1 admin)
- **Profile page**: change your own name & password
- Demo one-click admin login (Development only)

**Product management**
- List with **search, category filter, sortable columns, pagination**
- Create / edit / **soft delete**, **CSV + Excel export**, **Excel import** (auto-creates missing categories)
- Full audit columns (CreatedAt/By, UpdatedAt/By, IsDeleted)

**Master data**
- **Categories** (CRUD, product counts, rename cascades to products)
- **Suppliers** (CRUD, contact info); products link to a supplier by FK

**Inventory**
- **Stock movements** (in/out) with history; a stock-out can't exceed current stock
- **Low-stock alert bell** in the navbar (badge + dropdown)

**Dashboard**
- Stat cards (products, categories, stock, inventory value)
- **Charts** (products by category, stock distribution) via Chart.js
- Recently added + **low-stock** widgets

**Audit log** (admin) — tracks product/category/supplier/user/stock/login-logout actions, filterable.

**Cross-cutting**
- 🌍 **EN / TR** everywhere (UI, validation, product & category names, dates) with a flag switcher
- 🎨 Custom "Aurora" theme, skeleton loading, hover/entrance animations, toasts, empty states
- 🔐 CSP + security headers, secrets in user-secrets, global error middleware, Serilog-ready logging
- 🧪 xUnit + Moq + EF InMemory tests for the service layer

---

## 🧱 Architecture

Layered, with thin controllers delegating to a service layer over a lightweight
repository. The **same services** back both the MVC UI and the REST API.

```mermaid
flowchart TD
    subgraph Clients
      B[Browser - Razor Views]
      A[API client / mobile / Swagger]
    end

    B -->|cookie auth| MVC[MVC Controllers]
    A -->|JWT Bearer| API[API Controllers]

    MVC --> SVC[Service Layer<br/>Product / Category / Supplier / StockMovement / UserAdmin / Dashboard / Audit / Token]
    API --> SVC

    SVC --> REPO[Repository&lt;T&gt; - IQueryable seam]
    REPO --> EF[EF Core DbContext]
    EF --> DB[(SQLite)]

    SVC -. cross-cutting .-> X[Localization · Audit · Security headers · Error middleware]
```

**Why these choices**
- **Thin controllers → service layer** — all business rules live in services (SRP); controllers only do HTTP/validation.
- **Lightweight repository returning `IQueryable`** — a testable seam without re-implementing EF; filtering/paging still translate to SQL.
- **Soft delete via EF global query filters** — deleted rows vanish from every query automatically.
- **Cookie for MVC, JWT for API** — the right tool per surface; both share the same Identity store and service layer.
- **Category as a string, Supplier as a FK** — pragmatic: categories drive dropdowns without a migration of legacy rows; suppliers show a real relationship.
- **Localization keyed by Turkish text** — Turkish falls back to the key, only one English `.resx` is authored.

---

## 🗃️ Data model

```mermaid
erDiagram
    ApplicationUser ||--o{ AspNetUserRoles : has
    Category ||..o{ Product : "by name (string)"
    Supplier ||--o{ Product : supplies
    Product ||--o{ StockMovement : records

    Product {
      int Id PK
      string Name
      decimal Price
      int StockQuantity
      string Category
      int SupplierId FK
      bool IsDeleted
    }
    Supplier {
      int Id PK
      string Name
      string Email
      bool IsDeleted
    }
    Category {
      int Id PK
      string Name
      bool IsDeleted
    }
    StockMovement {
      int Id PK
      int ProductId FK
      int Type "In/Out"
      int Quantity
      int StockAfter
    }
    AuditLog {
      int Id PK
      string ActionType
      string UserEmail
      datetime Timestamp
    }
```

---

## 📁 Project structure

```
ProductManagementPanel/
├── Controllers/            Thin HTTP layer (MVC) + Api/ (JWT REST)
├── Services/               Business logic (Product, Category, Supplier, StockMovement, UserAdmin, Dashboard, Audit, Token, CurrentUser)
├── Repositories/           IRepository<T> + Repository<T>
├── Data/                   DbContext + DbInitializer (migrate & seed)
├── Models/                 Entities + constants (roles, audit actions, settings)
├── ViewModels/ · Dtos/     View models and API DTOs
├── ViewComponents/         StockAlerts (navbar bell)
├── Helpers/                CSV/Excel export-import, formatting
├── Middleware/             Error handling + security headers
├── Resources/              SharedResource.en.resx (localization)
├── Views/                  Razor views + Shared layouts/partials
├── Migrations/             EF Core migrations
├── wwwroot/                css/site.css (theme) + js/site.js
└── Program.cs              Composition root

ProductManagementPanel.Tests/   xUnit + Moq + EF InMemory (service-layer tests)
```

---

## 🚀 Getting started

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). No database server needed — uses **SQLite** (a `.db` file is created on first run).

```bash
cd ProductManagementPanel
dotnet restore
dotnet run
```

On first start the app **applies migrations and seeds** roles, an admin account,
categories, suppliers and sample products automatically.

**Sign in** at the URL shown (e.g. `http://localhost:5000`):

| Role | Email | Password |
|------|-------|----------|
| **Admin** | `admin@productpanel.com` | `Admin123!` |

New sign-ups get the `User` role. In Development, a one-click **Demo Admin Login** is on the login page.

---

## 🔐 Security & secrets

The seed admin password and JWT signing key are **not stored in `appsettings.json`**.
Config is read: `appsettings.json` → **User Secrets** (dev) → **environment variables** (prod).

```bash
dotnet user-secrets set "SeedAdmin:Password" "YourStrongPassword!"
dotnet user-secrets set "Jwt:Key" "a-long-random-signing-key"
```
Prod equivalents: `SeedAdmin__Password`, `Jwt__Key`.

Hardening in place: PBKDF2 password hashing, anti-forgery tokens, role-based auth,
account lockout, HttpOnly/SameSite cookies, EF parameterized queries, Razor output
encoding, over-posting protection, open-redirect checks, a **CSP + security-headers**
middleware, and Demo Admin Login **disabled outside Development**.

---

## 🔌 REST API (JWT + Swagger)

A JWT-protected API lives under `/api` (MVC keeps the cookie; the API uses `Bearer`).

- **Swagger UI** (Development): `/swagger` — click **Authorize**, paste a token.
- `POST /api/auth/login` → `{ email, password }` → JWT + expiry.
- `GET/POST/DELETE /api/products` (+ `GET /api/products/{id}`) — require `Authorization: Bearer <token>`.

The API reuses `IProductService`, so audit/soft-delete behave identically to the UI.

---

## 🧪 Tests

```bash
cd ../ProductManagementPanel.Tests
dotnet test
```

xUnit + Moq + EF Core InMemory (isolated — no real data touched). Covers product
CRUD/soft-delete/filtering/sort, category uniqueness & rename-cascade, and
stock-movement rules (out can't exceed stock). **17 tests.**

---

## 🔧 Common commands

```bash
dotnet run                              # run (auto-migrate + seed)
dotnet test                             # run the test suite (from the Tests project)
dotnet ef migrations add <Name>         # after model changes
dotnet ef database update               # apply migrations manually
```

> Front-end libraries load via CDN, so there's no npm/node build step. Switching to
> SQL Server is a one-line provider change (`UseSqlite` → `UseSqlServer`) plus a fresh migration.
