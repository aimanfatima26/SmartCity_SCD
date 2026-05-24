# 🏙️ Complete SmartCity System Documentation (File-by-File)

This document provides a comprehensive breakdown of every single file in the SmartCity project, explaining its logic and responsibility.

---

## 🔙 Backend: API Layer (`/backend`)

### 📁 Controllers (`/Controllers`)
*These handle HTTP requests and define the API endpoints.*

| File | Responsibility |
| :--- | :--- |
| **AuthController.cs** | Handles user authentication. Logic for `Login` (POST) and `Signup` (POST). Returns JWT tokens. |
| **DashboardController.cs** | Fetches aggregated statistics for the admin dashboard (e.g., total issues, resolved vs pending). |
| **IssuesController.cs** | Main CRUD for issues. Supports filtering by status/priority and updating issue details. |
| **NotificationsController.cs** | Handles fetching and marking notifications as read for both admins and citizens. |
| **ProfileController.cs** | Logic for a logged-in user to view or update their personal account details. |
| **SettingsController.cs** | Manage system-wide configurations (e.g., city contact email, operational hours). |
| **UsersController.cs** | Admin-only tool for listing, updating, or deleting user accounts. |

### 📁 Services (`/Services`)
*This is where the complex business logic lives.*

| File | Logic / Work Performed |
| :--- | :--- |
| **AuthService.cs** | Handles password hashing, JWT generation logic, and verifying user credentials against the DB. |
| **IssueService.cs** | Manages the lifecycle of an issue. Logic: filters the database, generates notifications for admins on new reports, and notifies citizens on status changes. |
| **UserService.cs** | Logic for retrieving users, filtering by role, and managing user-specific metadata. |
| **DashboardService.cs** | Performs complex EF Core queries to count issues by status and calculate weekly trends for charts. |
| **SettingService.cs** | Logic for persisting and retrieving key-value system settings. |
| **I[Name]Service.cs** | These are Interfaces that define the "contracts" for the services above, ensuring code consistency. |

### 📁 Data & Models (`/Data`, `/Models`, `/DTOs`)
*The blueprint of our data.*

| File | Purpose |
| :--- | :--- |
| **ApplicationDbContext.cs** | The bridge between C# and the SQL Database. Defines the tables: `Users`, `Issues`, `Notifications`, `Settings`. |
| **ApplicationUser.cs** | Defines the User entity (Name, Email, HashedPassword, Role, Phone). |
| **Issue.cs** | Defines the Issue entity (Title, Description, Latitude/Longitude, Status, Priority). |
| **Notification.cs** | Logic for the alert system (UserId, Message, IsRead timestamp). |
| **AppDtos.cs** | Contains "Data Transfer Objects" like `IssueDto` or `LoginRequest`, ensuring we only send safe/needed data to the frontend. |

---

## 🎨 Frontend: Admin UI (Root)

### 📄 HTML Pages (Layouts)
| File | UI Components |
| :--- | :--- |
| **index.html** | Admin Dashboard: KPI Cards, Issue Trend Chart, and Recent Activity table. |
| **issues.html** | Master Issue List: Advanced filtering and a modal for assigning issues to staff. |
| **users.html** | User Management: Grid of all registered accounts with role-management actions. |
| **settings.html** | System Settings: Form to update city metadata. |
| **login.html** | Login portal with validation. |
| **signup.html** | Registration portal for new users. |

### 📁 JavaScript Logic (`/js`)
| File | Logic / Work Performed |
| :--- | :--- |
| **auth.js** | **Critical:** Manages `sessionStorage`. Logic for login/logout and role-based route protection. |
| **dashboard.js** | Fetches KPI data and uses `Chart.js` to render the trend and area charts. |
| **issues.js** | Logic for searching and filtering the issue table. Handles the logic for the "Update Status" modal. |
| **users.js** | Logic for fetching users and toggling their status (Active/Suspended). |
| **app.js** | Common UI logic: Sidebar toggling, theme switching (Dark/Light), and notification polling. |

---

## 👤 Frontend: Citizen UI (`/user`)
*Simplified interface for residents.*

| File | Responsibility |
| :--- | :--- |
| **user/index.html** | Citizen Dashboard: Shows a summary of *only* the issues reported by that specific user. |
| **user/report-issue.html** | Report Form: Logic for capturing issue type and location with validation. |
| **user/issues.html** | My Issues: A history list of all reports submitted by the citizen. |
| **user/analytics.html** | Personal Stats: Shows how many of the user's reports have been resolved. |
| **user/settings.html** | Profile Management: Allows citizens to change their own phone/address. |

---

## 🛠️ Global Logic Flow
1. **User Request:** Frontend (`js`) sends a `fetch` request with a **JWT Token** in the header.
2. **API Receipt:** `Program.cs` validates the token.
3. **Controller Processing:** The relevant `Controller` calls a `Service`.
4. **Data Logic:** The `Service` uses `ApplicationDbContext` to talk to SQL Server.
5. **Response:** The data travels back as a **DTO** to the frontend.
6. **UI Update:** The JS logic updates the HTML DOM to show the new data.
