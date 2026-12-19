# Karnel Travel Guide (`http://www.Karneltravelguide.com`)

A full-stack ASP.NET Core 8.0 MVC + SQL Server travel portal built according to the **Karnel Travel Guide** eProject specification.

## Quick Start

1. Ensure SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) is running:
   ```powershell
   sqllocaldb start MSSQLLocalDB
   ```
2. Run the application:
   ```powershell
   dotnet run
   ```
3. Browse to the local URL printed by Kestrel (e.g., `http://localhost:5000`). The database `KarnelTravelGuideDb` is created and seeded automatically on first launch.

## Admin Credentials
- **Login Page:** `/Admin/Login`
- **Username:** `admin`
- **Password:** `Karnel@2026`

## Key Project Files
- `Models/` & `Data/` — Entity models, `ApplicationDbContext`, PBKDF2 `SecurityHelper`, `DbInitializer`
- `Services/TravelSearchService.cs` — Shared Search & Advanced Search query engine
- `Controllers/` — `HomeController`, `SearchController`, `InformationController`, `ContactController`, `AdminController`
- `Database/KarnelTravelGuide.sql` — Standalone SQL Server schema & seed script
- `Database/KarnelTravelGuide.bak` — Full SQL Server database backup
- `Documentation/Karnel_Travel_Guide_Project_Report.md` — Complete 13-section eProject Report
