# GoTogether — Employee Carpooling & Commute Coordination System

**Student Name:** NKUBIRI RUGERO Tresor  
**Student ID:** 26858  
**Course / Context:** ASP.NET Core MVC Final Exam Project  
**Database Name:** GoTogetherDb[cite: 1, 3]

---

## 1. Project Overview & Problem Statement

### 1.1 Background and Problem
Many employees traveling to and from the same workplace follow similar routes around the same hours each day. At the same time, some employees drive with empty seats while colleagues rely on slower, costlier, or less predictable commutes. Without a simple internal coordination tool, coworkers rarely have a structured way to match routes, check seat availability, or coordinate shared trips reliably.

### 1.2 Purpose and Objectives
**GoTogether** is a database-driven web application built with **ASP.NET Core MVC**, **C#**, and **SQL Server** for this .NET final exam project[cite: 1, 3, 4]. It enables employees of the same organization to coordinate shared commutes safely and conveniently.

The primary objectives of the system are:
* Provide a straightforward registration and login flow for company employees
* Allow drivers to publish ride offers with clear route, schedule, vehicle, and seat details
* Allow passengers to view active rides that still have open seats and reserve a seat cleanly
* Keep seat counts accurate across bookings, cancellations, and ride updates using relational database constraints and transactions
* Maintain a clean Model-View-Controller (MVC) structure with parameterized database queries and clear validation feedback[cite: 1, 2, 3, 4]

### 1.3 Intended Users and Roles
All users of **GoTogether** are registered company employees:
* **Drivers (Ride Providers):** Employees who own or operate a vehicle and want to share open seats along their commute route.
* **Passengers (Commuters):** Employees looking for an available seat along a matching route and departure time.
* An employee can act as a driver on one trip and as a passenger on another.

---

## 2. Functional & Non-Functional Requirements Summary

### 2.1 Functional Requirements
* **FR-1 — Employee Login & Registration:** Employees register using their full name, company employee ID or work email, phone number, and password, and authenticate via the application login screen
* **FR-2 — Post a Ride Offer (Driver):** An employee offering a ride enters the departure area or route, departure time, vehicle model and plate number, and total available seats
* **FR-3 — View Available Rides (Passenger):** Employees view active ride offers that have at least one available seat (`AvailableSeats > 0` and `Status = 'Active'`), showing driver name, route, departure time, vehicle information, and remaining seats
* **FR-4 — Request & Book a Seat:** A passenger selects an available ride and books one seat. The system decreases `AvailableSeats` by `1` and prevents further bookings once available seats reach `0`
* **FR-5 — View & Cancel Bookings or Rides:** Employees view their offered rides and reserved seats, and cancel an active booking or ride—restoring available seats when a booking is cancelled or updating ride status when a ride is cancelled[cite: 1, 2]

### 2.2 Non-Functional Requirements
* **NFR-1 — MVC Architecture:** Clear separation between `Models` (data and validation), `Views` (Razor pages and shared layout), and `Controllers` (request handling, session checks, and SQL operations)
* **NFR-2 — Usability & Navigation:** Consistent top navigation bar, clear forms, readable tables, status alerts (`TempData`), and simple workflows for posting a ride or booking a seat
* **NFR-3 — Data Integrity & Validation:** Data annotations, server-side checks, SQL `CHECK` and `UNIQUE` constraints, and database transactions to prevent invalid data or negative seat counts
* **NFR-4 — Performance & Responsiveness:** Local SQL Server queries and transactions execute quickly and refresh the UI immediately
* **NFR-5 — Version Control & Documentation:** Source code, `.gitignore`, SQL schema script, and `README.md` are tracked in Git/GitHub with descriptive commit messages[cite: 1, 2, 3, 4]

---

## 3. System Architecture (ASP.NET Core MVC)

GoTogether follows the **Model-View-Controller (MVC)** architectural pattern in ASP.NET Core[cite: 3, 4]:

* **Models (`Models/`):**
  * `User.cs`: Represents an employee account (`UserID`, `FullName`, `EmployeeCode`, `Phone`, `Password`) with `[Required]` and `[StringLength]` validation attributes
  * `Ride.cs`: Represents a driver's ride offer (`RideID`, `DriverID`, `DriverName`, `Route`, `DepartureTime`, `VehicleInfo`, `AvailableSeats`, `Status`) with validation attributes including `[Range(1, 20)]` on creation
  * `Booking.cs`: Represents a passenger seat reservation (`BookingID`, `RideID`, `PassengerID`, `BookingDate`) along with joined display fields (`PassengerName`, `Route`, `DepartureTime`, `VehicleInfo`)
  * `LoginViewModel.cs`: Holds login credentials (`EmployeeCode`, `Password`) with required-field validation

