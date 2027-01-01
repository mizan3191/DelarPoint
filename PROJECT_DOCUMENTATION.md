# DelarPoint — Project Documentation

> Complete reference for the **DelarPoint** dealer / sales management system: business purpose, architecture, UI design, third-party UI links, coding style, naming patterns, routes, database model, and the per-user dashboard widget system.

---

## 1. Project at a Glance

| Item | Value |
|---|---|
| **Solution** | `DelarPoint.sln` |
| **Repository root** | `E:\Our Products\ReadyProducts\DelarPoint\DelarPoint` |
| **Framework** | .NET 8, C# 12 |
| **UI framework** | Blazor Server (`InteractiveServer` render mode) |
| **Database** | Microsoft SQL Server (`DelarPointDB` on `DESKTOP-QJN4D7V\SQLEXPRESS`) |
| **ORM** | Entity Framework Core 8.0.7 |
| **Authentication** | Cookie authentication (`auth_token` cookie, 180 min) |
| **Roles** | `Administrator`, `Admin`, `Manager`, `Sales` |
| **Languages of the business** | Bengali / English (`Banglish` comments occasionally) |
| **Currency** | Bangladeshi Taka (`৳`) |

### What the application does
DelarPoint is a dealer/distribution management system covering:

- **Sales orders** for DSR / Staff, with delivery charge, discount, payments, returns, extra returns, damage returns and pre-orders.
- **DSR / Staff management** (called `Customer` in the legacy database/entity names, displayed as "Staff" / "DSR" in the UI).
- **Supplier / Company management** and purchase entry with supplier payments and dues.
- **Products, stock, categories, sizes, reorder levels, free product offers and price history**.
- **Damage product tracking**: damage stock, returns, handover to supplier and handover payments.
- **Receivables & payables**: DSR dues, SR discounts/payments, shop dues/payments, supplier dues/payments.
- **Expenses**: daily expenses and monthly expenses, plus product consumption/adjustment.
- **Staff salary**, **ledger / transaction history**, **charts & reports**, **database backup**, **license expiry**.
- **Per-user dashboard widgets** with an admin management screen.

---

## 2. Solution Structure

```text
DelarPoint/
├── DelarPoint.sln
├── README.md
├── PROJECT_DOCUMENTATION.md
├── .gitignore
│
├── DEALER.Domain/                 # Entities, DTOs, enums, widget definitions
│   ├── Entities/                  # EF entities (+ Entities/Users)
│   ├── Models/                    # DTOs / view models / report models
│   └── Widgets/
│       ├── Widget.cs              # Widget entity, WidgetComponents, WidgetType, defaults
│       └── DashboardSummary.cs    # Dashboard snapshot DTOs
│
├── DEALER.Infrastructure/         # EF Core DbContext
│   └── DEALERContext.cs
│
├── DEALER.DataAccess/             # Business/data managers
│   ├── Global.cs                  # global using directives
│   ├── Data/LookupData.sql        # lookup seed SQL script
│   ├── IFaces/                    # I* interfaces
│   └── Managers/                  # *Manager implementations + BaseDataManager
│
└── DEALER.Web/                    # Blazor Server web app
    ├── Program.cs                 # DI, auth, pipeline, widget bootstrap
    ├── Global.cs                  # global usings
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── Controllers/
    │   └── ReportsController.cs   # RDLC report API
    ├── Components/
    │   ├── App.razor              # HTML shell, CSS/JS includes
    │   ├── Routes.razor           # Router + AuthorizeRouteView
    │   ├── _Imports.razor         # Razor global usings
    │   ├── Layout/
    │   │   ├── MainLayout.razor(.css)
    │   │   ├── NavMenu.razor(.css)
    │   │   └── EmptyLayout.razor
    │   ├── Pages/                 # Routable pages grouped by module
    │   └── Widgets/               # Dashboard widgets + helpers (new)
    └── wwwroot/
        ├── app.css                # Global + dashboard/widget CSS
        ├── BoniyadiStyle.css
        ├── bootstrap/             # Local Bootstrap 5 files
        ├── js/download.js
        └── images (favicon.png, InvoiceLogo.jpg, Unify_Logo.png)
```

### Project references
- `DEALER.Web` → `DEALER.DataAccess` → `DEALER.Infrastructure` + `DEALER.Domain`.
- `DEALER.Domain` has no project dependencies (only EF Core Design package).

---

## 3. Technology Stack & Third-Party Links

### Core
| Technology | Version | Link |
|---|---|---|
| .NET / Blazor Server | 8.0 | https://learn.microsoft.com/aspnet/core/blazor/ |
| Entity Framework Core | 8.0.7 | https://learn.microsoft.com/ef/core/ |
| EF Core SQL Server | 8.0.7 | https://learn.microsoft.com/ef/core/providers/sql-server/ |
| Microsoft.Data.SqlClient | 5.2.2 | https://learn.microsoft.com/sql/connect/ado-net/ |

### UI & Front-end
| Library | Version / Source | Link |
|---|---|---|
| **Bootstrap 5** | Local files in `wwwroot/bootstrap`, layout/grid/buttons/tables/forms | https://getbootstrap.com/docs/5.3/ |
| **Radzen Blazor** | 7.1.7, Material theme (`<RadzenTheme Theme="material" />`) | https://blazor.radzen.com/ · https://blazor.radzen.com/docs/ |
| **Radzen Theming** | Theme variables / Material theme | https://blazor.radzen.com/theming |
| **Font Awesome Free 6** | CDN `cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css` | https://fontawesome.com/icons |
| **QuickGrid** | `Microsoft.AspNetCore.Components.QuickGrid` 8.0.7 | https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid |
| **Radzen Components** | `DialogService`, `NotificationService`, `RadzenDataGrid`, `RadzenComponents` | https://blazor.radzen.com/datagrid · https://blazor.radzen.com/dialog · https://blazor.radzen.com/notification |

