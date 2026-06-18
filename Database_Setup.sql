-- ============================================================
--  Library Management System — SQL Server Setup Script
--  Run this in SQL Server Management Studio (SSMS) once
--  before launching the application.
-- ============================================================

-- 1. Create the database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'LibraryDB')
    CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

-- 2. Books table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Books' AND xtype='U')
CREATE TABLE Books (
    Id          NVARCHAR(10)  PRIMARY KEY,
    Title       NVARCHAR(200) NOT NULL,
    Author      NVARCHAR(150) NOT NULL,
    Genre       NVARCHAR(50)  NOT NULL,
    ISBN        NVARCHAR(20)  NOT NULL UNIQUE,
    TotalCopies INT           NOT NULL DEFAULT 1,
    Available   INT           NOT NULL DEFAULT 1,
    AddedOn     DATETIME2     NOT NULL DEFAULT GETDATE()
);
GO

-- 3. Members table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Members' AND xtype='U')
CREATE TABLE Members (
    Id          NVARCHAR(10)  PRIMARY KEY,
    FullName    NVARCHAR(150) NOT NULL,
    Email       NVARCHAR(150) NOT NULL UNIQUE,
    Phone       NVARCHAR(20)  NOT NULL,
    MemberType  NVARCHAR(20)  NOT NULL,   -- Student / Faculty / Public
    JoinedOn    DATETIME2     NOT NULL DEFAULT GETDATE(),
    IsActive    BIT           NOT NULL DEFAULT 1
);
GO

-- 4. BorrowRecords table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BorrowRecords' AND xtype='U')
CREATE TABLE BorrowRecords (
    Id          NVARCHAR(10)  PRIMARY KEY,
    BookId      NVARCHAR(10)  NOT NULL REFERENCES Books(Id),
    MemberId    NVARCHAR(10)  NOT NULL REFERENCES Members(Id),
    BorrowDate  DATETIME2     NOT NULL DEFAULT GETDATE(),
    DueDate     DATETIME2     NOT NULL,
    ReturnDate  DATETIME2     NULL,
    Status      NVARCHAR(20)  NOT NULL DEFAULT 'Borrowed'  -- Borrowed / Returned / Overdue
);
GO

-- 5. Seed sample data
IF NOT EXISTS (SELECT TOP 1 1 FROM Books)
BEGIN
    INSERT INTO Books (Id, Title, Author, Genre, ISBN, TotalCopies, Available) VALUES
    ('B-000001', 'Clean Code',                  'Robert C. Martin', 'Technology', '978-0132350884', 3, 3),
    ('B-000002', 'The Great Gatsby',             'F. Scott Fitzgerald', 'Fiction', '978-0743273565', 2, 2),
    ('B-000003', 'Introduction to Algorithms',  'Cormen et al.',    'Technology', '978-0262033848', 2, 2),
    ('B-000004', 'To Kill a Mockingbird',        'Harper Lee',       'Fiction',    '978-0061935466', 3, 3),
    ('B-000005', 'Sapiens',                      'Yuval Noah Harari','History',    '978-0062316097', 2, 2);

    INSERT INTO Members (Id, FullName, Email, Phone, MemberType) VALUES
    ('M-000001', 'Ali Hassan',    'ali@uni.edu',    '0300-1234567', 'Student'),
    ('M-000002', 'Sara Ahmed',    'sara@uni.edu',   '0311-9876543', 'Faculty'),
    ('M-000003', 'Usman Khan',    'usman@gmail.com','0321-5556677', 'Public');
END
GO

PRINT 'LibraryDB setup complete.';
