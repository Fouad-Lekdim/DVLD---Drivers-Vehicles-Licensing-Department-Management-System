# DVLD - Drivers & Vehicles Licensing Department Management System

A Windows desktop application that manages the full lifecycle of driving licenses: people and users, license applications, driving tests, license issuing (local and international), and license detention and release.

Built with **C# (.NET Framework 4.7.2)**, **Windows Forms** and **SQL Server**, on a **3-tier architecture**.

<!-- TODO: add a screenshot or GIF of the main screen here -->
<!-- ![Main screen](docs/screenshots/main.png) -->

---

## Table of Contents

- [Features](#features)
- [Architecture](#architecture)
- [Tech Stack](#tech-stack)
- [How To Run](#how-to-run)
- [Database](#database)
- [Design Decisions](#design-decisions)
- [Security](#security)
- [Future Improvements](#future-improvements)
- [Author](#author)

---

## Features

**People and users**
- Add, edit, search and list people (validated names, email, national number, age, country, photo)
- Manage system users and their active status
- Login with hashed passwords and an optional "Remember me"

**Local driving license applications**
- Create applications by license class, with the minimum-age rule enforced
- Prevent duplicate active applications for the same person and class
- Show application details, cancel or delete an application

**Driving tests**
- Vision, written and street tests, taken in order
- Schedule test appointments; locked appointments cannot be edited
- Retake flow: a failed test creates a retake application and a new appointment
- Record results and track passed tests (x/3)

**License services** (each one goes through an application, with its own fee)
- **New local license**: issued once all three tests are passed
- **Renew license**: issue a new license when the current one expires
- **Replace lost or damaged license**: issue a replacement and deactivate the old one
- **International license**: issued from an eligible local license (active, not expired, Class 3, no active international license)
- **Detain and release** a license (see below)
- License history per driver (local and international tabs)

**Detention and release**
- Detain a license with a fine fee
- Release a detained license through a release application

---

## Architecture

The solution follows a classic 3-tier layout. Each layer only knows the one below it.

```
UI Layer (Windows Forms, user controls)
        |
        v
Business Layer (rules, entities, enums)
        |
        v
Data Access Layer (ADO.NET, SQL Server)
```

- **UI layer**: forms and reusable user controls. Forms collect input and display messages; they contain no business rules.
- **Business layer**: entity classes (`clsPerson`, `clsUser`, `clsDriver`, `clsApplication`, `clsLocalDLApplication`, `clsTestAppointment`, `clsDrivingLicense`, `clsInternationalLicense`, `clsDetainedLicense`, ...) and the rules (eligibility, scheduling state, age limits).
- **Data access layer**: one static class per entity, using parameterized queries.

The UI never talks to the database directly. It calls the business layer, and the business layer calls the data access layer.

---

## Tech Stack

| Area | Technology |
|---|---|
| Language | C# |
| Framework | .NET Framework 4.7.2 |
| UI | Windows Forms |
| Database | SQL Server (SSMS) |
| Data access | ADO.NET (`System.Data.SqlClient`) |
| Libraries | BCrypt.Net-Next (password hashing), Newtonsoft.Json |
| Tools | Visual Studio, Git |

---

## How To Run

### Prerequisites

- Windows
- Visual Studio 2019 or later with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack
- SQL Server (Express is enough) and SQL Server Management Studio

### Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/Fouad-Lekdim/DVLD---Drivers-Vehicles-Licensing-Department-Management-System.git
   ```
2. **Create the database.** In SSMS, create an empty database named `DVLD`, then open `Database/DVLD_Script.sql` and run it. It creates the tables and the sample data.
3. **Check the connection string** in `<!-- TODO: file, e.g. DVLD/App.config or clsDataAccessSettings.cs -->`. By default it uses Windows Authentication on the local server:
   ```xml
   <add name="DVLDConnection"
        connectionString="Server=.;Database=DVLD;Integrated Security=True;"
        providerName="System.Data.SqlClient" />
   ```
   - If your SQL Server is a named instance, use `Server=.\SQLEXPRESS`.
   - If it only accepts SQL Authentication, use:
     `Server=.;Database=DVLD;User Id=YOUR_USER;Password=YOUR_PASSWORD;`
4. **Open the solution** `DVLD Management System - Drivers and Vehicles License Department.slnx` in Visual Studio, restore NuGet packages if asked, set the UI project as the startup project, and press `F5`.

### Demo login

| Username | Password |
|---|---|
| `admin` | `1234` |

All data in the sample database is fictional and is there for testing only.

---

## Database

The database script and the ER diagram are in the `Database` folder.

<!-- TODO: add the screenshot (SSMS database diagram) at Database/ERD.png -->
![ER diagram](Database/ERD.png)

Main tables: `People`, `Users`, `Drivers`, `Countries`, `Applications`, `ApplicationTypes`, `LocalDrivingLicenseApplications`, `LicenseClasses`, `TestTypes`, `TestAppointments`, `Tests`, `Licenses`, `InternationalLicenses`, `DetainedLicenses`.

---

## Design Decisions

- **Rules live in the business layer.** Forms ask it questions (`CheckEligibility`, `GetScheduleState`, `CheckCanApply`) and only translate the answers into messages, so the rules are written once.
- **Business states as enums.** The business layer returns facts (for example "retake", "already has an active license"); the UI decides the wording.
- **Nullable IDs.** Newer classes use `int?` for unsaved entities instead of `-1` placeholders, so "new" or "saved" comes from one source of truth.
- **Reusable user controls.** Person details, license info, test scheduling and filtering are controls reused across forms.
- **Event bubbling.** Nested controls and forms notify their parent through events, so no component needs a reference to the one above it.
- **Atomic operations.** Operations that write several tables (release, issue international license) are meant to run in a single SQL transaction to avoid orphan rows.

---

## Security

- Passwords are hashed with **BCrypt**; they are never stored or compared in plain text.
- "Remember me" stores the login locally with **AES** encryption.
- All queries are **parameterized** to prevent SQL injection.
- Input is validated in the UI (regex, numeric checks, age limits) and again in the business layer.

> The AES key in this learning project is embedded in the code. A production system should use a protected store such as Windows DPAPI or a secrets manager.

---

## Future Improvements

- License expiry reminders and notifications
- Wrap every multi-table operation in a database transaction
- Unit and integration tests for the business layer, on a separate test database
- Move the connection string to `App.config`, and use `using` everywhere for connections
- Role-based permissions per user
- Asynchronous data loading with progress reporting for large lists
- Printable license and receipt reports
- Logging to a file instead of the debug output
- Localization (French / Arabic / English)
- Migration to modern .NET and a newer UI framework

---

## Demo

[Part 1 - People Management | Watch on LinkedIn](https://lnkd.in/p/enU9xxdK)

---

## Author

**Fouad LEKDIM** - Software Engineer (C# / .NET)

- GitHub: [@Fouad-Lekdim](https://github.com/Fouad-Lekdim)
- LinkedIn: <!-- TODO: add your LinkedIn URL -->