### Documents, Reports & Export
| Library | Version | Purpose | Link |
|---|---|---|---|
| **QuestPDF** | 2025.7.0 | PDF invoices / reports (Community license) | https://www.questpdf.com/ |
| **ClosedXML** | 0.104.2 | Excel export/import | https://github.com/ClosedXML/ClosedXML |
| **DocumentFormat.OpenXml** | 3.2.0 | OpenXML manipulation | https://github.com/dotnet/Open-XML-SDK |
| **AspNetCore.Reporting** | 2.1.0 | RDLC report rendering to PDF (`ReportsController`) | https://www.nuget.org/packages/AspNetCore.Reporting |
| **System.Drawing.Common** | 9.0.8 | Image handling | https://www.nuget.org/packages/System.Drawing.Common |

> Note: Bootstrap, Radzen Material theme and Font Awesome provide the **third-party UI**; the dashboard uses its own self-contained `.dp-*` CSS in `wwwroot/app.css` and does not depend on Radzen theme CSS variables.

---

## 4. UI / UX Design

### 4.1 Application shell
- `App.razor` loads:
  1. Local Bootstrap CSS (`bootstrap/bootstrap.min.css`)
  2. `app.css` (global + dashboard/widget styles)
  3. Scoped CSS bundle (`DEALER.Web.styles.css`)
  4. `BoniyadiStyle.css`
  5. Font Awesome 6 CDN
  6. Radzen Material theme (`RadzenTheme Theme="material"`)
- `MainLayout.razor`:
  - Left sidebar (`NavMenu`) with a dark blue → purple gradient: `linear-gradient(180deg, rgb(5, 39, 103) 0%, #3a0647 70%)`.
  - Sticky top row (`#f7f7f7`, border `#d6d5d5`) showing logged-in username and **Logout** link.
  - Main content area `<article class="content px-4">` renders `@Body`.
  - `RadzenComponents @rendermode="InteractiveServer"` is mounted in the layout for dialogs/notifications.
- `EmptyLayout.razor` exists for pages without sidebar (e.g. login/print contexts).
- On desktop the sidebar is fixed-width `250px`, `100vh`, sticky; the top row is sticky. On small screens the layout stacks.

### 4.2 Sidebar navigation (`NavMenu.razor`)
- Brand/title at top from `CompanyInfo.Name`.
- Collapsible groups controlled by `ToggleSection` / `IsSectionOpen`; group titles act as accordion toggles.
- Visibility is role-driven with `<AuthorizeView Roles="...">`:
  - **Dashboard** (all roles)
  - **Sales** (`Admin,Manager,Sales,Administrator`): Sales Order, Product Sales History, DRS Sales History
  - **Due & Payment** (`Admin,Manager,Administrator`): DSR Due History, SR Payment History, Shop Payment History, Shop Due Payment
  - **Purchase** (`Admin,Manager,Administrator`): Purchases, Supplier Due History, Supplier Payment History
  - **Inventory / Products** (`Admin,Manager,Administrator`): Products, ReOrders
  - **Manage User** (`Admin,Manager,Administrator`): Staff, Staff Salary, Company, Manage User, **Dashboard Widgets** (nested `Admin,Administrator` only), My Business
  - **History** (`Admin,Manager,Administrator`): Transaction History, Chart History
  - **Database Backup** (`Admin,Administrator`): opens an in-page modal and downloads a zipped DB backup.
- The Backup modal is `Components/Layout/BackupModal.razor` (classes `.dp-backdrop`, `.dp-dialog`, `.dp-dialog-content` in `BackupModal.razor.css`). It is rendered by `NavMenu` right after `.nav-scrollable`, opened through the circuit-scoped `Services/BackupModalState`.

### 4.3 Visual language
- **Primary accent**: `#1b6ec2` (Bootstrap primary override in `app.css`), hover/border `#1861ac`.
- **Sidebar gradient**: `rgb(5, 39, 103)` → `#3a0647`; white nav text via `NavMenu.razor.css`.
- **Page background**: default light (white); cards/panels use `#ffffff` with border `#e5e9f0` and soft shadows.
- **Text colors used in dashboard**: heading `#0f172a`, body `#1e293b`, secondary `#475569`, muted `#64748b`, faint `#94a3b8`, borders `#eef2f7` / `#f1f5f9`.
- **Semantic colors**: success `#16a34a`, danger `#dc2626`, warning `#d97706` / `#b45309`, info `#0ea5e9`.
- **Typography**: `'Helvetica Neue', Helvetica, Arial, sans-serif`; dashboard title `1.35rem / 700`; stat value `1.42rem / 700`; body `0.84rem–0.92rem`.
- **Radii / shadows**: cards `14px` radius, buttons `7–9px` radius; subtle two-layer shadow `0 1px 2px … 0 6px 18px rgba(15,23,42,.04)`.

### 4.4 Page composition patterns
Existing CRUD / entry pages generally follow this pattern:

1. Top directives:
   ```razor
   @page "/Route"
   @rendermode @(new InteractiveServerRenderMode(prerender: false))
   ```
   (Admin pages also add `@attribute [Authorize(Roles = "...")]`.)
2. `<Message @ref="notificationComponent" />` at top for toast notifications.
3. Page header (`<h3>` or Radzen card/panel).
4. `RadzenDataGrid` (or plain table) for lists with paging/sorting/filtering, plus edit/print/delete action buttons.
5. Inline modal / popup (`bool Popup`) or `DialogService` for add/edit forms.
6. `NotificationService.Notify(...)` or `Message.Show(summary, detail, severity)` for feedback.
7. Managers are injected as private fields, commonly named `m_*` (e.g. `m_Order`, `m_Lookup`).

### 4.5 Dashboard UI (new)
The home page (`/`, `Home.razor`) is now a responsive widget dashboard:

- **Header**: company dashboard title, welcome line with user + date + last updated time; action buttons:
  - `Manage Widgets` (only for `Administrator` / `Admin`) → `/DashboardWidgets`
  - `Reset Layout` → resets the signed-in user's widgets to role defaults
  - `Refresh` → reloads the snapshot live
- **Widget grid**: 12-column CSS grid (`.dp-widget-grid`), gap `16px`.
  - Stat cards span 3 columns (`widget-col-3`), lists/quick actions span 4, wide lists `LowStockListWidget` spans 6, charts/recent orders span 8.
  - Responsive rules: ≤1399px stat cards become 4-span; ≤1199px cards/lists become 6-span and wide widgets 12-span; ≤767px everything is full width.
