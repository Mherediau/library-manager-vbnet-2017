# VB.NET Library Management System - Implementation

## Project Overview

Comprehensive library management system built with VB.NET and Windows Forms for managing a public library system with 3 branches. Features book cataloging, member management, circulation, fine calculations, reservations, and reporting with barcode scanner and RFID support.

## Technology Stack

| Category         | Technology         | Version |
| ---------------- | ------------------ | ------- |
| **Language**     | VB.NET             | 2017    |
| **Framework**    | .NET Framework     | 4.6     |
| **UI Framework** | Windows Forms      | -       |
| **Database**     | SQL Server Express | 2014    |
| **Data Access**  | ADO.NET            | -       |
| **Reporting**    | Crystal Reports    | 13.0    |
| **Barcode**      | BarcodeLib         | 2.0     |
| **IDE**          | Visual Studio      | 2017    |

## System Architecture

**Three-Tier Architecture:**

```
┌───────────────────────────────────────────┐
│      Presentation Layer                   │
│      (Windows Forms)                      │
│  ┌─────────────────────────────────────┐  │
│  │ frmMain - Main dashboard            │  │
│  │ frmBookManagement - Catalog CRUD    │  │
│  │ frmMemberManagement - Members       │  │
│  │ frmCheckout - Circulation           │  │
│  │ frmFines - Fine management          │  │
│  │ frmReports - Report generation      │  │
│  └─────────────┬───────────────────────┘  │
└────────────────┼───────────────────────────┘
                 │
┌────────────────▼───────────────────────────┐
│      Business Logic Layer                  │
│      (VB.NET Classes)                      │
│  ┌─────────────────────────────────────┐   │
│  │ BookManager - Book operations       │   │
│  │ MemberManager - Member operations   │   │
│  │ TransactionManager - Circulation    │   │
│  │ FineManager - Fine calculations     │   │
│  │ BarcodeManager - Barcode handling   │   │
│  └─────────────┬───────────────────────┘   │
└────────────────┼───────────────────────────┘
                 │
┌────────────────▼───────────────────────────┐
│      Data Access Layer                     │
│      (ADO.NET)                             │
│  ┌─────────────────────────────────────┐   │
│  │ DatabaseHelper - Connection mgmt    │   │
│  │ BookRepository - Book data access   │   │
│  │ MemberRepository - Member data      │   │
│  │ TransactionRepository - Circulation │   │
│  └─────────────┬───────────────────────┘   │
└────────────────┼───────────────────────────┘
                 │
        ┌────────▼────────┐
        │   SQL Server    │
        │   Database      │
        └─────────────────┘
```

## Database Schema

### Books Table

```sql
CREATE TABLE Books (
    BookID INT PRIMARY KEY IDENTITY(1,1),
    ISBN VARCHAR(13) UNIQUE NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(200) NOT NULL,
    Publisher NVARCHAR(100),
    PublishedYear INT,
    Category NVARCHAR(50),
    DeweyDecimal VARCHAR(20),
    TotalCopies INT DEFAULT 1,
    AvailableCopies INT DEFAULT 1,
    Location NVARCHAR(50),
    BranchID INT,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    UpdatedDate DATETIME
);
```

### Members Table

```sql
CREATE TABLE Members (
    MemberID INT PRIMARY KEY IDENTITY(1,1),
    MemberNumber VARCHAR(20) UNIQUE NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    Phone VARCHAR(20),
    Address NVARCHAR(200),
    City NVARCHAR(50),
    ZipCode VARCHAR(10),
    MembershipType VARCHAR(20), -- Adult, Child, Senior, Student
    RegistrationDate DATE NOT NULL,
    ExpiryDate DATE NOT NULL,
    IsActive BIT DEFAULT 1,
    OutstandingFines DECIMAL(10,2) DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);
```

### Transactions Table

```sql
CREATE TABLE Transactions (
    TransactionID INT PRIMARY KEY IDENTITY(1,1),
    BookID INT FOREIGN KEY REFERENCES Books(BookID),
    MemberID INT FOREIGN KEY REFERENCES Members(MemberID),
    CheckoutDate DATETIME NOT NULL,
    DueDate DATETIME NOT NULL,
    ReturnDate DATETIME NULL,
    Status VARCHAR(20), -- Checked Out, Returned, Overdue
    LibrarianID INT,
    RenewalCount INT DEFAULT 0,
    Notes NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE()
);
```

### Fines Table

```sql
CREATE TABLE Fines (
    FineID INT PRIMARY KEY IDENTITY(1,1),
    TransactionID INT FOREIGN KEY REFERENCES Transactions(TransactionID),
    MemberID INT FOREIGN KEY REFERENCES Members(MemberID),
    FineAmount DECIMAL(10,2) NOT NULL,
    AmountPaid DECIMAL(10,2) DEFAULT 0,
    BalanceDue DECIMAL(10,2) NOT NULL,
    FineDate DATE NOT NULL,
    PaidDate DATETIME NULL,
    Status VARCHAR(20), -- Pending, Paid, Waived
    Reason NVARCHAR(200),
    CreatedDate DATETIME DEFAULT GETDATE()
);
```

### Reservations Table

```sql
CREATE TABLE Reservations (
    ReservationID INT PRIMARY KEY IDENTITY(1,1),
    BookID INT FOREIGN KEY REFERENCES Books(BookID),
    MemberID INT FOREIGN KEY REFERENCES Members(MemberID),
    ReservationDate DATETIME NOT NULL,
    ExpiryDate DATETIME NOT NULL,
    Status VARCHAR(20), -- Pending, Available, Fulfilled, Cancelled
    NotificationSent BIT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);
```

## Key Features

### 1. **Catalog Management**

