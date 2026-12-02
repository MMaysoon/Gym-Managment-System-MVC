<div align="center">

# 🏋️ Gym Management System MVC

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-9.0-00A8E8?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![Identity](https://img.shields.io/badge/ASP.NET_Identity-Role_Based-FF6F00?style=for-the-badge)

**A three-layer staff dashboard for managing gym members, trainers, plans, memberships, sessions, bookings and attendance.**

</div>

---

## 📖 About the Project

An ASP.NET Core MVC application for **gym administrators and authorized staff**.
It gives one central place to run daily gym operations.

- 🛡️ **Admin side only**: there is no public or client portal
- 🧱 **Three layers**: presentation, business logic, data access
- ⚡ **Ready to run**: migrations and seed data are applied at startup

---

## ✨ Features

| 🎯 Module | ✅ Available actions |
|---|---|
| 📊 **Dashboard** | Totals for members, trainers, memberships; upcoming, ongoing and completed sessions |
| 👥 **Members** | Create, update, view, delete; manage health records |
| 🖼️ **Member photos** | Upload and display profile photos |
| 🧑‍🏫 **Trainers** | Create, update, view, delete |
| 💳 **Plans** | View details, edit eligible plans, activate / deactivate |
| 🎫 **Memberships** | Assign an active plan; cancel an active membership |
| 🗓️ **Sessions** | Create, update, view, delete eligible sessions |
| 📝 **Bookings** | Add or cancel bookings; mark attendance |
| 🔐 **Authentication** | Login, logout, role authorization, access denied, account lockout |

---

## 🧱 Technology Stack

| 🔧 Area | 🚀 Technology |
|---|---|
| Framework | ASP.NET Core MVC with .NET 9 |
| Language | C# |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core 9 |
| Authentication | ASP.NET Core Identity |
| Mapping | AutoMapper |
| UI | Razor Views, Bootstrap, Bootstrap Icons, custom CSS |
| Scripts | jQuery and Bootstrap JavaScript |
| Patterns | Repository, Unit of Work, Dependency Injection |

<details>
<summary><b>📦 Package versions</b></summary>

- Entity Framework Core SqlServer / Tools / Design: `9.0.17`
- ASP.NET Core Identity EntityFrameworkCore: `9.0.0`
- AutoMapper.Extensions.Microsoft.DependencyInjection: `11.0.0`
- ASP.NET Core CodeGeneration.Design: `9.0.12`

</details>

---

## 🏗️ Architecture & Project Structure

```text
Browser → Controller → Service → Repository / Unit of Work → SQL Server
```

```text
Gym Management System MVC.sln
│
├── GymManagmentSystem.PL     🖥️ Presentation Layer
│   ├── Controllers/          MVC controllers
│   ├── Views/                Razor views
│   ├── wwwroot/              CSS, JS, images, plans.json
│   ├── Program.cs
│   └── ProgramExtensions.cs
│
├── GymManagmentSystem.BLL    ⚙️ Business Logic Layer
│   ├── IServices/            Service contracts
│   ├── Services/             Business rules
│   ├── ViewModels/           UI models
│   └── MappingProfiles.cs    AutoMapper profiles
│
└── GymManagmentSystem.DAL    🗄️ Data Access Layer
    ├── Models/               Entities
    ├── Configurations/       EF Core mappings
    ├── DBContext/            GymDBContext
    ├── Repositories/         Repository + Unit of Work
    ├── DataSeed/             Seed data
    └── Migrations/           EF Core migrations
```

---

## 🗃️ Main Entities

| 🏷️ Entity | 📝 Purpose |
|---|---|
| **Member** | Personal data, address, photo, activity status |
| **HealthRecord** | Height, weight, blood type, notes |
| **Trainer** | Personal data and specialty |
| **Plan** | Duration, price, description, active status |
| **MemberShip** | Links a member to a plan, with start and end date |
| **Category** | Session category |
| **Session** | Dates, capacity, trainer, category, description |
| **Booking** | Links a member to a session, with attendance |
| **ApplicationUser** | Staff accounts (ASP.NET Core Identity) |

---

## 📋 Business Rules

### 👥 Members & 🧑‍🏫 Trainers
- Email and phone must be **unique**
- Egyptian phone format: `010`, `011`, `012` or `015` + 8 digits
- A new member needs a **photo** (JPG or PNG, max 5 MB)
- Every member has a **health record**
- Cannot delete a member or trainer assigned to a **future session**

### 💳 Plans & 🎫 Memberships
- Plan duration: **1 to 365 days**
- Only **active plans** can be assigned
- A member can have **one active membership** only
- End date = start date + plan duration
- A plan with active memberships **cannot be edited or deactivated**

### 🗓️ Sessions & 📝 Bookings
- End date must be **after** start date
- A new session must start in the **future**
- Capacity is limited to **25**
- A session needs a valid **trainer** and **category**
- Trainer specialty must **match** the session category
- Cannot update a session after it **starts** or after it has **bookings**
- Can delete a session only **after it ends** and with **no bookings**
- A member needs an **active membership** to book
- No **double booking**, and no booking in a **full** session
- Bookings can be cancelled only **before** the session starts

---

## 🔐 Roles & Access

| 🎭 Role | 🔑 Access |
|---|---|
| **SuperAdmin** | Dashboard and all operations, including member management |
| **Admin** | Dashboard, trainers, plans, memberships, sessions, bookings |

- All management pages require login
- Member management is **SuperAdmin only**
- Not logged in → redirected to the login page

---

## 🚀 Getting Started

### ✅ Prerequisites

- 🟣 [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- 🔴 SQL Server or SQL Server Express
- 💻 Visual Studio 2022 (ASP.NET workload) or VS Code
- 🛠️ Optional: [EF Core CLI](https://learn.microsoft.com/ef/core/cli/dotnet)

### 📥 1. Clone

```powershell
git clone https://github.com/MMaysoon/Gym-Managment-System-MVC.git
cd Gym-Managment-System-MVC
```

### 📦 2. Restore dependencies

```powershell
dotnet restore
```

### 🗄️ 3. Configure SQL Server

Edit `GymManagmentSystem.PL/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\sqlexpress;Database=GymManagementSystem;Trusted_Connection=True;TrustServerCertificate=true"
  }
}
```

For SQL Server authentication:

```text
Server=localhost;Database=GymManagementSystem;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=true
```

> 🔒 Never commit real passwords. Use environment variables or user secrets.

### ▶️ 4. Build and run

```powershell
dotnet build "Gym Management System MVC.sln"
dotnet run --project GymManagmentSystem.PL/GymManagementSystem.PL.csproj
```

| 🌐 Profile | 🔗 URL |
|---|---|
| HTTPS | `https://localhost:7130` |
| HTTP | `http://localhost:5275` |

---

## 🗄️ Database Setup

> ⚡ **No manual migration is needed.** On startup the app does everything below.

1. Applies pending EF Core migrations
2. Seeds gym plans (from `wwwroot/plans.json`, or built-in plans if missing)
3. Seeds sample members and health records
4. Seeds the `SuperAdmin` and `Admin` roles
5. Seeds the staff accounts

<details>
<summary><b>🛠️ Manual migration commands (optional)</b></summary>

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add MigrationName --project GymManagmentSystem.DAL --startup-project GymManagmentSystem.PL
dotnet ef database update --project GymManagmentSystem.DAL --startup-project GymManagmentSystem.PL
```

</details>

---

## 👤 Seed Accounts

Two development accounts are created on first startup:

| 🎭 Role | 📧 Email |
|---|---|
| SuperAdmin | `maysoonahmed@gmail.com` |
| Admin | `marwaibrahim@gmail.com` |

- The password is set in `GymManagmentSystem.DAL/DataSeed/IdentityDataSeeding.cs`
- Log in with the **email**, not the username

> ⚠️ Change the seed emails and password before deploying.

---

## 🧩 Controllers

| 🎮 Controller | ⚙️ Main actions |
|---|---|
| `HomeController` | Dashboard analytics |
| `AccountController` | Login, logout, access denied |
| `MemberController` | Member CRUD, health records, photos |
| `TrainerController` | Trainer CRUD |
| `SessionController` | Session CRUD and dropdown data |
| `PlanController` | Plan details, editing, activation |
| `MembershipController` | Create, list and cancel memberships |
| `BookingController` | Bookings, cancellation, attendance |

---

## 🩺 Troubleshooting

| ❌ Problem | ✅ Solution |
|---|---|
| Cannot connect to SQL Server | Check SQL Server is running and verify `appsettings.json` |
| App does not start | Run `dotnet --list-sdks` and confirm .NET 9 is installed |
| Login rejected | Use the seeded **email**, not the username |
| Account locked | Wait for the lockout period after repeated failed attempts |
| `dotnet ef` not found | Run `dotnet tool install --global dotnet-ef` |

---

## 🛡️ Before Deployment

- 🔑 Replace the seeded passwords and emails
- 🗝️ Move database credentials to environment variables or a secrets provider
- 🔒 Use a trusted HTTPS certificate
- 👮 Review role authorization on every management action
- 💾 Set up SQL Server backups

---

## 🔗 Related Projects

- 🎨 [Gym Management System Frontend](https://github.com/AliaaAbdelhamid/GymManagementSystemFront.git)
