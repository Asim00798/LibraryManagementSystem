# Library Management System — Entity Relationship Diagram

This document presents the database design as an entity relationship diagram (ERD). Each entity lists its columns with data types, primary keys (PK), and foreign keys (FK). Columns marked *nullable* accept `NULL`.

---

## 1. Entity Relationship Diagram

```mermaid
erDiagram
    Address {
        GUID Id PK
        string Street
        string City
        string State "nullable"
        string LocationMapUrl "nullable"
        AddressType Type
        GUID PersonId FK "nullable, FK to Person"
    }

    Person {
        GUID Id PK
        string FirstName
        string SecondName "nullable"
        string ThirdName "nullable"
        string LastName
        DateTime DateOfBirth
        GenderType Gender
        string ProfileImageUrl "nullable"
        GUID AddressId FK "nullable, FK to Address"
    }

    User {
        GUID Id PK
        GUID RegistrationId FK "FK to Registration"
    }

    Registration {
        GUID Id PK
        GUID PersonId FK "FK to Person"
        RegistrationStatus Status
    }

    BookTitle {
        int Id PK
        string Title
        string ISBN
        GUID PublisherId FK "FK to Publisher"
        int CategoryId FK "FK to Category"
        int LanguageId FK "FK to Language"
    }

    BookCopy {
        GUID Id PK
        int BookTitleId FK "FK to BookTitle"
        GUID PublisherId FK "FK to Publisher"
        GUID ShelfId FK "nullable, FK to Shelf"
        GUID BranchId FK "nullable, FK to Branch"
        string Barcode "nullable"
        BookCopyStatus CopyStatus
        BookPhysicalState PhysicalState
        DateTime RemovedDate "nullable"
    }

    BookAuthor {
        int BookTitleId FK "FK to BookTitle"
        int AuthorId FK "FK to Author"
    }

    Author {
        int Id PK
        string Name
        int AuthorDetailId FK "nullable, FK to AuthorDetail"
    }

    AuthorDetail {
        int Id PK
        GUID CountryId FK "nullable, FK to Country"
        string Alias "nullable"
        string Awards "nullable"
        string BiographyExtended "nullable"
    }

    Branch {
        GUID Id PK
        string Name
        BranchType Type
        GUID AddressId FK "FK to Address"
        GUID ManagedByStaffId FK "nullable, FK to Staff"
    }

    Shelf {
        GUID Id PK
        string Code
        GUID BranchId FK "FK to Branch"
    }

    Borrowing {
        GUID Id PK
        GUID UserId FK "FK to User"
        GUID BookCopyId FK "FK to BookCopy"
        GUID ReservationId FK "nullable, FK to Reservation"
        decimal PricePerDay
        byte NumberOfLateDays
        BorrowingStatus Status
        DateTime BorrowedAt
        DateTime DueAt "nullable"
        DateTime ReturnedAt "nullable"
    }

    Reservation {
        GUID Id PK
        GUID UserId FK "FK to User"
        GUID BookCopyId FK "FK to BookCopy"
        GUID BorrowingId FK "nullable, FK to Borrowing"
        DateTime ReservationDate
        DateTime ExpiryDate
        ReservationStatus Status
    }

    Publisher {
        GUID Id PK
        string Name
        GUID AddressId FK "nullable, FK to Address"
    }

    Category {
        int Id PK
        string Name
        string Description "nullable"
    }

    Language {
        int Id PK
        string Name
    }

    Membership {
        GUID Id PK
        MembershipType MembershipType
        bool IsActive
        string Description "nullable"
    }

    Subscription {
        GUID Id PK
        GUID UserId FK "FK to User"
        GUID MembershipId FK "FK to Membership"
        GUID BranchId FK "nullable, FK to Branch"
        DateTime StartDate
        DateTime EndDate
        bool IsExtended
        DateTime ExtendedUntil "nullable"
        SubscriptionStatus Status
    }

    PaymentLog {
        GUID Id PK
        GUID UserId FK "FK to User"
        GUID BorrowingId FK "nullable, FK to Borrowing"
        GUID MembershipId FK "nullable, FK to Membership"
        decimal Amount
        DateTime PaymentDate
        PaymentType PaymentType
        PaymentMethod PaymentMethod
        PaymentStatus PaymentStatus
        Currency Currency
        GUID ParentPaymentId FK "nullable, self-reference to PaymentLog"
        string Notes "nullable"
    }

    Contact {
        GUID Id PK
        GUID PersonId FK "FK to Person"
        ContactType Type
        string Value
        bool IsPrimary
    }

    Notification {
        GUID Id PK
        GUID ContactId FK "FK to Contact"
        string Message
        MessageStatus Status
        bool IsRead
        DateTime DeliveredAt "nullable"
        DateTime ReadAt "nullable"
    }

    Staff {
        GUID Id PK
        GUID PersonId FK "FK to Person"
        GUID BranchId FK "FK to Branch"
        string EmployeeNumber
        DateTime HireDate
        string Position
    }

    StaffAttendance {
        GUID Id PK
        GUID StaffId FK "FK to Staff"
        DateTime AttendanceTime
        bool IsPresent
    }

    Event {
        GUID Id PK
        string Name
        string Description
        DateTime StartTime
        DateTime EndTime
        GUID BranchId FK "nullable, FK to Branch"
    }

    Nationality {
        GUID Id PK
        GUID PersonId FK "FK to Person"
        GUID CountryId FK "FK to Country"
        GUID ResidencyId FK "nullable, FK to Residency"
        string NationalIdNumber "nullable"
        string PassportNumber "nullable"
    }

    Residency {
        GUID Id PK
        GUID PersonId FK "FK to Person"
        GUID CountryId FK "FK to Country"
        string ResidencyNumber
        DateTime ValidUntil "nullable"
    }

    Review {
        GUID Id PK
        GUID UserId FK "nullable, FK to User"
        int BookTitleId FK "nullable, FK to BookTitle"
        string Comment
        ReviewRate ReviewRate
    }

    Country {
        GUID Id PK
        string Name
        string ISOCode
    }

    %% Person and identity
    Person ||--o{ Registration : has
    Person ||--o{ Contact : has
    Person ||--|| Address : lives_at
    Person ||--o{ Nationality : has
    Person ||--o{ Residency : has
    Registration ||--|| User : links
    Contact ||--o{ Notification : receives

    %% Catalog
    BookTitle ||--o{ BookCopy : has
    BookTitle ||--o{ Review : reviewed
    BookTitle }o--o{ Author : written_by
    BookTitle }o--|| Publisher : published_by
    BookTitle }o--|| Category : categorized_as
    BookTitle }o--|| Language : in
    Author ||--|| AuthorDetail : details
    AuthorDetail }o--|| Country : from

    %% Facilities and staff
    Branch ||--o{ Shelf : contains
    Branch ||--o{ BookCopy : owns
    Branch ||--o{ Staff : employs
    Branch ||--o{ Event : hosts
    Staff ||--o{ StaffAttendance : tracks
    Staff }o--o{ Branch : manages
    Staff }o--o{ Event : participates
    BookCopy }o--|| Shelf : stored_on
    BookCopy }o--|| Branch : belongs_to
    Nationality }o--|| Country : belongs_to
    Residency }o--|| Country : in

    %% Circulation
    User ||--o{ Subscription : subscribes
    User ||--o{ Borrowing : borrows
    User ||--o{ PaymentLog : pays
    User ||--o{ Review : writes
    BookCopy ||--o{ Borrowing : borrowed
    BookCopy ||--o{ Reservation : reserved
    Reservation ||--|| Borrowing : may_convert
    Membership ||--o{ Subscription : includes
    Membership ||--o{ PaymentLog : has
    Subscription ||--o{ PaymentLog : generates
    PaymentLog ||--o{ PaymentLog : child_payments
```