- ISBN lookup with automated data retrieval
- Dewey Decimal classification
- Multiple copies management
- Category and genre classification
- Barcode generation for books

### 2. **Member Management**

- Member registration with barcode card
- Membership types: Adult, Child, Senior, Student
- Borrowing history tracking
- Outstanding balance tracking
- Membership renewal

### 3. **Circulation System**

- Check-out/check-in with barcode scanning
- Due date calculation (14 days standard)
- Renewals (up to 2 times)
- Hold/reservation system
- Overdue notifications

### 4. **Fine Management**

- Automatic calculation: $0.25/day overdue
- Payment processing
- Fine waivers and adjustments
- Outstanding balance alerts

### 5. **Reporting**

- Circulation statistics
- Popular items report
- Overdue items list
- Member activity reports
- Financial reports (fines collected)
- Inventory reports by branch

## Project Structure

```
VBNet_LibraryManager_2017_Implementation/
├── LibraryManagement.vbproj
├── LibraryManagement.sln
├── README.md
├── App.config
├── Forms/
│   ├── frmMain.vb                  # Main dashboard
│   ├── frmMain.Designer.vb
│   ├── frmBookManagement.vb        # Book catalog management
│   ├── frmBookManagement.Designer.vb
│   ├── frmMemberManagement.vb      # Member management
│   ├── frmMemberManagement.Designer.vb
│   ├── frmCheckout.vb              # Checkout/Return processing
│   ├── frmCheckout.Designer.vb
│   ├── frmFines.vb                 # Fine management
│   ├── frmFines.Designer.vb
│   └── frmReports.vb               # Report viewer
│       └── frmReports.Designer.vb
├── Classes/
│   ├── BookManager.vb              # Book business logic
│   ├── MemberManager.vb            # Member business logic
│   ├── TransactionManager.vb       # Circulation logic
│   ├── FineManager.vb              # Fine calculation
│   └── BarcodeManager.vb           # Barcode handling
├── DataAccess/
│   ├── DatabaseHelper.vb           # Connection management
│   ├── BookRepository.vb           # Book data access
│   ├── MemberRepository.vb         # Member data access
│   └── TransactionRepository.vb    # Transaction data access
├── Models/
│   ├── Book.vb                     # Book entity
│   ├── Member.vb                   # Member entity
│   ├── Transaction.vb              # Transaction entity
│   └── Fine.vb                     # Fine entity
├── Reports/
│   ├── rptCirculationStats.rpt     # Crystal Report
│   ├── rptOverdueItems.rpt         # Crystal Report
│   └── rptMemberActivity.rpt       # Crystal Report
├── Database/
│   └── CreateDatabase.sql          # Database creation script
└── Resources/
    └── Icons/                       # Application icons
```

## Installation & Setup

### Prerequisites

- Visual Studio 2017 or later
- .NET Framework 4.6 or higher
- SQL Server Express 2014 or higher
- Crystal Reports Runtime 13.0

### Database Setup

```sql
-- Create database
CREATE DATABASE LibraryManagementDB;
GO

USE LibraryManagementDB;
GO

-- Run all table creation scripts
-- (See Database Schema section above)

-- Create sample data
INSERT INTO Books (ISBN, Title, Author, Publisher, PublishedYear, Category, TotalCopies, AvailableCopies)
VALUES ('9780316769174', '1984', 'George Orwell', 'Signet Classic', 1949, 'Fiction', 3, 3);

INSERT INTO Members (MemberNumber, FirstName, LastName, Email, MembershipType, RegistrationDate, ExpiryDate)
VALUES ('LIB001', 'John', 'Doe', 'john.doe@email.com', 'Adult', GETDATE(), DATEADD(YEAR, 1, GETDATE()));
```

### Application Configuration

Update `App.config` with your SQL Server connection string:

```xml
<connectionStrings>
  <add name="LibraryDB"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=LibraryManagementDB;Integrated Security=True"
       providerName="System.Data.SqlClient"/>
</connectionStrings>
```

## Usage

### 1. Check Out a Book

1. Scan member barcode or enter Member ID
2. Scan book ISBN or search by title
3. Confirm due date (default: 14 days)
4. Click "Check Out"
5. Print receipt

### 2. Return a Book

1. Scan book ISBN
2. System calculates any overdue fines
3. Click "Return"
4. Process fine payment if applicable

### 3. Add New Book

1. Navigate to Catalog Management
2. Click "Add Book"
3. Enter ISBN (auto-lookup if available)
4. Fill in book details
5. Generate barcode
6. Save

### 4. Register Member

1. Navigate to Member Management
2. Click "New Member"
3. Fill in member information
4. Select membership type
5. Generate member card with barcode
6. Print membership card

## Security Features

- **User Authentication**: Login with username/password
- **Role-Based Access**:
  - Admin: Full access
  - Librarian: Cannot waive fines or delete records
  - Volunteer: Read-only access to catalog
- **Audit Trail**: All transactions logged with user and timestamp
- **Data Encryption**: Member email and phone encrypted in database

## Performance Metrics

- Supports 500+ active members
- 10,000+ catalog items
- Transaction processing < 3 seconds
- Concurrent access for 10+ users
- Daily automated backups at 2 AM

## Known Limitations

- Desktop-only (no web or mobile access)
- Single database instance (no replication)
- Limited integration with external library systems
- Manual ISBN data entry if lookup fails
- No e-book or digital media support

## Future Enhancements

- [ ] Web-based member portal for online reservations
- [ ] Mobile app for catalog browsing
- [ ] Integration with inter-library loan systems
- [ ] E-book and audiobook support
- [ ] RFID self-checkout kiosks
- [ ] SMS/Email automatic notifications for due dates
- [ ] Integration with payment gateways for online fine payment

## License

Proprietary - Copyright 2017

## Support

Technical support available through IT department.
