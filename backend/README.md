# 🏙️ Smart City Issue Management — ASP.NET Core API

A complete, Visual Studio-ready backend for a Smart City Management system. Includes JWT authentication, Role-based access control, Issue tracking, and Dashboard analytics.

## 🚀 Quick Start (Visual Studio 2022/2025)

1. **Open the Project**: Double-click the `.csproj` or open the folder in Visual Studio.
2. **Restore Packages**: Visual Studio should automatically restore NuGet packages. If not, right-click the Solution and select **Restore NuGet Packages**.
3. **Database Setup**:
   - The project uses **SQL Server LocalDB** by default (`(localdb)\MSSQLLocalDB`).
   - Run the following command in the **Package Manager Console**:
     ```powershell
     Update-Database
     ```
   - *Note: `Program.cs` is configured to run `db.Database.Migrate()` on startup, so it may create the DB automatically just by running the app.*
4. **Run**: Press `F5` or click the Play button.
5. **Explore**: The browser will open to `/swagger`.

---

## 🔐 Seeded Credentials

| Role  | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@example.com` | `Admin@123` |


---

## 🛠️ Key Features

- **JWT Auth**: Secure login returning a token with claims for ID, Name, and Role.
- **Roles**: 
  - `Admin`: Full CRUD on Users, Issues, and System Settings.
  - `Staff`: CRUD on Issues, view Dashboard.
- **Issue Management**: 
  - Filter by `Status`, `Priority`, or `Area`.
  - Full-text search on `Title` and `Description`.
- **Analytics Dashboard**: 
  - KPI summaries (Total, Resolved %, High-Priority).
  - Top 5 areas by severity.
  - 7-day trend data (ready for Chart.js).
- **AutoMapper**: Clean separation between Database Entities and API DTOs.
- **Password Hashing**: Securely hashed using **BCrypt**.

---

## 📁 Project Structure

- `Controllers/`: API Endpoints.
- `Services/`: Business logic layer.
- `Models/`: Entity Framework database models.
- `Data/`: DB Context and Seed data.
- `DTOs/`: Data Transfer Objects for requests/responses.
- `Mappings/`: AutoMapper profiles.
- `Properties/`: Launch settings (Swagger defaults).

---

## 🧪 Testing with Swagger
1. Login via `POST /api/auth/login` using the Admin credentials above.
2. Copy the `Token` from the response.
3. Click the **Authorize** button at the top of the Swagger page.
4. Type `Bearer ` followed by the token (e.g., `Bearer eyJhbGci...`).
5. You can now call protected endpoints like `GET /api/users`.
