# 🏙️ SmartCity Issue Management System

A full-stack solution for modern urban management, allowing citizens to report issues and city administrators to track and resolve them efficiently.

---

## 🚀 Getting Started

### 1. Run the Backend (Visual Studio)
1. Open **Visual Studio**.
2. Open the project: `backend/SmartCity.API.csproj`.
3. Press **F5** to start the API.
4. The API will be available at `http://localhost:5001`.

### 2. Run the Frontend (VS Code)
1. Open the project folder in **VS Code**.
2. Right-click `index.html` and select **"Open with Live Server"**.
3. The frontend will launch at `http://127.0.0.1:5500`.

---

## 🏗️ Project Architecture

### 🔙 Backend (ASP.NET Core 8 API)
Located in the `/backend` folder.

| Directory / File | Description & Logic |
| :--- | :--- |
| `Controllers/` | **Entry Points:** Handles incoming HTTP requests. `IssuesController` manages city data, while `AuthController` handles secure access. |
| `Services/` | **Business Logic:** `IssueService.cs` contains the core logic for filtering issues and triggering automated notifications to admins. |
| `Data/` | **Database Access:** Uses Entity Framework Core to communicate with SQL Server. Includes `DbInitializer` for demo data. |
| `Models/` & `DTOs/` | **Data Structures:** Defines the layout of Users, Issues, and Notifications. |
| `Program.cs` | **Configuration:** Sets up JWT Authentication, CORS (to allow the frontend to connect), and Dependency Injection. |

### 🎨 Frontend (Vanilla JS & HTML5)
Located in the root and `/js` folders.

| Directory / File | Description & Logic |
| :--- | :--- |
| `js/auth.js` | **Security:** Intercepts every page load to check for a valid session. Redirects users based on their role (Admin vs. Citizen). |
| `js/issues.js` | **Admin Logic:** Fetches the master list of city issues and provides tools for status updates and staff assignment. |
| `js/user_report.js`| **Citizen Logic:** Handles the multi-step form for reporting new issues, including validation and API submission. |
| `index.html` | **Admin Dashboard:** Visual summary of city health, featuring real-time statistics and activity logs. |
| `user/` folder | **Citizen Portal:** A simplified interface specifically designed for residents to track their own reports. |

---

## 🔐 Security Model
- **Authentication:** Uses JSON Web Tokens (JWT).
- **Authorization:** Role-based access control (RBAC) ensures Citizens cannot access Admin management pages.
- **Data Safety:** Passwords are never stored in plain text; they are hashed using BCrypt/ASP.NET Identity standards in the `AuthService`.

---

## 🛠️ Technologies Used
- **Frontend:** HTML5, CSS3 (Custom Properties & Grid), Vanilla JavaScript (ES6+).
- **Backend:** .NET 8, C#, Entity Framework Core.
- **Database:** Microsoft SQL Server.
- **Documentation:** Swagger (OpenAPI) available at `/swagger` when running the backend.
