-- =============================================
-- Seed Data
-- 5 employees across 2 departments
-- Attendance for current month
-- =============================================

USE PayrollDB;
GO

-- Departments
INSERT INTO Departments (Name) VALUES
    ('Engineering'),
    ('Human Resources');

-- Employees
INSERT INTO Employees (EmployeeCode, FullName, DepartmentId, BasicSalary, JoinedOn) VALUES
    ('EMP001', 'Ravi Sharma',       1,  30000.00, '2021-03-15'),
    ('EMP002', 'Priya Mehta',       1,  45000.00, '2020-07-01'),
    ('EMP003', 'Arjun Verma',       1,  38000.00, '2022-01-10'),
    ('EMP004', 'Sunita Rao',        2,  32000.00, '2019-11-20'),
    ('EMP005', 'Kabir Singh',       2,  27500.00, '2023-06-05');

-- Attendance for June 2025
-- Working days this month: 26
DECLARE @Month TINYINT  = 6;
DECLARE @Year  SMALLINT = 2025;

INSERT INTO AttendanceRecords (EmployeeId, Month, Year, WorkingDays, DaysPresent) VALUES
    (1, @Month, @Year, 26, 24),   -- Ravi: 2 days off
    (2, @Month, @Year, 26, 26),   -- Priya: full attendance
    (3, @Month, @Year, 26, 20),   -- Arjun: few absences
    (4, @Month, @Year, 26, 26),   -- Sunita: full attendance
    (5, @Month, @Year, 26,  0);   -- Kabir: on leave entire month (edge case test)

GO
