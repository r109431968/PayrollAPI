-- =============================================
-- Payroll Module - Schema
-- Created for HR system migration from Excel
-- =============================================

CREATE DATABASE PayrollDB;
GO

USE PayrollDB;
GO

-- Departments table
CREATE TABLE Departments (
    DepartmentId    INT             IDENTITY(1,1)   PRIMARY KEY,
    Name            NVARCHAR(100)   NOT NULL,
    CreatedAt       DATETIME2       NOT NULL DEFAULT GETDATE()
);

-- Employees table
-- BasicSalary stored as DECIMAL(10,2) — we dont want float rounding issues
CREATE TABLE Employees (
    EmployeeId      INT             IDENTITY(1,1)   PRIMARY KEY,
    EmployeeCode    NVARCHAR(20)    NOT NULL UNIQUE,   -- e.g. EMP001
    FullName        NVARCHAR(150)   NOT NULL,
    DepartmentId    INT             NOT NULL,
    BasicSalary     DECIMAL(10,2)   NOT NULL CHECK (BasicSalary > 0),
    IsActive        BIT             NOT NULL DEFAULT 1,
    JoinedOn        DATE            NOT NULL,

    CONSTRAINT FK_Employees_Department
        FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId)
);

-- Monthly attendance per employee
-- WorkingDays = office working days that month (could differ by location)
-- DaysPresent = actual days employee was present
CREATE TABLE AttendanceRecords (
    AttendanceId    INT             IDENTITY(1,1)   PRIMARY KEY,
    EmployeeId      INT             NOT NULL,
    Month           TINYINT         NOT NULL CHECK (Month BETWEEN 1 AND 12),
    Year            SMALLINT        NOT NULL CHECK (Year >= 2000),
    WorkingDays     TINYINT         NOT NULL CHECK (WorkingDays > 0),
    DaysPresent     TINYINT         NOT NULL CHECK (DaysPresent >= 0),

    -- Can't be present more days than working days
    CONSTRAINT CHK_Attendance_DaysValid
        CHECK (DaysPresent <= WorkingDays),

    -- One record per employee per month
    CONSTRAINT UQ_Attendance_EmpMonth
        UNIQUE (EmployeeId, Month, Year),

    CONSTRAINT FK_Attendance_Employee
        FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

-- A PayrollRun is one batch run for a given month/year
-- Once finalized = 1, nobody touches it
CREATE TABLE PayrollRuns (
    RunId           INT             IDENTITY(1,1)   PRIMARY KEY,
    Month           TINYINT         NOT NULL CHECK (Month BETWEEN 1 AND 12),
    Year            SMALLINT        NOT NULL,
    RunAt           DATETIME2       NOT NULL DEFAULT GETDATE(),
    IsFinalized     BIT             NOT NULL DEFAULT 1,

    -- Only one payroll run allowed per month
    CONSTRAINT UQ_PayrollRun_MonthYear
        UNIQUE (Month, Year)
);

-- Individual employee payslip records, linked to a run
CREATE TABLE PayrollDetails (
    DetailId            INT             IDENTITY(1,1)   PRIMARY KEY,
    RunId               INT             NOT NULL,
    EmployeeId          INT             NOT NULL,
    BasicSalary         DECIMAL(10,2)   NOT NULL,
    WorkingDays         TINYINT         NOT NULL,
    DaysPresent         TINYINT         NOT NULL,
    GrossPay            DECIMAL(10,2)   NOT NULL,
    PFDeduction         DECIMAL(10,2)   NOT NULL,
    ProfessionalTax     DECIMAL(10,2)   NOT NULL,
    NetPay              DECIMAL(10,2)   NOT NULL,

    CONSTRAINT FK_PayrollDetails_Run
        FOREIGN KEY (RunId) REFERENCES PayrollRuns(RunId),

    CONSTRAINT FK_PayrollDetails_Employee
        FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),

    -- One record per employee per run
    CONSTRAINT UQ_PayrollDetail_RunEmployee
        UNIQUE (RunId, EmployeeId)
);

-- Index to speed up slip lookups
CREATE NONCLUSTERED INDEX IX_PayrollDetails_RunEmployee
    ON PayrollDetails(RunId, EmployeeId);

CREATE NONCLUSTERED INDEX IX_Attendance_EmpMonth
    ON AttendanceRecords(EmployeeId, Month, Year);

GO
