# 🚗 DVLD - Drivers & Vehicles Licensing Department Management System

A Windows desktop application that manages the full lifecycle of driving licenses: people and users, license applications, driving tests, license issuing (local and international), and license detention and release.

Built with **C# (.NET Framework 4.7.2)**, **Windows Forms** and **SQL Server**, on a **3-tier architecture**.

![Main screen](Screenshots/DVLD_MainScreen.png)

---

## 📋 Table of Contents

- [Features](#-features)
- [Architecture](#-architecture)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [How To Run](#-how-to-run)
- [Database](#-database)
- [Screenshots](#-screenshots)
- [Design Decisions](#-design-decisions)
- [Security](#-security)
- [Future Improvements](#-future-improvements)
- [Demo](#-demo)
- [Author](#-author)

---

## ✨ Features

**👥 People and users**
- Add, edit, search and list people (validated names, email, national number, age, country, photo)
- Manage system users and their active status
- Login with hashed passwords and an optional "Remember me"

**📝 Local driving license applications**
- Create applications by license class, with the minimum-age rule enforced
- Prevent duplicate active applications for the same person and class
- Show application details, cancel or delete an application

**🧪 Driving tests**
- Vision, written and street tests, taken in order
- Schedule test appointments; locked appointments cannot be edited
- Retake flow: a failed test creates a retake application and a new appointment
- Record results and track passed tests (x/3)

**📄 License services** (each one goes through an application, with its own fee)
- **New local license**: issued once all three tests are passed
- **Renew license**: issue a new license when the current one expires
- **Replace lost or damaged license**: issue a replacement and deactivate the old one
- **International license**: issued from an eligible local license (active, not expired, Class 3, no active international license)
- **Detain and release** a license (see below)
- License history per driver (local and international tabs)

**🚘 License classes** (7 classes, each with its own minimum age, validity and fee)

| Class | Category | Minimum age | Validity (years) | Fee |
|---|---|---|---|---|
| 1 | Small motorcycle | 18 | 5 | 15 |
| 2 | Heavy motorcycle | 21 | 5 | 30 |
| 3 | Ordinary driving license (car) | 18 | 10 | 20 |
| 4 | Commercial (taxi / limousine) | 21 | 10 | 200 |
| 5 | Agricultural (tractors, farming and construction machinery) | 21 | 10 | 50 |
| 6 | Small and medium bus | 40 | 10 | 250 |
| 7 | Truck and heavy vehicle | 21 | 10 | 300 |

The classes, ages, validity periods and fees are stored in the database (`LicenseClasses` table), so they can be changed without touching the code.

**🚨 Detention and release**
- Detain a license with a fine fee
- Release a detained license through a release application

---

## 🧱 Architecture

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

## 🧰 Tech Stack

| Area | Technology |
|---|---|
| Language | C# |
| Framework | .NET Framework 4.7.2 |
| UI | Windows Forms |
| Database | SQL Server (SSMS) |
| Data access | ADO.NET (`System.Data.SqlClient`) |
| Libraries | Newtonsoft.Json, BCrypt.Net-Next (referenced for a planned hashing upgrade) |
| Tools | Visual Studio, Git |

---

## 📂 Project Structure

```
.
|-- DVLD - UI Layer/             Windows Forms (forms and user controls grouped by feature), DVLD.slnx
|-- DVLD - Business Layer/       Entity classes, business rules, enums
|-- DVLD - DataAccess Layer/     ADO.NET data classes, connection settings
|-- DVLD - SandBox/              Small console project used to test code in isolation
|-- Database/                    SQL script and database diagram
|-- Screenshots/                 Images used in this README
`-- README.md
```

Inside the UI layer, the forms are grouped by feature: `People`, `Users`, `Applications` (local, international, renew, release, replacement), `Tests`, `Test Types`, `Application Types`, `License History`, `Local Licenses`, `International Licenses` and `Detained Licenses`. Each feature has its own `Forms` and `User Controls` folders.

---

## 🚀 How To Run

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
2. **Create the database.** In SSMS, open `Database/DVLD_Script.sql` and run it. It creates the `DVLD_Test` database, the tables and the sample data (lookup tables and one demo user).
3. **Check the connection string** in `DVLD - UI Layer/App.config`. By default it uses Windows Authentication on the local server:
   ```xml
   <add name="MyDbConnection"
        connectionString="Data Source=.;Initial Catalog=DVLD_Test;Integrated Security=True"
        providerName="System.Data.SqlClient" />
   ```
   - If your SQL Server is a named instance, use `Server=.\SQLEXPRESS`.
   - If it only accepts SQL Authentication, use:
     `Data Source=.;Initial Catalog=DVLD_Test;User Id=YOUR_USER;Password=YOUR_PASSWORD`
4. **Open the solution** `DVLD - UI Layer/DVLD.slnx` in Visual Studio, restore NuGet packages if asked, set `DVLD - UI Layer` as the startup project, and press `F5`.

> Tip: clone to a short path such as `C:\DVLD`. Windows limits paths to 260 characters, and a long path can break the build.

### Demo login

| Username | Password |
|---|---|
| `admin` | `1234` |

All data in the sample database is fictional and is there for testing only.

---

## 💾 Database

The database script and the ER diagram are in the [Database](Database) folder.

![ER diagram](Database/DVLD_DatabaseDiagram_ScreenShot.png)

Main tables: `People`, `Users`, `Drivers`, `Countries`, `Applications`, `ApplicationTypes`, `LocalDrivingLicenseApplications`, `LicenseClasses`, `TestTypes`, `TestAppointments`, `Tests`, `DrivingLicenses`, `InternationalLicenses`, `DetainedLicenses`.

---

## 📸 Screenshots

| | |
|---|---|
| ![Main screen](Screenshots/DVLD_MainScreen.png) | ![Add new local application](Screenshots/DVLD_AddNewLocalApplicationScreen.png) |
| Main screen | Add a new local license application |
| ![Manage local applications](Screenshots/DVLD_ManageLocalApplicationsScreen.png) | ![Driver license info](Screenshots/DVLD_DriverLicenseInfoScreen.png) |
| Manage local applications | Driver license information |
| ![License history](Screenshots/DVLD_LicenseHistoryScreen.png) | ![Detain license](Screenshots/DVLD_DetainLicenseScreen.png) |
| License history | Detain a license |
| ![Replace lost or damaged license](Screenshots/DVLD_ReplaceForLostScreen.png) | ![Change password](Screenshots/DVLD_ChangePasswordScreen.png) |
| Replace a lost or damaged license | Change password |

---

## 💡 Design Decisions

- **Rules live in the business layer.** Forms ask it questions (`CheckEligibility`, `GetScheduleState`, `CheckCanApply`) and only translate the answers into messages, so the rules are written once.
- **Business states as enums.** The business layer returns facts (for example "retake", "already has an active license"); the UI decides the wording.
- **Nullable IDs.** Newer classes use `int?` for unsaved entities instead of `-1` placeholders, so "new" or "saved" comes from one source of truth.
- **Reusable user controls.** Person details, license info, test scheduling and filtering are controls reused across forms.
- **Event bubbling.** Nested controls and forms notify their parent through events, so no component needs a reference to the one above it.
- **Atomic operations.** Operations that write several tables (release, issue international license) are meant to run in a single SQL transaction to avoid orphan rows.

---

## 🔒 Security

- Passwords are hashed with **SHA-256** and are never stored or compared in plain text. A **BCrypt** version (salted hashing) is already written in the code and is the planned upgrade.
- "Remember me" stores the login locally with **AES** encryption.
- All queries are **parameterized** to prevent SQL injection.
- Input is validated in the UI (regex, numeric checks, age limits) and again in the business layer.

> The AES key in this learning project is embedded in the code. A production system should use a protected store such as Windows DPAPI or a secrets manager.

---

## 🔮 Future Improvements

- **Web version**: build a web UI (for example ASP.NET Core) that reuses the existing business and data access layers, so only the UI layer is replaced. This is the benefit of the 3-tier design.
- License expiry reminders and notifications
- Wrap every multi-table operation in a database transaction
- Unit and integration tests for the business layer, on a separate test database
- Switch password hashing from SHA-256 to salted BCrypt
- Use `using` for every database connection instead of shared static connections
- Role-based permissions per user
- Asynchronous data loading with progress reporting for large lists
- Printable license and receipt reports
- Logging to a file instead of the debug output
- Localization (French / Arabic / English)
- Migration to modern .NET and a newer UI framework

---

## 🎬 Demo

- [Part 1 - People Management | Watch on LinkedIn](https://lnkd.in/p/enU9xxdK)
- [Part 2 - User Management | Watch on LinkedIn](https://lnkd.in/p/eic5Kc74)

---

## 👤 Author

**Fouad LEKDIM** - Software Engineer (C# / .NET)

- GitHub: [@Fouad-Lekdim](https://github.com/Fouad-Lekdim)
- LinkedIn: [Fouad LEKDIM](https://www.linkedin.com/in/fouad-lekdim-619580297/)