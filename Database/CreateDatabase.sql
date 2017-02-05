-- =============================================
-- Library Management System Database Setup
-- SQL Server 2014+
-- =============================================

USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'LibraryManagementDB')
BEGIN
    CREATE DATABASE LibraryManagementDB;
END
GO

USE LibraryManagementDB;
GO

-- =============================================
-- Table: Books
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Books]') AND type in (N'U'))
BEGIN
    CREATE TABLE Books (
        BookID INT PRIMARY KEY IDENTITY(1,1),
        ISBN VARCHAR(13) UNIQUE NOT NULL,
        Title NVARCHAR(200) NOT NULL,
        Author NVARCHAR(200) NOT NULL,
        Publisher NVARCHAR(100),
        PublishedYear INT,
        Category NVARCHAR(50),
        DeweyDecimal VARCHAR(20),
        TotalCopies INT DEFAULT 1 CHECK (TotalCopies >= 1),
        AvailableCopies INT DEFAULT 1 CHECK (AvailableCopies >= 0),
        Location NVARCHAR(50),
        BranchID INT,
        IsActive BIT DEFAULT 1,
        CreatedDate DATETIME DEFAULT GETDATE(),
        UpdatedDate DATETIME NULL
    );

    CREATE INDEX IX_Books_ISBN ON Books(ISBN);
    CREATE INDEX IX_Books_Title ON Books(Title);
    CREATE INDEX IX_Books_Category ON Books(Category);
END
GO

-- =============================================
-- Table: Members
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Members]') AND type in (N'U'))
BEGIN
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
        MembershipType VARCHAR(20) NOT NULL CHECK (MembershipType IN ('Adult', 'Child', 'Senior', 'Student')),
        RegistrationDate DATE NOT NULL,
        ExpiryDate DATE NOT NULL,
        IsActive BIT DEFAULT 1,
        OutstandingFines DECIMAL(10,2) DEFAULT 0 CHECK (OutstandingFines >= 0),
        CreatedDate DATETIME DEFAULT GETDATE()
    );

    CREATE INDEX IX_Members_MemberNumber ON Members(MemberNumber);
    CREATE INDEX IX_Members_Name ON Members(LastName, FirstName);
END
GO

-- =============================================
-- Table: Transactions
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Transactions]') AND type in (N'U'))
BEGIN
    CREATE TABLE Transactions (
        TransactionID INT PRIMARY KEY IDENTITY(1,1),
        BookID INT NOT NULL FOREIGN KEY REFERENCES Books(BookID),
        MemberID INT NOT NULL FOREIGN KEY REFERENCES Members(MemberID),
        CheckoutDate DATETIME NOT NULL DEFAULT GETDATE(),
        DueDate DATETIME NOT NULL,
        ReturnDate DATETIME NULL,
        Status VARCHAR(20) NOT NULL DEFAULT 'Checked Out' CHECK (Status IN ('Checked Out', 'Returned', 'Overdue')),
        LibrarianID INT NULL,
        RenewalCount INT DEFAULT 0 CHECK (RenewalCount >= 0),
        Notes NVARCHAR(500),
        CreatedDate DATETIME DEFAULT GETDATE()
    );

    CREATE INDEX IX_Transactions_BookID ON Transactions(BookID);
    CREATE INDEX IX_Transactions_MemberID ON Transactions(MemberID);
    CREATE INDEX IX_Transactions_Status ON Transactions(Status);
    CREATE INDEX IX_Transactions_DueDate ON Transactions(DueDate);
END
GO

-- =============================================
-- Table: Fines
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Fines]') AND type in (N'U'))
BEGIN
    CREATE TABLE Fines (
        FineID INT PRIMARY KEY IDENTITY(1,1),
        TransactionID INT NOT NULL FOREIGN KEY REFERENCES Transactions(TransactionID),
        MemberID INT NOT NULL FOREIGN KEY REFERENCES Members(MemberID),
        FineAmount DECIMAL(10,2) NOT NULL CHECK (FineAmount >= 0),
        AmountPaid DECIMAL(10,2) DEFAULT 0 CHECK (AmountPaid >= 0),
        BalanceDue DECIMAL(10,2) NOT NULL CHECK (BalanceDue >= 0),
        FineDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        PaidDate DATETIME NULL,
        Status VARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Paid', 'Waived')),
        Reason NVARCHAR(200),
        CreatedDate DATETIME DEFAULT GETDATE()
    );

    CREATE INDEX IX_Fines_MemberID ON Fines(MemberID);
    CREATE INDEX IX_Fines_Status ON Fines(Status);
