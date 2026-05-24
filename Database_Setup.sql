-- =====================================================
-- Windows Programming Project Database
-- جامعة برج العرب التكنولوجية
-- =====================================================

-- Create Database
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'WindowsProgrammingDB')
BEGIN
    ALTER DATABASE WindowsProgrammingDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE
    DROP DATABASE WindowsProgrammingDB
END
CREATE DATABASE WindowsProgrammingDB
GO

USE WindowsProgrammingDB
GO

-- =====================================================
-- Create Tables
-- =====================================================

-- Departments Table
CREATE TABLE Departments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Manager NVARCHAR(100) NOT NULL
)
GO

-- Courses Table
CREATE TABLE Courses (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Degree INT NOT NULL,
    MinDegree INT NOT NULL,
    Hours INT NOT NULL,
    DepartmentId INT NOT NULL,
    FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
)
GO

-- Instructors Table
CREATE TABLE Instructors (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Image NVARCHAR(255),
    Salary DECIMAL(10,2) NOT NULL,
    Address NVARCHAR(255) NOT NULL,
    DepartmentId INT NOT NULL,
    CourseId INT NOT NULL,
    FOREIGN KEY (DepartmentId) REFERENCES Departments(Id),
    FOREIGN KEY (CourseId) REFERENCES Courses(Id)
)
GO

-- Trainees Table
CREATE TABLE Trainees (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Image NVARCHAR(255),
    Address NVARCHAR(255) NOT NULL,
    Grade INT NOT NULL,
    DepartmentId INT NOT NULL,
    FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
)
GO

-- CourseResults Table
CREATE TABLE CourseResults (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Degree INT NOT NULL,
    CourseId INT NOT NULL,
    TraineeId INT NOT NULL,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id),
    FOREIGN KEY (TraineeId) REFERENCES Trainees(Id)
)
GO

-- Products Table
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL
)
GO

-- =====================================================
-- Insert Sample Data
-- =====================================================

-- Insert Departments
INSERT INTO Departments (Name, Manager) VALUES
('قسم تكنولوجيا المعلومات', 'أ.د. محمد علي'),
('قسم الهندسة الكهربائية', 'أ.د. فاطمة أحمد'),
('قسم الهندسة الميكانيكية', 'أ.د. علي محمود')
GO

-- Insert Courses
INSERT INTO Courses (Name, Degree, MinDegree, Hours, DepartmentId) VALUES
('Windows Programming', 100, 40, 3, 1),
('Web Development', 100, 40, 3, 1),
('Database Design', 100, 40, 3, 1),
('Electrical Circuits', 100, 40, 3, 2)
GO

-- Insert Instructors
INSERT INTO Instructors (Name, Image, Salary, Address, DepartmentId, CourseId) VALUES
('د. رضوى رادي', 'https://via.placeholder.com/200?text=Dr.Radwa', 5000.00, 'الإسكندرية', 1, 1),
('أ. محمد عبدالله', 'https://via.placeholder.com/200?text=Prof.Mohamed', 4500.00, 'الإسكندرية', 1, 2),
('أ. أمل حسن', 'https://via.placeholder.com/200?text=Prof.Amal', 4500.00, 'الإسكندرية', 1, 3),
('أ. عمر السيد', 'https://via.placeholder.com/200?text=Prof.Omar', 4200.00, 'الإسكندرية', 2, 4)
GO

-- Insert Trainees
INSERT INTO Trainees (Name, Image, Address, Grade, DepartmentId) VALUES
('أحمد محمد', 'https://via.placeholder.com/200?text=Ahmed', 'الإسكندرية', 4, 1),
('فاطمة علي', 'https://via.placeholder.com/200?text=Fatima', 'الإسكندرية', 4, 1),
('محمود سالم', 'https://via.placeholder.com/200?text=Mahmoud', 'الإسكندرية', 4, 1),
('نور هاني', 'https://via.placeholder.com/200?text=Noor', 'الإسكندرية', 4, 2)
GO

-- Insert CourseResults
INSERT INTO CourseResults (Degree, CourseId, TraineeId) VALUES
(85, 1, 1),
(90, 1, 2),
(78, 1, 3),
(88, 4, 4)
GO

-- Insert Products (for Assignment 1)
INSERT INTO Products (Name, Description, Price, Quantity) VALUES
('Laptop Dell', 'High Performance Laptop', 800.00, 10),
('Mouse Wireless', 'Wireless Mouse Logitech', 25.00, 50),
('Keyboard Mechanical', 'RGB Mechanical Keyboard', 120.00, 20),
('Monitor 27 inch', 'HD Monitor 27 inch', 300.00, 15),
('USB Hub', '7 Port USB Hub', 35.00, 30)
GO

-- =====================================================
-- Create Indexes
-- =====================================================

CREATE INDEX IX_Instructors_Name ON Instructors(Name)
GO

CREATE INDEX IX_Trainees_DepartmentId ON Trainees(DepartmentId)
GO

CREATE INDEX IX_Courses_DepartmentId ON Courses(DepartmentId)
GO

CREATE INDEX IX_CourseResults_TraineeId ON CourseResults(TraineeId)
GO

PRINT 'Database created successfully with sample data!'