- **Stat card** (`StatCard.razor`): colored top border, tinted icon box, big value, title, subtitle, optional trend indicator, optional link icon.
- **Panel** (`WidgetShell.razor`): white card with title icon, "View all" link and body; used by charts, lists, tables.
- **Charts** are pure CSS bar charts (no chart library dependency) with compact money labels and hover tooltips (`title` attribute).
- **Loading / empty states**: spinner while loading; empty message for no data; friendly panel when no widgets are assigned.
- **Widget type colors** (shown in admin page badges):
  - Essential `#1b6ec2`
  - Alert `#b42318`
  - Notification `#a4620a`
- **Dashboard CSS** lives at the end of `wwwroot/app.css` under the `.dp-*` prefix and `.widget-col-*`, self-contained so it does not rely on any external theme variables.

---

## 5. Data Layer & Domain Model

### 5.1 DbContext
- `DEALERContext` in `DEALER.Infrastructure` exposes `DbSet<T>` for every table.
- Connection string name: `"BoniyadiDb"` in both `appsettings.json` and `appsettings.Development.json`:
  ```
  Server=DESKTOP-QJN4D7V\SQLEXPRESS;Database=DelarPointDB;User Id=SA;Password=...;
  Encrypt=False;TrustServerCertificate=True;MultipleActiveResultSets=True;App=EntityFramework;
  ```
- Explicit relationship configuration in `OnModelCreating` (restrict/no-action delete behaviors for `FreeProductOffer`, `DamageProductHandoverDetails`, `Order`, `OrderPaymentHistory`, `SRDiscount`, etc.).
- **No EF migrations** are used. Schema is expected to pre-exist; new tables (such as `dbo.Widgets`) are created idempotently at app startup using raw SQL.

### 5.2 Main entities by module

| Module | Entities |
|---|---|
| **Users / Company** | `User`, `Roles`, `UserGroupEnum`, `CompanyInfo`, `LicenseInfo` |
| **DSR / Staff** | `Customer` (UI: Staff/DSR), `CustomerPaymentHistory`, `CustomerType` (lookup), `StaffSalary`-related data |
| **Suppliers** | `Supplier`, `SupplierPaymentHistory` |
| **Products** | `Product`, `ProductCategory`, `ProductsSize`, `PriceHistory`, `ProductConsumption`, `FreeProductOffer`, `UnitOfMeasurement`, `Packaging` |
| **Sales** | `Order`, `OrderDetail`, `OrderPaymentHistory`, `PreOrder`, `PreOrderDetails` |
| **Sales returns** | `CustomerProductReturn`, `CustomerProductReturnDetails`, `ExtraReturnProduct`, `ExtraReturnProductDetails` |
| **Damage** | `DamageProduct`, `DamageProductReturn`, `DamageProductReturnDetails`, `DamageProductHandover`, `DamageProductHandoverDetails`, `DamageProductHandoverPaymentHistory` |
| **Purchases** | `Purchase`, `PurchaseDetail` |
| **Dues / discounts** | `SRDiscount`, `SRPaymentHistory`, `DSRShopDue`, `DSRShopPaymentHistory` |
| **Expenses / ledger** | `DailyExpense`, `Expense`, `TransactionHistory`, `ExpenseType`, `DailyExpenseType` |
| **Lookups** | `UnitOfMeasurement`, `ReasonofAdjustment`, `Packaging`, `ProductsSize`, `Road`, `ExpenseType`, `DailyExpenseType`, `CustomerType`, `PaymentMethod`, `ShippingMethod`, `Shop` |
| **Dashboard widgets** | `Widget` (new) |

### 5.3 Key business rules & formulas
- **Customer = DSR / Staff** in entity naming; **Supplier = Company / vendor**.
- **Order totals**:
  - `TotalAmount` = sum of detail `Price` + `DeliveryCharge`
  - `TotalDue` = `TotalAmount - (TotalPay + Discount)`
  - Only `!IsDeleted` orders count.
- **Receivable (DSR due)**: for each staff, the latest non-deleted `CustomerPaymentHistory` row (highest `Id`) gives `TotalDueAfterPayment`; sum where > 0.
- **Payable (Supplier due)**: same approach on `SupplierPaymentHistory` per supplier.
- **Profit (dashboard & charts)**: per order detail `(Quantity - ReturnQuantity) * (UnitPrice - BuyingPrice)`, minus order `Discount`, summed over orders, then minus expenses (daily + monthly) for net profit.
- **Stock value**: `StockQty * BuyingPrice`; selling value uses `SellingPrice`.
- **Low stock**: `StockQty <= ReOrderLevel` (active products).
- **Damage stock pending**: `DamageProduct` rows where `!IsReceived`; value = `UnitPrice * Quantity`.
- **Pending handover**: `DamageProductHandover` where `!IsReceived && !IsDeleted`; value = `TotalPrice`.
- **Cash / ledger balance**: latest non-deleted `TransactionHistory` row by `Id` gives `CurrentBalance`.
- **Dashboard collections today**: `CustomerPaymentHistory` where `!IsDeleted && PaymentDate` is today.
- **Today's expense**: daily expenses + monthly `Expense` rows dated today; month expense similarly for the current month.

### 5.4 Lookup seed data
- `DEALER.DataAccess/Data/LookupData.sql` contains the seed SQL for lookup tables (sizes, payment methods, categories, etc.).

---

## 6. Dashboard Widget System (New)

DelarPoint now mirrors the per-user widget architecture used in sibling projects (ClothShowroom / Diagnostic Management System), adapted to DelarPoint's real data and UI.

### 6.1 Architecture flow

