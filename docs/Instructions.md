# Instructions — Library Management System

---

## 1. Overview

The **Library Management System** is an **ASP.NET Core Web API** built on **.NET 8 LTS**. It uses **Entity Framework Core** with the **Repository Pattern**.

The system manages:

- Books
- Users
- Staff
- Memberships
- Borrowings
- Payments

across multiple library branches.

---

## 2. Requirements

| Tool | Version | Purpose |
|---|---|---|
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0 LTS or later | Build and run the API |
| [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) | Any edition, including SQL Server Express | Database |
| [Git](https://git-scm.com/) | Any recent version | Clone the repository |

Verify the .NET SDK is installed:

```bash
dotnet --version
```

The output should start with `8.`.

---

## 3. Project Structure

The solution is organized into four projects:

| Project | Contents |
|---|---|
| **API** | Controllers, routing, startup, dependency injection wiring |
| **Application** | Services, DTOs, authentication, authorization, mappings |
| **Domain** | Entities, enums, interfaces |
| **Infrastructure** | DbContext, EF Core, repositories, Unit of Work, data seeding |

For the full architecture diagram, see [Library Management System Architecture](docs/Architecture.md).

---

## 4. Quick Start

### Step 1 — Clone the Repository

```bash
git clone https://github.com/Asim00798/LibraryManagementSystem
cd LibraryManagementSystem
```

### Step 2 — Apply the Initial Migration

Install the EF Core command-line tool if you don't have it:

```bash
dotnet tool install --global dotnet-ef
```

Apply the initial migration to create the database schema. Replace the bracketed names with the actual project folders:

```bash
dotnet ef database update --project <Infrastructure project> --startup-project <API project>
```

For example, if the projects are named `LibraryManagementSystem.Infrastructure` and `LibraryManagementSystem.Api`:

```bash
dotnet ef database update --project LibraryManagementSystem.Infrastructure --startup-project LibraryManagementSystem.Api
```

### Step 3 — Set the Connection String

Open `appsettings.json` in the API project and set `ConnectionStrings:DefaultConnection` to your SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=LibraryManagementSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Adjust `Server`, `Database`, and the authentication settings to match your environment. For SQL Server Express, use `Server=localhost\\SQLEXPRESS`.

### Step 4 — Run the API

From the API project folder:

```bash
dotnet run
```

Or from the repository root:

```bash
dotnet run --project <API project>
```

When the API is running, it is available at:

👉 **https://localhost:5001/api/v1**

---

## 5. Seeded Accounts

The database is seeded with a default administrator on first run:

| Field | Value |
|---|---|
| **Username** | `Admin` |
| **Password** | `Admin@12345` |

> ⚠️ **Security:** these credentials are for local development only. Change the password before any shared or production use, and remove or replace the seeded account in any non-development environment.

Other seeded users, along with their roles and permissions, are defined in the **data seed file** in the Infrastructure project.

---

## 6. Verification

After the API starts, confirm the setup:

| # | Check | Expected result |
|:---:|---|---|
| 1 | `dotnet ef database update` completes | No errors |
| 2 | The API starts | Console shows the HTTPS address and no startup exceptions |
| 3 | Sign in with the seeded `Admin` account | Authentication succeeds |
| 4 | Database contains the seeded data | Users, roles, and permissions tables are populated |

---

## 7. Troubleshooting

| Problem | Likely cause | Fix |
|---|---|---|
| `dotnet ef` is not recognized | EF Core tool not installed | Run `dotnet tool install --global dotnet-ef` |
| Cannot connect to SQL Server | Wrong `Server` value or SQL Server not running | Check the instance name and confirm the service is running |
| Login fails with the seeded account | Seed data missing | Confirm the migration completed and the database was created |
| Browser warns about the HTTPS certificate | Development certificate not trusted | Run `dotnet dev-certs https --trust` |
| Port 5001 is already in use | Another process is using the port | Stop the other process, or change the port in the launch settings |

---

*End of Instructions.*
