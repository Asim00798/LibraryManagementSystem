# Library Management System

A professional library management system built with **ASP.NET Core**, **Entity Framework Core**, and a layered **Clean Architecture**.

It manages books, users, staff, memberships, borrowings, and payments across multiple library branches.

---

## Contents

- [Features](#features)
- [Architecture](#architecture)
- [ERD](#erd)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [Documentation](#documentation)
- [License](#license)

---

## Features

The full feature list is in [docs/Features.md](docs/Features.md).

---

## Architecture

The system is organized into four layers. Dependencies point inward toward the Domain, which has no dependencies on other projects.

| Layer | Responsibility |
|---|---|
| **API** | HTTP endpoints, controllers, routing, and dependency injection wiring |
| **Application** | Business logic, services, DTOs, authentication, authorization, and mappings |
| **Domain** | Core entities, enums, and interfaces |
| **Infrastructure** | Persistence with EF Core, repositories, Unit of Work, and data seeding |

For a full diagram, see [docs/Architecture.md](docs/Architecture.md).

---
## ERD

See full entity relatioship diagram [docs/ERD.md](docs/ERD.md).

---

## Technology Stack

| Area | Technology |
|---|---|
| Web API | ASP.NET Core 8 |
| Data access | Entity Framework Core |
| Database | SQL Server |
| Authentication | ASP.NET Core Identity with JWT |
| API documentation | Swagger / OpenAPI |

---

## Getting Started

Setup steps, including cloning, applying the database migration, configuring the connection string, and running the API, are in [docs/Instructions.md](docs/Instructions.md).

Once the API is running, it is available at `https://localhost:5001/api/v1`.

---

## Documentation

Project documentation is in the [`docs/`](docs/) folder:

| Document | Purpose |
|---|---|
| [Architecture](docs/Architecture.md) | System layers, dependencies, and diagram |
| [Instructions](docs/Instructions.md) | Setup, configuration, and first run |

---

## License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.