```text
dbo.Widgets (UserId, WidgetComponentId, WidgetType, WidgetOrder)
        │
        ▼
IWidgetManager / WidgetManager
  ├─ EnsureWidgetsTableAsync()  → CREATE TABLE + seed role defaults
  ├─ GetUserWidgetsAsync(userId)
  ├─ IsAssignedAsync / AssignAsync / RemoveAsync / MoveAsync
  └─ ResetUserWidgetsAsync(userId, role)
        │
        ▼
Home.razor (interactive dashboard)
  ├─ loads DashboardSummary once via IDashboardManager
  ├─ loads the signed-in user's widgets (fallback = role defaults)
  ├─ resolves WidgetComponents → Razor component via WidgetRegistry
  └─ renders <DynamicComponent Type="..." Parameters="{ Context }" />
        │
        ▼
WidgetContext (Summary + UserId + Username + Role)
        │
        ▼
34 widget components in DEALER.Web.Components.Widgets
```

### 6.2 Files added for the widget feature

| File | Purpose |
|---|---|
| `DEALER.Domain/Widgets/Widget.cs` | `Widget` entity, `WidgetComponents` (34 values), `WidgetType`, display/role/column/default extension methods |
| `DEALER.Domain/Widgets/DashboardSummary.cs` | One-shot dashboard snapshot + list/chart item DTOs |
| `DEALER.DataAccess/IFaces/IWidgetManager.cs` | Widget assignment contract |
| `DEALER.DataAccess/IFaces/IDashboardManager.cs` | Dashboard snapshot contract |
| `DEALER.DataAccess/Managers/WidgetManager.cs` | Table creation/seeding + per-user CRUD/reorder/reset |
| `DEALER.DataAccess/Managers/DashboardManager.cs` | Real-data aggregation over DelarPoint tables |
| `DEALER.Web/Components/Widgets/WidgetContext.cs` | Per-render context passed to every widget |
| `DEALER.Web/Components/Widgets/WidgetRegistry.cs` | Maps enum value → Razor component by exact class name |
| `DEALER.Web/Components/Widgets/WidgetFormat.cs` | Money/number/date/trend formatting helpers |
| `DEALER.Web/Components/Widgets/StatCard.razor` | Shared stat-card UI |
| `DEALER.Web/Components/Widgets/WidgetShell.razor` | Shared panel UI for lists/tables/charts |
| `DEALER.Web/Components/Widgets/*Widget.razor` | 34 widget components |
| `DEALER.Web/Components/Pages/Home.razor` | New interactive widget dashboard at `/` |
| `DEALER.Web/Components/Pages/Account/DashboardWidgets.razor` | Admin widget management at `/DashboardWidgets` |
| `DEALER.Web/wwwroot/app.css` | Appended `.dp-*` dashboard/widget/admin styles |
| `DEALER.Web/Program.cs` | DI registration + startup table/seed initialization |
| `DEALER.DataAccess/Managers/AccountManager.cs` | Seeds role-default widgets when a new login user is created |

### 6.3 Database table

`dbo.Widgets` is created by `WidgetManager.EnsureWidgetsTableAsync()` if missing:

```sql
CREATE TABLE [dbo].[Widgets]
(
    [Id] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Widgets] PRIMARY KEY,
    [UserId] INT NOT NULL,
    [WidgetComponentId] INT NOT NULL,
    [WidgetType] INT NOT NULL,
    [WidgetOrder] INT NOT NULL
);

CREATE UNIQUE INDEX [IX_Widgets_UserId_WidgetComponentId]
    ON [dbo].[Widgets] ([UserId], [WidgetComponentId]);

CREATE INDEX [IX_Widgets_UserId_WidgetOrder]
    ON [dbo].[Widgets] ([UserId], [WidgetOrder]);
```

- `WidgetComponentId` stores the integer value of `WidgetComponents` enum.
- `WidgetType` stores the integer value of `WidgetType` (`Essentials=0`, `Alert=1`, `Notification=2`).
- One widget component can be assigned at most once per user (unique index).

### 6.4 Seeding & defaults
- **App startup**: `Program.cs` creates a DI scope and calls `IWidgetManager.EnsureWidgetsTableAsync()`. If the table is newly created (or completely empty), all existing users receive their role's default widget set. Failures are logged and do not stop the app.
- **New login user**: `AccountManager.CreateUser()` inserts the user's role-default widgets immediately after creating the `User`.
- **Missing widgets at runtime**: `Home.razor` falls back to `WidgetExtensions.GetRoleDefaults(role)` so the dashboard is never blank even if the table is empty or unreachable.
- **Role defaults**:
  - **Administrator / Admin** (18 widgets): today's sales/orders/month sales/collected/profit, receivable/payable, low stock alert, quick actions, sales last 7 days chart, recent orders, recent collections, top products, top DSR dues, top supplier dues, sales vs expense chart, recent purchases, low stock list.
  - **Manager** (16 widgets): similar operational set without recent collections/returns.
  - **Sales** (10 widgets): today's sales/orders/month sales/collected, quick actions, 7-day sales chart, recent orders, top products, top DSR dues, low stock list.
  - **Fallback / unknown role** (4 widgets): today's sales, orders today, quick actions, recent orders.
- **Reset**: both the dashboard's `Reset Layout` button (own account) and admin page's `Reset to Role Defaults` call `ResetUserWidgetsAsync(userId, role)`, deleting existing rows and re-inserting defaults in order.

### 6.5 Widget catalog (34 widgets)

