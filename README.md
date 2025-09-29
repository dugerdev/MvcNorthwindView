## 🌐 Northwind MVC Web Application

[![Build](https://github.com/Enesduger/MVC_Northwind_View/actions/workflows/dotnet.yml/badge.svg)](https://github.com/Enesduger/MVC_Northwind_View/actions/workflows/dotnet.yml)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![License](https://img.shields.io/badge/license-MIT-green)

This repository contains an ASP.NET Core MVC sample application built on the Northwind database. It demonstrates CRUD operations for Categories, Products, Suppliers, Customers, and Orders, a responsive UI with Bootstrap, and data access via EF Core.

---

### Features
- **CRUD** for `Categories`, `Products`, `Suppliers`, `Customers`, `Orders`
- **Dependent selections** in Product/Order forms (e.g., category, supplier, shipper)
- **Bootstrap 5 UI** with a modern, responsive layout
- **Model validation** with friendly error messages
- **Entity Framework Core** data access on SQL Server
- **Error handling** for nulls and referential integrity issues

---

### Tech Stack
- ASP.NET Core MVC (Target Framework: `net8.0`)
- C#
- Entity Framework Core (SQL Server)
- SQL Server / Northwind DB
- Bootstrap 5

---

### Setup & Run
1) Clone the repository:
```bash
git clone https://github.com/Enesduger/MVC_Northwind_View.git
cd MVC_Northwind_View
```
2) Configure the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```
3) Run via IDE or from the command line:
```bash
dotnet restore
dotnet build
dotnet run --project MVC_Northwind_View/MVC_Northwind_View.csproj
```
4) Default route: `Categories/Index`

Note: You can set up the Northwind schema using `MVC_Northwind_View/Data/NorthwindDB.sql`.

---

### Screenshots

Categories

![Categories Index](screenshots/Categories-Index.png)

Customers

![Customers Index](screenshots/Customers-Index.png)

Suppliers

![Suppliers Index](screenshots/Suppliers-Index.png)

Products

![Products Index](screenshots/Products-Index.png)

Orders

![Orders Index](screenshots/Orders-Index.png)
![Create Order](screenshots/Create-Orders.png)
![Update Order](screenshots/Update-Orders.png)
![Delete Order](screenshots/Delete-Orders.png)

---

### Project Structure (overview)
- `Controllers/` — MVC controllers (Categories, Products, Suppliers, Customers, Orders)
- `Models/` — EF Core entities and view models
- `Views/` — Razor views and layout
- `wwwroot/` — Static files (css, js, lib)
- `Data/NorthwindDB.sql` — Sample database script

---

### Development
- .NET 8 SDK recommended
- Develop with Visual Studio 2022 or VS Code + C# extension
- Code generation uses `Microsoft.VisualStudio.Web.CodeGeneration.Design`

---

### License
This project is licensed under `LICENSE.txt` in the repository.

---

### Links
- Repo: `https://github.com/Enesduger/MVC_Northwind_View`