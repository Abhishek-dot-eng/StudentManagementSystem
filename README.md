# Student Management System

A database-driven student administration web application built with **ASP.NET Core MVC**, **Entity Framework Core** and **SQL Server**. It covers student registration, course management, fee tracking, a live dashboard, and role-based admin authentication.

Built as a learning and portfolio project, following layered architecture, dependency injection and secure coding practices.

## Features

- **Students:** register, view, edit and delete, with search, column sorting and pagination
- **Courses:** full CRUD, with students linked to courses by foreign key
- **Fee management:** per-student payment history, pending fees, and Paid / Partial / Unpaid status
- **Dashboard:** live statistics (students, courses, fees collected and pending, recent registrations, popular courses)
- **Authentication:** ASP.NET Core Identity with cookie login, account lockout and two roles
  - **Admin:** full access, including deletions and creating users
  - **Staff:** day-to-day work (register, edit, record payments), no deletions
- **Validation:** client-side and server-side validation, plus database-level constraints
- **Security:** global anti-forgery protection, authorization on every page by default, secure cookies, security headers
- **Error handling and logging:** custom 404, 403 and 500 pages, with structured logging of important actions
- **Tests:** unit tests, validation tests and integration tests with xUnit

## Screenshots

| Dashboard | Student list |
|---|---|
| ![Dashboard](docs/screenshots/dashboard.png) | ![Students](docs/screenshots/students.png) |

| Fee management | Payment history |
|---|---|
| ![Fees](docs/screenshots/fees.png) | ![Payment history](docs/screenshots/payment-history.png) |

| Login | Registration validation |
|---|---|
| ![Login](docs/screenshots/login.png) | ![Validation](docs/screenshots/register-student.png) |

## Tech stack

| Area | Technology |
|---|---|
| Language / framework | C#, ASP.NET Core MVC (.NET 11) |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core 11 (code-first migrations) |
| Authentication | ASP.NET Core Identity |
| Frontend | Razor views, Bootstrap, JavaScript, jQuery Validation |
| Testing | xUnit, EF Core InMemory provider, ASP.NET Core integration testing |

## Architecture

```text
Controllers  ->  Services  ->  DbContext (EF Core)  ->  SQL Server
     |
  ViewModels / Models  ->  Razor Views
```

- **Controllers** stay thin: they validate input, call a service and choose a view.
- **Services** (`IStudentService`, `ICourseService`, `IFeeService`, `IDashboardService`) hold the business logic and database access, registered through dependency injection.
- **ViewModels** shape data for each page, so entities are not exposed directly.
- **Migrations** manage every schema change.

```text
StudentManagement.Web/
  Controllers/   Constants/   Data/   Migrations/
  Models/        Services/    ViewModels/   Views/   wwwroot/
StudentManagement.Tests/
```

## Getting started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Express or Developer edition) running on `localhost`
- Git

### Setup

```powershell
git clone https://github.com/YOUR-USERNAME/StudentManagementSystem.git
cd StudentManagementSystem\StudentManagement.Web

# 1. Check the connection string in appsettings.json (default: Windows Authentication on localhost)

# 2. Set the initial admin account (stored in user secrets, never committed)
dotnet user-secrets init
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "ChooseAStrongPassword1!"

# 3. Create the database
dotnet ef database update

# 4. Run
dotnet run
```

If `dotnet ef` is not found, install it with `dotnet tool install --global dotnet-ef`.

Open the URL printed in the terminal and log in with the admin account you configured. The admin can create Staff users from **Create User**.

### Database

The `StudentManagementDB` database is created by `dotnet ef database update`. Main tables:

| Table | Purpose |
|---|---|
| `Students` | Student records, linked to a course |
| `Courses` | Courses with fee and duration |
| `Payments` | Fee payments per student |
| `AspNet*` | ASP.NET Core Identity users and roles |

Notable rules: unique student email, unique course name, check constraints on age, fee, duration and payment amount, and students with payments cannot be deleted.

### Run the tests

```powershell
dotnet test
```

Note: the tests use an in-memory database, so SQL-level constraints are verified manually against SQL Server.

## Roadmap

- Student photo upload
- CSV / PDF export of fee reports
- Email receipts for payments
- Audit log of changes

## Author

**Abhishek pal**
[GitHub](https://github.com/Abhishek-dot-eng)