| # | Enum / Component | Display Name | Group | Default Role(s) | Column Span |
|---:|---|---|---|---|---|
| 1 | `TodaySalesStatWidget` | Today's Sales (Stat Card) | Overview | All roles | 3 |
| 2 | `TodayOrdersStatWidget` | Orders Today (Stat Card) | Overview | All roles | 3 |
| 3 | `MonthSalesStatWidget` | This Month Sales (Stat Card) | Overview | Admin, Manager, Sales | 3 |
| 4 | `TotalSalesStatWidget` | All-time Sales (Stat Card) | Overview | Admin, Manager | 3 |
| 5 | `TodayCollectedStatWidget` | Collected Today (Stat Card) | Overview | Admin, Manager, Sales | 3 |
| 6 | `CashBalanceStatWidget` | Ledger / Cash Balance (Stat Card) | Finance | Admin, Manager | 3 |
| 7 | `TodayProfitStatWidget` | Today's Profit (Stat Card) | Finance | Admin, Manager | 3 |
| 8 | `MonthProfitStatWidget` | This Month Profit (Stat Card) | Finance | Admin, Manager | 3 |
| 9 | `ReceivableStatWidget` | Total Receivable / DSR Due (Stat Card) | Finance | Admin, Manager | 3 |
| 10 | `PayableStatWidget` | Total Payable / Supplier Due (Stat Card) | Finance | Admin, Manager | 3 |
| 11 | `TodayExpenseStatWidget` | Today's Expense (Stat Card) | Finance | Admin, Manager | 3 |
| 12 | `MonthExpenseStatWidget` | This Month Expense (Stat Card) | Finance | Admin, Manager | 3 |
| 13 | `SalesLast7ChartWidget` | Sales Last 7 Days (Chart) | Analytics | Admin, Manager, Sales | 8 |
| 14 | `MonthlySalesExpenseChartWidget` | Sales vs Expense, Last 6 Months (Chart) | Analytics | Admin, Manager | 8 |
| 15 | `RecentOrdersWidget` | Recent Orders (Table) | Sales | Admin, Manager, Sales | 8 |
| 16 | `TopProductsWidget` | Top Products, Last 30 Days (List) | Sales | Admin, Manager, Sales | 4 |
| 17 | `TopDsrSalesWidget` | Top DSR This Month (List) | Sales | Admin, Manager | 4 |
| 18 | `RecentReturnsWidget` | Recent Returns (List) | Sales | Admin, Manager | 4 |
| 19 | `RecentPaymentsWidget` | Recent Collections (List) | Sales | Admin, Manager | 4 |
| 20 | `TotalProductsStatWidget` | Total Products (Stat Card) | Inventory | Admin, Manager | 3 |
| 21 | `StockValueStatWidget` | Stock Value (Stat Card) | Inventory | Admin, Manager | 3 |
| 22 | `LowStockStatWidget` | Low Stock Alert (Stat Card) | Inventory | Admin, Manager | 3 |
| 23 | `LowStockListWidget` | Low Stock Products (List) | Inventory | Admin, Manager, Sales | 6 |
| 24 | `StockByCategoryWidget` | Stock by Category (List) | Inventory | Admin, Manager | 4 |
| 25 | `DamageStockStatWidget` | Damage Stock (Stat Card) | Inventory | Admin, Manager | 3 |
| 26 | `PendingHandoverStatWidget` | Pending Damage Handover (Stat Card) | Parties | Admin, Manager | 3 |
| 27 | `RecentPurchasesWidget` | Recent Purchases (List) | Parties | Admin, Manager | 4 |
| 28 | `RecentExpensesWidget` | Recent Expenses (List) | Parties | Admin, Manager | 4 |
| 29 | `TotalDsrStatWidget` | Total DSR / Staff (Stat Card) | Parties | Admin, Manager | 3 |
| 30 | `TotalSuppliersStatWidget` | Total Suppliers (Stat Card) | Parties | Admin, Manager | 3 |
| 31 | `StaffAccountsStatWidget` | Staff Accounts (Stat Card) | Parties | Admin, Manager | 3 |
| 32 | `TopCustomerDuesWidget` | Top DSR Dues (List) | Parties | Admin, Manager, Sales | 4 |
| 33 | `TopSupplierDuesWidget` | Top Supplier Dues (List) | Parties | Admin, Manager | 4 |
| 34 | `QuickActionsWidget` | Quick Actions | Shortcuts | All roles | 4 |

> `QuickActionsWidget` (component 34) is a shortcut grid (New Sale, Sales Orders, Collections, New Purchase, Purchases, Products, ReOrders, Daily Expense, DSR / Staff, Suppliers, Ledger, Reports). Actions are filtered by the signed-in user's role.

### 6.6 Admin widget management (`/DashboardWidgets`)
- Restricted to `Administrator` and `Admin` (`[Authorize(Roles = "Administrator,Admin")]`).
- **User selector**: lists all login users (`IAccount.GetUsers()`); defaults to the signed-in admin.
- **Assigned Widgets panel**:
  - Ordered list with order badge, widget display name, group, colored type badge.
  - Move up / Move down (`MoveAsync` swaps `WidgetOrder` and renumbers 1..n).
  - Remove (`RemoveAsync`, then renumbers).
  - **Reset to Role Defaults** for the selected user.
- **Add Widget panel**:
  - Group filter (`All groups` / Overview / Finance / Analytics / Sales / Inventory / Parties / Shortcuts).
  - Available widgets grouped by `[Display(GroupName = ...)]`.
  - Per-widget type selector (`Essential`, `Alert`, `Notification`) and Add button.
  - Already-assigned widgets are hidden from the picker.
- Busy/disabled states prevent double-submit; inline success/error alert shows result.

### 6.7 How to add a new widget (checklist)
1. Add an enum member to `WidgetComponents` in `DEALER.Domain/Widgets/Widget.cs` with `[Display(GroupName = "...", Name = "...")]` and `[Category("roles")]` attributes.
2. Add any needed fields to `DashboardSummary` (and list item DTOs) in `DashboardSummary.cs`.
3. Populate those fields in `DashboardManager` using real DelarPoint tables (prefer `AsNoTracking()`; keep queries resilient).
4. Add a Razor component in `DEALER.Web/Components/Widgets/` whose **file/class name exactly equals the enum member name** (e.g. `MyNewWidget.razor`).
   - Accept `[Parameter] public WidgetContext Context { get; set; }`.
   - Use `StatCard`, `WidgetShell`, `WidgetFormat` helpers and `.dp-*` classes.
5. Optionally add the new enum value to `WidgetExtensions.GetColumnClass()` and `GetRoleDefaults(role)`.
6. Build — `WidgetRegistry` auto-discovers components by name at runtime; no manual registry edit is needed.
7. If the widget needs a new default type badge color, `WidgetType` already supports Essential/Alert/Notification; otherwise reuse an existing type.

---

## 7. Coding Style & Conventions

