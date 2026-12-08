# Employee Management System

An ASP.NET Core Razor Pages web application for managing employees, departments and job titles: full create, read, update and delete pages, employee profile photos, an Arabic interface and a dark mode toggle.

Built as part of the IT Gate academy .NET training.

## Features

- **Employees**: list, create, edit, delete and details pages. Each employee has a full name, email, phone, hire date, salary, department, job title and an optional profile photo uploaded from the create/edit form.
- **Departments** and **Job titles**: the same full CRUD set, with details pages that show the employees assigned to each one.
- **Validation**: data annotations on the models (required fields, email format, salary as `decimal(18,2)`) with Arabic validation messages.
- **Relationships**: `Employee` has required foreign keys to `Department` and `JobTitle`, configured in EF Core with `DeleteBehavior.Restrict`.
- **Arabic UI**: RTL layout, Arabic labels and messages, Bootstrap Icons, page-specific background images, and a light/dark theme toggle.
- **Seed data**: on first run the app creates the database and seeds four departments, four job titles and two sample employees.

## Tech stack

- .NET 10 / ASP.NET Core Razor Pages
- Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`) with migrations
- SQL Server (LocalDB or a full instance)
- Bootstrap 5, Bootstrap Icons, jQuery
- Scoped CSS (`_Layout.cshtml.css`) for the page styling

## Project structure

```
EmployeeManagement.csproj
Program.cs                     app startup, DbContext registration, seed call
appsettings.json               connection string (placeholder - see below)
Models/                        Employee, Department, JobTitle
Models/Data/                   ApplicationDbContext, DbInitializer
Migrations/                    InitialCreate EF Core migration
Pages/                         Razor Pages (Employees, Departments, JobTitles, Shared)
wwwroot/css, wwwroot/js        site styles and the theme toggle
wwwroot/images                 background images
```

## Getting started

**Prerequisites**: the .NET 10 SDK and SQL Server (LocalDB comes with Visual Studio; SQL Server Express also works).

1. Set your connection string in `appsettings.json`. The value in the repo is a placeholder:

   ```json
   "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EmployeeManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```

   Change `Server=` to your own instance, for example `Server=.\\SQLEXPRESS`, and adjust `Database=` if you want a different name. No credentials are stored in this repository.

2. Restore and run:

   ```bash
   dotnet restore
   dotnet run
   ```

   The app listens on `http://localhost:5132` (see `Properties/launchSettings.json`).

3. Database setup. `Program.cs` calls `DbInitializer.Initialize`, which runs `context.Database.EnsureCreated()` and then seeds departments, job titles and two sample employees, so the first run creates the schema on its own. If you would rather build the schema from the included migration, run:

   ```bash
   dotnet ef database update
   ```

   then start the app.

## Notes

- Uploaded employee photos are saved to `wwwroot/images` with a generated file name, and the path is stored on the employee record. The folder is created on demand, so no sample uploads are committed.
- The client-side libraries (Bootstrap, jQuery, jQuery Validation) are loaded from a CDN in `Pages/Shared/_Layout.cshtml` and `_ValidationScriptsPartial.cshtml` instead of a vendored `wwwroot/lib` folder, so `dotnet run` works on a fresh clone without extra restore steps.
- The interface is in Arabic; code comments are partly in Arabic too.

## Built by

Amr Khaled - built during IT Gate academy training (.NET backend track).
