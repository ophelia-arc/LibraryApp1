USE master;
GO
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'LibraryDB')
BEGIN
    ALTER DATABASE LibraryDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LibraryDB;
END
GO

CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO

-- 1. Authors cədvəli
CREATE TABLE Authors (
    AuthorId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(120) NOT NULL,
    Country NVARCHAR(80) NULL
);
GO

-- 2. Books cədvəli (FK: Books -> Authors)
CREATE TABLE Books (
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL,
    ISBN NVARCHAR(40) NULL,
    PublishYear INT NULL,
    AuthorId INT NOT NULL,
    CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorId) REFERENCES Authors(AuthorId)
);
GO

-- 3. Members cədvəli (UNIQUE: Members.Email)
CREATE TABLE Members (
    MemberId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(120) NOT NULL,
    Email NVARCHAR(120) NOT NULL UNIQUE,
    Phone NVARCHAR(30) NULL
);
GO

-- 4. Loans cədvəli (FK: Loans -> Books, Loans -> Members)
CREATE TABLE Loans (
    LoanId INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT NOT NULL,
    MemberId INT NOT NULL,
    LoanDate DATE NOT NULL,
    ReturnDate DATE NULL,
    CONSTRAINT FK_Loans_Books FOREIGN KEY (BookId) REFERENCES Books(BookId),
    CONSTRAINT FK_Loans_Members FOREIGN KEY (MemberId) REFERENCES Members(MemberId)
);
GO

-- İlkin nümunə məlumatlar
INSERT INTO Authors (FullName, Country) VALUES
(N'Nizami Gəncəvi', N'Azərbaycan'),
(N'Hüseyn Cavid', N'Azərbaycan'),
(N'Corc Oruell', N'Böyük Britaniya');
GO

INSERT INTO Books (Title, ISBN, PublishYear, AuthorId) VALUES
(N'Xəmsə', N'978-9952-001', 1188, 1),
(N'İblis', N'978-9952-002', 1918, 2),
(N'1984', N'978-0-452-28423-4', 1949, 3);
GO

INSERT INTO Members (FullName, Email, Phone) VALUES
(N'Aysel Məmmədova', N'aysel@mail.az', N'050-111-22-33'),
(N'Orxan Əliyev', N'orxan@mail.az', N'055-444-55-66');
GO

INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES
(1, 1, DATEADD(DAY, -5, CAST(GETDATE() AS DATE)), NULL),
(3, 2, DATEADD(DAY, -12, CAST(GETDATE() AS DATE)), DATEADD(DAY, -2, CAST(GETDATE() AS DATE)));
GO
