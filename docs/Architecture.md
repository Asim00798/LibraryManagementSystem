# Library Management System — Architecture

---

## 1. Overview

The Library Management System is organized as a layered .NET solution with four projects. Dependencies point inward toward the **Domain**, which contains the core model and has no dependencies on other projects.

| Layer | Responsibility | Depends on |
|---|---|---|
| **API** | HTTP requests, controllers, routing, application startup and dependency injection wiring | Application, Infrastructure |
| **Application** | Business logic, services, DTOs, authentication, authorization, mappings | Domain |
| **Domain** | Core entities, enums, interfaces | None |
| **Infrastructure** | Persistence, EF Core, repositories, Unit of Work, data seeding | Domain |

---

## 2. Layers

### 2.1 API Layer

**Purpose:** Exposes the system to clients over HTTP.

**Responsibilities:**

- Receive HTTP requests and return responses.
- Host controllers and define routing.
- Validate the JWT presented with each request and identify the caller from its claims, using the authentication contracts defined in the Application layer.
- Translate between HTTP concerns (status codes, request bodies) and Application services.
- Register Infrastructure implementations with the dependency injection container at startup.

**Does not:** contain business rules, define authentication logic, query the database directly, or define entities.

### 2.2 Application Layer

**Purpose:** Implements the library's use cases.

**Responsibilities:**

- Business logic and services that coordinate each use case.
- **Authentication:** JWT-based. Defines how users are authenticated, issues tokens on successful login, and exposes the contracts the API uses to validate them.
- Authorization rules that decide who may perform an operation.
- Data transfer objects (DTOs) that cross the API boundary.
- Mappings between domain entities and DTOs.

**Does not:** reference Infrastructure or EF Core. It works only with Domain types and the interfaces the Domain defines.

### 2.3 Domain Layer

**Purpose:** Holds the core of the system, independent of any technology.

**Responsibilities:**

- Core entities and their behavior, organized by feature folder.
- Enums, placed beside the entities they belong to.
- Shared abstractions, entities, and enums used across features, placed in the `Shared` folder.
- Interfaces, including the repository and Unit of Work contracts that Infrastructure implements.

**Does not:** depend on any other project, framework, or data-access technology.

### 2.4 Infrastructure Layer

**Purpose:** Implements the technical details the Domain defines as interfaces.

**Responsibilities:**

- EF Core `DbContext`, entity configurations, and migrations.
- Repository implementations.
- Unit of Work implementation that commits changes as one transaction.
- Data seeding.

**Does not:** contain business rules or depend on the Application or API layers.

---

## 3. Dependency Rules

| Project | May reference | Must not reference |
|---|---|---|
| Domain | Nothing | Application, Infrastructure, API |
| Application | Domain | Infrastructure, API |
| Infrastructure | Domain | Application, API |
| API | Application, Infrastructure | — |

The Application layer depends only on interfaces defined in the Domain. The Infrastructure layer implements those interfaces, and the API layer connects the two at startup through dependency injection. This keeps business logic independent of the database.

---

## 4. Architecture Diagram

```mermaid
graph TD
    subgraph API_Layer ["API Layer"]
        API["Controllers and routing<br/>HTTP requests<br/>Dependency injection wiring"]
    end

    subgraph App_Infra ["Application and Infrastructure"]
        direction LR
        subgraph App_Layer ["Application Layer"]
            Application["Business logic, services, DTOs<br/>Authentication, authorization, mappings"]
        end
        subgraph Infra_Layer ["Infrastructure Layer"]
            Infrastructure["Persistence, EF Core, repositories<br/>Unit of Work, data seeding"]
        end
    end

    subgraph Domain_Layer ["Domain Layer"]
        Domain["Core entities, enums, interfaces<br/>No dependencies"]
    end

    API --> Application
    API --> Infrastructure
    Application --> Domain
    Infrastructure --> Domain

    style API fill:#f9f,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5
    style Application fill:#bfb,stroke:#333,stroke-width:2px
    style Infrastructure fill:#ffb,stroke:#333,stroke-width:2px
    style Domain fill:#fff,stroke:#333,stroke-width:2px
```

---

## 5. Project Structure

### 5.1 Solution Layout