---

## 2. Entity Groups

| Group | Entities |
|---|---|
| **People and identity** | Address, Person, User, Registration, Contact, Notification, Nationality, Residency |
| **Catalog** | BookTitle, BookCopy, BookAuthor, Author, AuthorDetail, Publisher, Category, Language, Review |
| **Facilities and staff** | Branch, Shelf, Staff, StaffAttendance, Event |
| **Circulation** | Borrowing, Reservation, Membership, Subscription |
| **Payments** | PaymentLog |
| **Reference** | Country |

---

## 3. Direct Relations by Entity Group

**How to read the tables**

- **Entity** — the entity in this group that owns the relation.
- **Related entity** — the entity it relates to directly. The group is shown in brackets when it differs from the current group.
- **Cardinality** — read from *Entity* to *Related entity*. For example, `1 : many` means one Entity relates to many Related entities.
- **Foreign key** — the column that implements the relation.

A relation between two entities in the same group appears once. A relation that crosses groups appears in both groups' tables.

### 3.1 People and Identity

| Entity | Related entity | Cardinality | Foreign key |
|---|---|---|---|
| Person | Registration | 1 : many | `Registration.PersonId` |
| Person | Contact | 1 : many | `Contact.PersonId` |
| Person | Address | 1 : 1 | `Person.AddressId` |
| Person | Nationality | 1 : many | `Nationality.PersonId` |
| Person | Residency | 1 : many | `Residency.PersonId` |
| Registration | User | 1 : 1 | `User.RegistrationId` |
| Contact | Notification | 1 : many | `Notification.ContactId` |
| Nationality | Country *(Reference)* | many : 1 | `Nationality.CountryId` |
| Residency | Country *(Reference)* | many : 1 | `Residency.CountryId` |
| User | Subscription *(Circulation)* | 1 : many | `Subscription.UserId` |
| User | Borrowing *(Circulation)* | 1 : many | `Borrowing.UserId` |
| User | PaymentLog *(Payments)* | 1 : many | `PaymentLog.UserId` |
| User | Review *(Catalog)* | 1 : many | `Review.UserId` |

### 3.2 Catalog