### 7.1 C# conventions
- **Namespaces**: block-scoped namespaces in Domain/DataAccess (`namespace DEALER.Domain { ... }`); new widget Web helper files use file-scoped namespaces (`namespace DEALER.Web.Components.Widgets;`).
- **Braces**: Allman style in existing files; 4-space indentation.
- **Nullable annotations**: enabled only in `DEALER.Web` and `DEALER.Infrastructure`. Disabled in `DEALER.Domain` and `DEALER.DataAccess` — avoid `?` nullable reference annotations there (nullable value types like `double?` / `int?` are still used where database columns are nullable).
- **Implicit usings / global usings**:
  - `DEALER.DataAccess/Global.cs`: `DEALER.Infrastructure`, `DEALER.Domain`, `DEALER.Domain.Models`, EF Core, `System.Diagnostics`, `System.Linq.Expressions`.
  - `DEALER.Web/Global.cs`: `DEALER.Domain`, `DEALER.Domain.Models`, `DEALER.DataAccess`, `DEALER.Infrastructure`, EF Core. Razor files additionally get usings from `_Imports.razor` (Radzen, QuestPDF, Auth, Widgets, `System.Globalization`).
- **Field naming**: injected managers/services in Razor components typically use an `m_` prefix (`m_Order`, `m_Company`, `m_Account`, `m_Lookup`); some newer/legacy code uses `_camelCase` (`_navigationManager`, `_services`). Keep whichever the surrounding file uses.
- **Async**: newer code (dashboard/widgets) is fully async (`Task`, `*Async`); many legacy managers expose synchronous EF calls. Follow the existing file's style.
- **Error handling**: legacy managers often wrap calls in `try/catch`, write `Debug.WriteLine(ex)` and rethrow or return empty lists. `DashboardManager` is read-only and lets `Home.razor` catch/display a single error; per-query features are kept resilient. `WidgetManager.AssignAsync` catches `DbUpdateException`, detaches the entity and returns `(null, error)`.
- **EF patterns**: use `AsNoTracking()` for read-only queries; projections into DTOs/anonymous types for dashboard; `Contains` with grouped max IDs for latest-row-per-party queries; `IgnoreQueryFilters` is not used (soft delete is manual via `IsDeleted`).

### 7.2 Razor / Blazor conventions
- **Render mode**: interactive pages declare:
  ```razor
  @rendermode @(new InteractiveServerRenderMode(prerender: false))
  ```
- **Authorization**: only `Home.razor` (`[Authorize]`), `DashboardWidgets.razor` (`[Authorize(Roles = "Administrator,Admin")]`), and `ManageUsers.razor` (`[Authorize(Roles = "Administrator")]`) carry attributes; other pages rely on `NavMenu` visibility. Add `[Authorize]` to new pages as needed.
- **SQL Server / DB calls**: use injected managers, not `DEALERContext` directly in pages.
- **Notifications**: inject `NotificationService` and call `Notify(new NotificationMessage { ... })`, or use `<Message @ref="notificationComponent" />` then `notificationComponent.Show(summary, detail, severity)`.
- **Dialogs**: `DialogService.OpenAsync(...)` / Radzen dialog components; simple CRUD uses inline `bool Popup` booleans.
- **JS interop**: `IJSRuntime`; global JS helpers are defined in `App.razor` (`window.downloadFile`) and `wwwroot/js/download.js` (`saveAsFile` used by backup modal).
- **Print / export**: QuestPDF documents, ClosedXML exports, RDLC via `ReportsController`, and print routes like `/PrintOrder/{OrderId}/{CustomerId}`.
- **CSS**: global styles in `app.css`; component-specific styles in scoped `.razor.css` files or `<style>` blocks in legacy pages; new dashboard uses `.dp-*` classes only.

### 7.3 Class-name patterns

| Kind | Pattern | Examples |
|---|---|---|
| Entity | Singular PascalCase | `Order`, `OrderDetail`, `Product`, `Customer`, `Supplier`, `Widget` |
| Entity collection / DbSet | Plural PascalCase | `Orders`, `OrderDetails`, `Products`, `Customers`, `Widgets` |
| Lookup entity / DbSet | Often singular legacy names | `ExpenseType`, `PaymentMethod`, `Shop`, `ProductsSize`, `UnitOfMeasurement` |
| DTO / report model | Suffix `DTO` | `OrdersDTO`, `PurchaseDTO`, `CustomerDueDTO`, `BarGraphDTO` |
| View model | Suffix `ViewModel` | `OrderDetailViewModel`, `PurchaseDetailViewModel`, `ReturnOrderDetailViewModel` |
| Summary model | Descriptive noun / `Summary` | `DashboardSummary`, `SRDiscountSummary`, `DamageProductSummary` |
| Data manager interface | `I` + noun / manager | `IOrder`, `IAccount`, `IWidgetManager`, `IDashboardManager` |
| Data manager implementation | `*Manager` | `OrderManager`, `AccountManager`, `WidgetManager`, `DashboardManager` |
| Service | `*Services` / `*Manager` | `ReportServices`, `DatabaseBackupManager`, `LicenseManager` |
| Base class | `Base*` | `BaseDataManager`, `BaseLookup` |
| Razor page | Route file name; legacy content components often `Com*` | `Home.razor`, `ComOrder.razor`, `ComOrdersList.razor`, `ComPurchase.razor` |
| Widget enum member | Ends with `Widget`; matches component class/file name exactly | `TodaySalesStatWidget` → `TodaySalesStatWidget.razor` |
| Widget helper components | Descriptive PascalCase (not enum members) | `StatCard`, `WidgetShell`, `WidgetContext`, `WidgetRegistry`, `WidgetFormat` |
| Enum | Singular PascalCase | `Roles`, `WidgetComponents`, `WidgetType`, `NotificationSeverity` |
| Private injected fields | `m_CamelCase` (legacy) / `_camelCase` (some newer) | `m_Order`, `m_Lookup`, `_navigationManager` |