```text
LibraryManagementSystem.sln
├── LibraryManagementSystem.Api/             Controllers, routing, startup, DI wiring
├── LibraryManagementSystem.Application/     Services, DTOs, authentication, authorization, mappings
├── LibraryManagementSystem.Domain/          Entities, enums, interfaces
└── LibraryManagementSystem.Infrastructure/  DbContext, EF Core, repositories, Unit of Work, seeding
```

### 5.2 Folder Conventions

| Convention | Rule |
|---|---|
| **Feature folders** | Each feature folder holds the entities and enums for that feature, with sub-folders where a feature has several aggregates (for example, `Catalog/Books` and `Catalog/Authors`). |
| **Co-location** | Enums sit in the same folder as the entities that use them. |
| **Shared folder** | Only types used across features belong in `Shared`. Abstractions, entities, and enums are separated into sub-folders. |
| **Constants** | Constants that belong to one feature sit beside that feature's entities (for example, `BorrowingConstants.cs`). |

---

## 6. Key Design Decisions

### 6.1 Repository and Unit of Work Interfaces Live in the Domain

Because the Application layer may reference only the Domain, the repository and Unit of Work interfaces are declared in the Domain (`Shared/Abstractions/IBaseRepository.cs` and `IUnitOfWork.cs`). Application services depend on those interfaces. Infrastructure supplies the EF Core implementations, so the business logic never depends on EF Core.

### 6.2 Mapping Lives in the Application Layer

Mappings between entities and DTOs are part of the Application layer. The API layer receives and returns DTOs only, so entities never leave the Application boundary.

### 6.3 Authorization Lives in the Application Layer

Authorization rules are enforced in the Application layer, so every service applies the same rules regardless of how it is called. The API layer may apply coarse checks, such as requiring an authenticated user, but the Application layer makes the final decision.

### 6.4 Data Seeding Lives in the Infrastructure Layer

Seed data depends on the database schema, so it belongs with persistence code in the Infrastructure layer. The API layer triggers seeding at startup.

### 6.5 Dependency Injection Is Configured in the API Layer

The API layer is the only project that references Infrastructure. It registers the Infrastructure implementations against the Domain interfaces at startup. This is the one place where the layers meet.

### 6.6 Authentication Is JWT-Based and Defined in the Application Layer

Authentication uses JSON Web Tokens (JWT). The Application layer owns the authentication logic:

- **Login:** verifies the user's credentials and issues a signed JWT.
- **Token contracts:** define how a token is validated and how its claims are read.

The API layer does not implement authentication itself. Its controllers rely on the Application layer's contracts to validate the JWT on each request and to identify the caller from the token's claims. Because the token carries the caller's identity, each request can be authenticated without a server-side session.

The user and role entities used by authentication sit in the Domain's `Security` folder (`User`, `Role`, `Permission`, `RolePermission`), and the current-user contract (`ICurrentUser`) sits in `Shared/Abstractions`, so that the Application layer can reference them without depending on any other project.

### 6.7 Entities and Enums Are Organized by Feature

Entities and their enums are grouped by feature folder rather than by type. A developer working on borrowing finds `Borrowing`, `BorrowingStatus`, and `BorrowingConstants` in one place. Only types shared across features move to `Shared`.

---

## 7. Request Flow

A typical request, such as borrowing a book, moves through the layers as follows:

1. The **API** receives the HTTP request, validates its JWT, and identifies the caller from the token's claims. The controller then validates the request shape.
2. The controller calls an **Application** service, passing a DTO.
3. The service checks authorization, loads entities through a repository interface defined in the **Domain**, and applies business rules by calling methods on the entities.
4. The service saves changes through the Unit of Work interface.
5. The **Infrastructure** implementation runs the save as a single database transaction.
6. The service returns a DTO to the controller, which returns the HTTP response.

---

## 8. Cross-Cutting Concerns

| Concern | Location | Notes |
|---|---|---|
| Authentication | Application (issues and defines JWTs), API (validates them on each request) | JWT-based; the caller is identified from token claims and exposed through `ICurrentUser` |
| Authorization rules | Application | Final decision for every operation |
| Input shape validation | API | Checks request structure before calling services |
| Business rule validation | Domain and Application | Entities protect their own invariants; services coordinate rules that span entities |
| Transactions | Infrastructure (Unit of Work) | One transaction per committed operation |
| Mapping | Application | Explicit mapping between entities and DTOs |
| Seeding | Infrastructure | Triggered by the API at startup |

---

*End of Library Management System Architecture.*