END
GO

-- =============================================
-- Table: Reservations
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Reservations]') AND type in (N'U'))
BEGIN
    CREATE TABLE Reservations (
        ReservationID INT PRIMARY KEY IDENTITY(1,1),
        BookID INT NOT NULL FOREIGN KEY REFERENCES Books(BookID),
        MemberID INT NOT NULL FOREIGN KEY REFERENCES Members(MemberID),
        ReservationDate DATETIME NOT NULL DEFAULT GETDATE(),
        ExpiryDate DATETIME NOT NULL,
        Status VARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Available', 'Fulfilled', 'Cancelled')),
        NotificationSent BIT DEFAULT 0,
        CreatedDate DATETIME DEFAULT GETDATE()
    );

    CREATE INDEX IX_Reservations_BookID ON Reservations(BookID);
    CREATE INDEX IX_Reservations_MemberID ON Reservations(MemberID);
    CREATE INDEX IX_Reservations_Status ON Reservations(Status);
END
GO

-- =============================================
-- Table: Users (Library Staff)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE Users (
        UserID INT PRIMARY KEY IDENTITY(1,1),
        Username VARCHAR(50) UNIQUE NOT NULL,
        PasswordHash VARCHAR(256) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        Role VARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Librarian', 'Volunteer')),
        IsActive BIT DEFAULT 1,
        LastLogin DATETIME NULL,
        CreatedDate DATETIME DEFAULT GETDATE()
    );

    CREATE INDEX IX_Users_Username ON Users(Username);
END
GO

-- =============================================
-- Insert Sample Data
-- =============================================

-- Sample Books
INSERT INTO Books (ISBN, Title, Author, Publisher, PublishedYear, Category, DeweyDecimal, TotalCopies, AvailableCopies)
VALUES 
    ('9780316769174', 'The Catcher in the Rye', 'J.D. Salinger', 'Little, Brown and Company', 1951, 'Fiction', '813.54', 3, 3),
    ('9780141439518', 'Pride and Prejudice', 'Jane Austen', 'Penguin Classics', 1813, 'Romance', '823.7', 2, 2),
    ('9780451524935', '1984', 'George Orwell', 'Signet Classic', 1949, 'Fiction', '823.912', 4, 4),
    ('9780061120084', 'To Kill a Mockingbird', 'Harper Lee', 'Harper Perennial', 1960, 'Fiction', '813.54', 3, 3),
    ('9780743273565', 'The Great Gatsby', 'F. Scott Fitzgerald', 'Scribner', 1925, 'Fiction', '813.52', 2, 2);
GO

-- Sample Members
INSERT INTO Members (MemberNumber, FirstName, LastName, Email, Phone, Address, City, ZipCode, MembershipType, RegistrationDate, ExpiryDate)
VALUES 
    ('LIB001', 'John', 'Doe', 'john.doe@email.com', '555-0101', '123 Main St', 'Springfield', '12345', 'Adult', GETDATE(), DATEADD(YEAR, 1, GETDATE())),
    ('LIB002', 'Jane', 'Smith', 'jane.smith@email.com', '555-0102', '456 Oak Ave', 'Springfield', '12345', 'Adult', GETDATE(), DATEADD(YEAR, 1, GETDATE())),
    ('LIB003', 'Emily', 'Johnson', 'emily.j@email.com', '555-0103', '789 Elm St', 'Springfield', '12346', 'Student', GETDATE(), DATEADD(YEAR, 1, GETDATE()));
GO

-- Sample Admin User (password: admin123 - hashed)
INSERT INTO Users (Username, PasswordHash, FullName, Role, IsActive)
VALUES ('admin', 'E10ADC3949BA59ABBE56E057F20F883E', 'System Administrator', 'Admin', 1);
GO

PRINT 'Database setup completed successfully!';
GO