### 7.4 Interfaces / managers map
`DEALER.DataAccess/IFaces/` contains one interface per domain manager: `IAccount`, `IChart`, `ICompany`, `ICustomer`, `IDailyExpense`, `IDamageProduct`, `IDamageProductHandover`, `IDamageProductHandoverPaymentHistory`, `IDamageProductReturns`, `IDashboardManager`, `IDatabaseBackupManager`, `IDSRShopDue`, `IDSRShopPaymentHistory`, `IExpense`, `IExtraReturnProduct`, `ILicense`, `ILookup`, `IOrder`, `IOrderPaymentHistory`, `IPreOrder`, `IProduct`, `IProductCategory`, `IProductReturn`, `IPurchase`, `ISRDiscount`, `ISRPaymentHistory`, `ISupplier`, `IWidgetManager`. Implementations live in `DEALER.DataAccess/Managers/` and inherit `BaseDataManager` (except a few like `WidgetManager`, which uses `DEALERContext` directly).

`BaseDataManager` provides generic helpers: `FindEntity`, `GetEntityFirstRowData`, `GetEntityLastRowData`, `GetEntityAny`, `GetEntityListData`, `GetRowData` / `GetListData` (raw SQL/stored procedures), `ExecuteSqlAsync`, `MarkedForDelete`, `AddUpdateEntity`, `RemoveEntity`, plus password encryption helpers.

---

## 8. Authentication & Authorization

- Cookie auth configured in `Program.cs`:
  - Cookie name: `auth_token`, max age 180 minutes
  - Login path: `/login`
  - Access denied path: `/access-denied`
- Login (`/login`, `Login.razor`) validates against `IAccount.GetLoginUser`, then creates claims:
  - `"UserId"` (int as string)
  - `ClaimTypes.Name` = `UserName`
  - `ClaimTypes.Role` = role name (`Administrator`, `Admin`, `Manager`, `Sales`)
- `AddCascadingAuthenticationState()` supplies `AuthorizeView` / `[Authorize]` in components.
- Logout (`/logout`) signs out and redirects to `/login`.
- Role visibility in `NavMenu`: Sales users only see Sales + Dashboard; Manager/Admin/Administrator see broader sections; Administrator/Admin get Dashboard Widgets and Database Backup.
- Password storage: `AccountManager.EncryptPassword` (hash/encrypt helper in `BaseDataManager`); plain text is never stored by `CreateUser`.

---

## 9. Routes & Pages Catalog

### Account / Shell
| Route | File | Notes |
|---|---|---|
| `/` | `Pages/Home.razor` | Interactive widget dashboard (`[Authorize]`) |
| `/login` | `Account/Login.razor` | Cookie sign-in |
| `/logout` | `Account/Logout.razor` | Sign-out |
| `/access-denied` | `Account/AccessDenied.razor` | Forbidden page |
| `/ManageUser` | `Account/ManageUsers.razor` | User CRUD (`[Authorize(Roles="Administrator")]`) |
| `/DashboardWidgets` | `Account/DashboardWidgets.razor` | Widget admin (`[Authorize(Roles="Administrator,Admin")]`) |
| `/Error` | `Pages/Error.razor` | Error page |

### Sales
| Route | Purpose |
|---|---|
| `/Sales` | Sales order list |
| `/Sale`, `/Sale/{Id}`, `/Sale/{Id}/{CustomerId}`, `/Sale/{Id}/{CustomerId}/{OrderId}` | New/edit sales order |
| `/Order`, `/Order/{Id}` | Pre-order entry |
| `/Orders` | Pre-order list |
| `/OrderPaymentHistory/{CustomerId}/{OrderId}` | Order payment collection |
| `/PrintOrder/{OrderId}/{CustomerId}` | Print order |
| `/CustomerProductReturn`, `/CustomerProductReturn/{Id}`, `/CustomerProductReturn/{Id}/{OrderId}` | Product return entry |
| `/CustomerProductReturnList` | Product return list |
| `/DamageProductReturn/{CustomerId}/{OrderId}` | Damage return entry |
| `/ExtraReturnProductList/{CustomerId}/{OrderId}` | Extra return entry |
| `/SRDiscount/{DSRCustomerId}/{OrderId}` | SR discount entry |
| `/ShopDuesSellTime/{DSRCustomerId}/{OrderId}` | Shop due at sell time |
| `/ExpenseOrderTime/{DSRCustomerId}/{OrderId}` | Daily expense at order time |
| `/SalesReturn`, `/DRSSalesReturn` | Sales return / DSR sales return history |
| `/ProductSalesHistory` | Product-wise sales history |
| `/PersonWiseOrder/{Id}` | Person-wise orders |

### Dues & Payments
| Route | Purpose |
|---|---|
| `/CustomerDuesHistory` | DSR / staff due history |
| `/PaymentHistory`, `/PaymentHistory/{CustomerId}` | DSR payment history |
| `/SRPaymentHistory` | SR payment history |
| `/SRDueHistory/{CustomerId}`, `/SRDiscountDetails/{CustomerId}`, `/SRDiscountDuePaymentSummary/{CustomerId}`, `/SRDiscountPaymentDetails/{CustomerId}` | SR discount detail screens |
| `/ShopDues`, `/ShopPaymentHistory`, `/ShopDuePayment` | Shop dues / payments |
| `/ShopPaymentDetails/{shopId}`, `/ShopPaymentList/{ShopId}`, `/ShopDueHistory/{ShopId}` | Shop payment details |

### Purchases & Suppliers
| Route | Purpose |
|---|---|
| `/Purchases` | Purchase list |
| `/Purchase`, `/Purchase/{Id}`, `/Purchase/{Id}/{SupplierId}` | New/edit purchase |
| `/PurchasesDetails/{PurchaseId}` | Purchase details |
| `/SupplierDuesHistory` | Supplier due history |
| `/SupplierPaymentHistory`, `/SupplierPaymentHistory/{SupplierId}` | Supplier payment history |
| `/SupplierWiseOrder/{Id}` | Supplier-wise orders |
| `/AddEditSupplier` | Company / supplier list & edit |