* **Controllers (`Controllers/`):**
  * `HomeController.cs`: Serves the landing/dashboard page (`Home/Index`)
  * `AccountController.cs`: Handles employee registration (`Register`), login (`Login`), session setup, and logout (`Logout`)
  * `RidesController.cs`: Handles listing active rides (`Index`), viewing a driver's rides (`MyRides`), creating a ride (`Create`), editing a ride (`Edit`), cancelling a ride (`Cancel`), and deleting a ride (`Delete`)
  * `BookingsController.cs`: Handles viewing a passenger's reservations (`MyBookings`), booking a seat (`Book`), and cancelling a booking (`Cancel`)

* **Views (`Views/`):**
  * `Views/Shared/_Layout.cshtml`: Provides the shared HTML structure, Bootstrap styling, navigation menu, session user indicator, Logout form, and success/error message banners
  * `Views/Home/Index.cshtml`: Displays the project title, overview, and quick action buttons
  * `Views/Account/Register.cshtml` & `Login.cshtml`: Forms for employee sign-up and sign-in with client/server validation messages
  * `Views/Rides/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `MyRides.cshtml`: Available rides table with seat booking, ride creation form, ride edit form, and driver ride management table
  * `Views/Bookings/MyBookings.cshtml`: Displays reserved rides and allows cancelling an active booking

* **Database Access & Session (`Data/DbHelper.cs` & `Program.cs`):**
  * `DbHelper` reads `DefaultConnection` from `appsettings.json` and opens `SqlConnection` instances via `Microsoft.Data.SqlClient`
  * All SQL statements use named parameters (`@RideID`, `@PassengerID`, `@EmployeeCode`, etc.)—never string concatenation—to protect against SQL injection
  * Multi-step updates (such as decrementing seats and inserting a booking, or deleting a booking and restoring a seat) run inside a `SqlTransaction` so partial updates cannot corrupt data
  * Session state stores `UserID` and `FullName`, while response cache headers and POST-based logout help keep navigation predictable[cite: 1, 2, 3, 4]

---

## 4. Relational Database Design (`GoTogetherDb`)

The database is defined in `database/GoTogether_Schema.sql` and contains three related tables[cite: 1, 2, 4]:

### 4.1 `Users` Table
Stores registered employee records[cite: 2].

| Column | Data Type | Constraints / Notes |
| :--- | :--- | :--- |
| `UserID` | `INT` | `IDENTITY(1,1)`, Primary Key |
| `FullName` | `NVARCHAR(100)` | `NOT NULL` |
| `EmployeeCode` | `NVARCHAR(50)` | `NOT NULL`, `UNIQUE` (Employee ID or work email) |
| `Phone` | `NVARCHAR(30)` | `NOT NULL` |
| `Password` | `NVARCHAR(100)` | `NOT NULL` |

### 4.2 `Rides` Table
Stores ride offers created by drivers[cite: 2].

| Column | Data Type | Constraints / Notes |
| :--- | :--- | :--- |
| `RideID` | `INT` | `IDENTITY(1,1)`, Primary Key |
| `DriverID` | `INT` | `NOT NULL`, Foreign Key referencing `Users(UserID)` |
| `Route` | `NVARCHAR(150)` | `NOT NULL` |
| `DepartureTime` | `DATETIME` | `NOT NULL` |
| `VehicleInfo` | `NVARCHAR(100)` | `NOT NULL` |
| `AvailableSeats` | `INT` | `NOT NULL`, `CHECK (AvailableSeats >= 0)` |
| `Status` | `NVARCHAR(20)` | `NOT NULL`, Default `'Active'` (`'Active'` or `'Cancelled'`) |

### 4.3 `Bookings` Table
Stores individual passenger seat reservations[cite: 2].

| Column | Data Type | Constraints / Notes |
| :--- | :--- | :--- |
| `BookingID` | `INT` | `IDENTITY(1,1)`, Primary Key |
| `RideID` | `INT` | `NOT NULL`, Foreign Key referencing `Rides(RideID)` |
| `PassengerID` | `INT` | `NOT NULL`, Foreign Key referencing `Users(UserID)` |
| `BookingDate` | `DATETIME` | `NOT NULL`, Default `GETDATE()` |

### 4.4 Relationships and Integrity Rules
* `Users (1) -> Rides (Many)` via `Rides.DriverID -> Users.UserID`
* `Users (1) -> Bookings (Many)` via `Bookings.PassengerID -> Users.UserID`
* `Rides (1) -> Bookings (Many)` via `Bookings.RideID -> Rides.RideID`
* `EmployeeCode` is `UNIQUE` so two employees cannot register with the same ID or work email
* `AvailableSeats >= 0` in SQL Server and conditional `WHERE AvailableSeats > 0` updates in code prevent overbooking[cite: 2, 4]

---

## 5. Application Pages & CRUD Walkthrough

1. **Home (`/Home/Index`):** Introduces **GoTogether** and provides direct navigation to **Available Rides**, **Post a Ride Offer**, and **Employee Login**[cite: 1, 4].
2. **Registration & Login (`/Account/Register`, `/Account/Login`):**
   * **Create (Register):** Inserts a new employee row into `Users` after checking for duplicate `EmployeeCode`[cite: 1, 2, 4].
   * **Read/Authenticate (Login):** Verifies `EmployeeCode` and `Password` against `Users` and stores `UserID` and `FullName` in session[cite: 1, 4].
3. **Available Rides (`/Rides/Index`):**
   * **Read:** Joins `Rides` and `Users` to list active rides where `Status = 'Active'` and `AvailableSeats > 0`[cite: 1, 2, 4].
   * **Book Seat (`POST /Bookings/Book`):** Inside a transaction, decrements `AvailableSeats` by `1` (only if `AvailableSeats > 0`) and inserts a row into `Bookings`[cite: 1, 2, 4].
4. **Post Ride Offer (`/Rides/Create`):**
   * **Create:** Validates `Route`, `DepartureTime`, `VehicleInfo`, and `AvailableSeats` (`>= 1`), then inserts a new `'Active'` ride for the logged-in driver[cite: 1, 2, 4].
5. **My Rides (`/Rides/MyRides`, `/Rides/Edit`, `/Rides/Cancel`, `/Rides/Delete`):**
   * **Read:** Shows rides posted by the current driver[cite: 1, 4].
   * **Update:** Allows editing route, departure time, vehicle info, available seats, or status (`Active` / `Cancelled`), or setting status to `'Cancelled'` via **Cancel**[cite: 1, 4].
   * **Delete:** Removes a ride and its related bookings within a transaction[cite: 4].
6. **My Bookings (`/Bookings/MyBookings`, `/Bookings/Cancel`):**
   * **Read:** Lists seats reserved by the current passenger with route, departure time, vehicle info, and booking date[cite: 1, 4].
   * **Delete / Restore:** Cancelling a booking deletes the `Bookings` record and increments `Rides.AvailableSeats` by `1` inside a transaction[cite: 1, 2, 4].

---

## 6. Setup, Execution & GitHub Workflow

### 6.1 Prerequisites
* Visual Studio with the **ASP.NET and web development** workload installed[cite: 4].
* .NET SDK supported by the project template[cite: 4].
* SQL Server (such as SQL Server LocalDB `(localdb)\MSSQLLocalDB`, SQL Server Express, or SQL Server Management Studio)[cite: 3, 4].

### 6.2 Step-by-Step Setup
1. **Clone or Open the Repository:** Open the solution in Visual Studio (connected to your GitHub repository)[cite: 2, 4].
2. **Create the Database:**
   * Open **SQL Server Object Explorer** (`View -> SQL Server Object Explorer`) or **SQL Server Management Studio** and connect to your SQL Server instance[cite: 4].
   * Open `database/GoTogether_Schema.sql` and execute the script to create `GoTogetherDb`, the three tables, constraints, and sample test records[cite: 2, 4].
3. **Configure `appsettings.json`:**
   * Open `appsettings.json` and set `ConnectionStrings:DefaultConnection` to match your server instance[cite: 4]:
     ```json
     {
       "ConnectionStrings": {
         "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GoTogetherDb;Trusted_Connection=True;TrustServerCertificate=True;"
       },
       "Logging": {
         "LogLevel": {
           "Default": "Information",
           "Microsoft.AspNetCore.Hosting.Lifetime": "Information",
           "Microsoft.AspNetCore.Routing.EndpointMiddleware": "Information"
         }
       },
       "AllowedHosts": "*"
     }
     ```
4. **Verify Package & Run:**
   * Confirm `Microsoft.Data.SqlClient` is installed in the project[cite: 4].
   * Press **F5** in Visual Studio to build and launch the application in your browser[cite: 4].

### 6.3 Working with Git and GitHub in Visual Studio
* Keep `bin/`, `obj/`, and `.vs/` excluded via `.gitignore`[cite: 2].
* Use **Git Changes** (`Ctrl + 0, Ctrl + G`) to review modified files, write clear commit messages, commit changes locally, and push to GitHub[cite: 2].

---

## 7. Testing & Verification Checklist

| Scenario | Test Input / Action | Expected Result |
| :--- | :--- | :--- |
| Duplicate Registration | Register with an existing `EmployeeCode` (e.g., `EMP001`) | Validation/error message shown; duplicate row not inserted |
| Valid Login | Sign in with a registered `EmployeeCode` and `Password` | Session starts, navbar displays user name, redirected to rides |
| Invalid Ride Form | Submit a ride with blank `Route` or `AvailableSeats = 0` | Validation error displayed; no ride inserted into `Rides` |
| Valid Ride Creation | Enter valid route, future departure time, vehicle info, and seats | Ride saved in `Rides` with `Status = 'Active'` and appears in list |
| Book Available Seat | Click **Book Seat** on an active ride with open seats | `AvailableSeats` decreases by `1`; booking appears in **My Bookings** |
| Zero-Seat Protection | Attempt to book when `AvailableSeats` is `0` | Booking rejected with error message; seats remain `0` |
| Cancel Booking | Cancel a reservation in **My Bookings** | Booking removed; `AvailableSeats` on the ride increases by `1` |
| Cancel / Edit Ride | Edit ride details or click **Cancel** in **My Rides** | `Rides` row updates in database; cancelled rides are no longer active[cite: 1, 2, 4] |