| Entity | Related entity | Cardinality | Foreign key |
|---|---|---|---|
| BookTitle | BookCopy | 1 : many | `BookCopy.BookTitleId` |
| BookTitle | Review | 1 : many | `Review.BookTitleId` |
| BookTitle | Author | many : many | `BookAuthor` (join table) |
| BookTitle | Publisher | many : 1 | `BookTitle.PublisherId` |
| BookTitle | Category | many : 1 | `BookTitle.CategoryId` |
| BookTitle | Language | many : 1 | `BookTitle.LanguageId` |
| Author | AuthorDetail | 1 : 1 | `Author.AuthorDetailId` |
| AuthorDetail | Country *(Reference)* | many : 1 | `AuthorDetail.CountryId` |
| BookCopy | Shelf *(Facilities)* | many : 1 | `BookCopy.ShelfId` |
| BookCopy | Branch *(Facilities)* | many : 1 | `BookCopy.BranchId` |
| BookCopy | Borrowing *(Circulation)* | 1 : many | `Borrowing.BookCopyId` |
| BookCopy | Reservation *(Circulation)* | 1 : many | `Reservation.BookCopyId` |
| Review | User *(People)* | many : 1 | `Review.UserId` |

### 3.3 Facilities and Staff

| Entity | Related entity | Cardinality | Foreign key |
|---|---|---|---|
| Branch | Shelf | 1 : many | `Shelf.BranchId` |
| Branch | BookCopy *(Catalog)* | 1 : many | `BookCopy.BranchId` |
| Branch | Staff | 1 : many | `Staff.BranchId` |
| Branch | Event | 1 : many | `Event.BranchId` |
| Shelf | BookCopy *(Catalog)* | 1 : many | `BookCopy.ShelfId` |
| Staff | StaffAttendance | 1 : many | `StaffAttendance.StaffId` |
| Staff | Branch | many : many | `Branch.ManagedByStaffId` |
| Staff | Event | many : many | `EventActiveStaff` (join table) |

### 3.4 Circulation

| Entity | Related entity | Cardinality | Foreign key |
|---|---|---|---|
| Borrowing | User *(People)* | many : 1 | `Borrowing.UserId` |
| Borrowing | BookCopy *(Catalog)* | many : 1 | `Borrowing.BookCopyId` |
| Borrowing | Reservation | 1 : 1 | `Borrowing.ReservationId` and `Reservation.BorrowingId` |
| Reservation | BookCopy *(Catalog)* | many : 1 | `Reservation.BookCopyId` |
| Membership | Subscription | 1 : many | `Subscription.MembershipId` |
| Membership | PaymentLog *(Payments)* | 1 : many | `PaymentLog.MembershipId` |
| Subscription | User *(People)* | many : 1 | `Subscription.UserId` |
| Subscription | PaymentLog *(Payments)* | 1 : many | None (no column) |

### 3.5 Payments

| Entity | Related entity | Cardinality | Foreign key |
|---|---|---|---|
| PaymentLog | User *(People)* | many : 1 | `PaymentLog.UserId` |
| PaymentLog | Membership *(Circulation)* | many : 1 | `PaymentLog.MembershipId` |
| PaymentLog | Subscription *(Circulation)* | many : 1 | None (no column) |
| PaymentLog (parent) | PaymentLog (child) | 1 : many | `PaymentLog.ParentPaymentId` |

### 3.6 Reference

| Entity | Related entity | Cardinality | Foreign key |
|---|---|---|---|
| Country | AuthorDetail *(Catalog)* | 1 : many | `AuthorDetail.CountryId` |
| Country | Nationality *(People)* | 1 : many | `Nationality.CountryId` |
| Country | Residency *(People)* | 1 : many | `Residency.CountryId` |

---

## 4. Relationships Summary

- **1–1:** Person ↔ Address, Registration ↔ User, Author ↔ AuthorDetail
- **1–M:** Person → Contacts, User → Subscriptions, Branch → BookCopies, Branch → Staffs
- **M–M:** BookTitle ↔ Author (via BookAuthor), Event ↔ Staff (EventActiveStaff), Staff ↔ Branch (ManagedBranches)
- **Self-reference:** PaymentLog → ParentPayment → ChildPayments

---

## 5. Enumerations

| Enumeration | Used by |
|---|---|
| AddressType | Address.Type |
| GenderType | Person.Gender |
| RegistrationStatus | Registration.Status |
| BookCopyStatus | BookCopy.CopyStatus |
| BookPhysicalState | BookCopy.PhysicalState |
| BranchType | Branch.Type |
| BorrowingStatus | Borrowing.Status |
| ReservationStatus | Reservation.Status |
| MembershipType | Membership.MembershipType |
| SubscriptionStatus | Subscription.Status |
| PaymentType | PaymentLog.PaymentType |
| PaymentMethod | PaymentLog.PaymentMethod |
| PaymentStatus | PaymentLog.PaymentStatus |
| Currency | PaymentLog.Currency |
| ContactType | Contact.Type |
| MessageStatus | Notification.Status |
| ReviewRate | Review.ReviewRate |

---

*End of Entity Relationship Diagram.*
