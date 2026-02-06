# Pharmacy Inventory & Billing System

.NET 8 MVC application with SQL Server, Pure CSS, and jQuery for inventory management and master-detail billing.

## Requirements Met

- **Tech stack**: .NET Core MVC (Razor), C#, SQL Server, Visual Studio
- **Frontend**: Pure CSS only (no Bootstrap/Tailwind). JavaScript/jQuery for dynamic rows and calculations.
- **Authentication**: Login (Username/Password), Dashboard with navigation to Inventory and Billing
- **Inventory**: Table with View, Edit, Delete; Export to Excel and PDF
- **Billing**: Master (Invoice #, Date, Customer, Contact) + Detail grid (Medicine, Batch, Expiry, Qty, Unit Price); real-time line total and grand total; stock validation before save

## Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 (or VS Code)

## Setup

### 1. Restore packages

```bash
dotnet restore
```

### 2. Create the database

Run the T-SQL script to create the database and tables (and seed data):

- Open **SQL Server Management Studio** or **sqlcmd** and connect to your SQL Server instance.
- Open `Database/Schema.sql` and execute it. This creates `PharmacyDB` and tables: `Users`, `Medicines`, `SalesMaster`, `SalesDetail`, plus a default user and sample medicines.

**Default login:** Username `admin`, Password `admin123`

### 3. Connection string

Edit `appsettings.json` and set `ConnectionStrings:DefaultConnection` to your SQL Server instance, for example:

- **LocalDB**: `Server=(localdb)\\mssqllocaldb;Database=PharmacyDB;Trusted_Connection=True;TrustServerCertificate=True;`
- **Full SQL Server**: `Server=.;Database=PharmacyDB;Trusted_Connection=True;TrustServerCertificate=True;`  
  or with SQL login: `Server=.;Database=PharmacyDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;`

### 4. Run the application

```bash
dotnet run
```

Open `https://localhost:5001` or `http://localhost:5000` (see console for the URL). If not logged in, you are redirected to the Login page.

## Project structure

- **Controllers**: `AccountController` (Login/Logout), `HomeController` (Dashboard), `InventoryController` (CRUD + Export), `BillingController` (Create invoice + stock validation)
- **Models**: User, Medicine, SalesMaster, SalesDetail
- **Data**: `PharmacyDbContext` (EF Core)
- **Views**: Razor views under `Views/Account`, `Views/Home`, `Views/Inventory`, `Views/Billing`
- **wwwroot/css/site.css**: Pure CSS (no Bootstrap/Tailwind)
- **Database/Schema.sql**: T-SQL to create and seed the database

## Features

1. **Login** – Basic validation; session-based auth.
2. **Dashboard** – Links to Inventory, Billing, and Invoices.
3. **Inventory** – List medicines; View, Edit, Delete; Add new medicine; Export to Excel (ClosedXML) and PDF (QuestPDF).
4. **Billing** – Auto invoice number and date; Customer name and contact; Dynamic detail rows (Add Row, Delete row); Medicine dropdown per row; Batch, Expiry, Quantity, Unit Price; Line total and Grand total (with discount) calculated in JavaScript; **Validate Stock & Save** checks stock in the database before saving and reduces stock on save.