### Inventory, Damage & Expenses
| Route | Purpose |
|---|---|
| `/Products`, `/ReOrders`, `/ProductSalesChart/{ProductId}`, `/FreeProductOffer/{ProductId}` | Product catalog, reorder alerts, sales chart, offers |
| `/ProductAdjustment` | Product consumption / adjustment |
| `/DamageStock` | Damage stock list |
| `/DamageProductHandoverSummary` | Handover summary |
| `/DamageProducts/{SupplierId}`, `/DamageProductHandover/{SupplierId}/{Id}`, `/DamageProductHandoverList/{SupplierId}`, `/DamageProductHandoverDetails/{HandoverId}`, `/DamageProductHandoverSummary` | Damage product & handover screens |
| `/DamageProductDuePaymentSummary/{SupplierId}`, `/DamageProductPaymentDetails/{SupplierId}`, `/DamageProductStockList/{SupplierId}` | Damage payments & stock |
| `/DailyExpense`, `/Expenses` | Daily & monthly expenses |

### Staff / Company / System
| Route | Purpose |
|---|---|
| `/Customers` | Staff / DSR list |
| `/StaffSalary` | Staff salary |
| `/MyCompany` | Company settings |
| `/TransactionHistory` | Ledger / cash transactions |
| `/Graphs` | Charts / graph history |
| Lookup pages: `/CustomerType`, `/DailyExpenseType`, `/ExpenseType`, `/Packaging`, `/PaymentMethod`, `/ProductCategory`, `/ReasonofAdjustment`, `/Road`, `/ShippingMethod`, `/Shop`, `/Size`, `/UnitOfMeasurement` | Shared lookup CRUD |

### API endpoints
- `GET /api/backup/download` — returns a zipped database backup (defined in `Program.cs`, requires authentication; uses `DatabaseBackupManager`).
- `ReportsController` (`[Route("api/[controller]")]`): RDLC report actions such as `GET /api/Reports/OrderDetail/{orderId}`, `OrderDetailsReport/{orderId}`, `OrderDetailsA4Report/{orderId}`, etc. (`ReportsController.cs`).

---

## 10. Configuration & Running

### appsettings
- `ConnectionStrings:BoniyadiDb` — SQL Server connection (database `DelarPointDB`).
- `BackupSettings:BackupRootPath` — `E:\DatabaseBackups`; `DatabaseBackupManager` keeps a copy of every backup zip in `{BackupRootPath}\yyyy-MM-dd\` in addition to returning it for download.
- `LicenseSettings:ExpiryToken` — license expiry validation token.

### Build / run
```powershell
# from solution root
dotnet build DelarPoint.sln

# run web app
dotnet run --project DEALER.Web\DEALER.Web.csproj
```

- First request to `/` redirects to `/login` if not authenticated.
- On startup the app creates `dbo.Widgets` if missing and seeds default widgets for existing users. Existing database tables must already exist (no EF migrations).

### Static assets
- `wwwroot/bootstrap/` — local Bootstrap CSS/JS.
- `wwwroot/app.css` — global app styles + all `.dp-*` dashboard/widget/admin styles.
- `wwwroot/BoniyadiStyle.css` — project-specific tweaks.
- `wwwroot/js/download.js` — backup download helper (`saveAsFile`).
- `wwwroot/InvoiceLogo.jpg`, `Unify_Logo.png`, `favicon.png` — branding assets.

---

## 11. Known Notes / Cautions for Future Development

1. **No EF migrations**: adding a new entity/table requires either manual SQL/DbContext initialization (as done for `Widgets`) or database-first updates. `DEALERContext.Widgets` is mapped for querying.
2. **`Customer` means DSR / Staff**: keep UI wording "Staff / DSR" to avoid confusion with retail customers.
3. **Soft deletes**: most tables use `IsDeleted`; always filter `!IsDeleted` for active data.
4. **Culture/number formatting**: dashboards use `InvariantCulture` via `WidgetFormat` and Taka symbol `৳`.
5. **Legacy manager error style**: many managers swallow exceptions or return empty sets; when adding features, prefer the async + explicit error approach used by `WidgetManager`/`DashboardManager`.
6. **Widget component naming is the contract**: `WidgetRegistry` matches `WidgetComponents` enum names to Razor component class names in `DEALER.Web.Components.Widgets`. Renaming either side without the other breaks rendering (the dashboard silently skips unresolved widgets).
7. **Widget admin reset**: `ResetUserWidgetsAsync` deletes and re-inserts widgets using the role passed in; if a user's role changes, an admin should reset or manually adjust their widgets.
8. **Dashboard snapshot freshness**: summary is recalculated on page load and on **Refresh**; there is no caching/background refresh.
9. **Third-party UI**: Bootstrap 5 + Radzen Material theme + Font Awesome 6 are loaded from local/static/CDN sources listed above; dashboard CSS is intentionally independent of Radzen theme variables.

---

## 12. Quick File Map for the Dashboard Feature

```text
DEALER.Domain/Widgets/Widget.cs
DEALER.Domain/Widgets/DashboardSummary.cs
DEALER.DataAccess/IFaces/IWidgetManager.cs
DEALER.DataAccess/IFaces/IDashboardManager.cs
DEALER.DataAccess/Managers/WidgetManager.cs
DEALER.DataAccess/Managers/DashboardManager.cs
DEALER.DataAccess/Managers/AccountManager.cs           (seeds new-user widgets)
DEALER.Infrastructure/DEALERContext.cs                 (DbSet<Widget> Widgets)
DEALER.Web/Program.cs                                  (DI + startup ensure/seed)
DEALER.Web/Components/_Imports.razor                   (@using Widgets + Globalization)
DEALER.Web/Components/Pages/Home.razor                 (dashboard UI)
DEALER.Web/Components/Pages/Account/DashboardWidgets.razor (admin UI)
DEALER.Web/Components/Layout/NavMenu.razor             (Dashboard + Dashboard Widgets links)
DEALER.Web/Components/Widgets/WidgetContext.cs
DEALER.Web/Components/Widgets/WidgetRegistry.cs
DEALER.Web/Components/Widgets/WidgetFormat.cs
DEALER.Web/Components/Widgets/StatCard.razor
DEALER.Web/Components/Widgets/WidgetShell.razor
DEALER.Web/Components/Widgets/<WidgetName>Widget.razor (34 components)
DEALER.Web/wwwroot/app.css                             (.dp-* and .widget-col-* styles)
```
