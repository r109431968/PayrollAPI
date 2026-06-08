-- =============================================
-- usp_RunPayroll
-- Calculates and saves payroll for a given month/year.
-- Returns inserted rows so the API can echo back the summary.
--
-- Errors:
--   50001 = Payroll already finalized for this period
--   50002 = No attendance data found
-- =============================================

USE PayrollDB;
GO

CREATE OR ALTER PROCEDURE usp_RunPayroll
    @Month  TINYINT,
    @Year   SMALLINT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;  -- auto-rollback on any error

    -- Block duplicate runs
    IF EXISTS (
        SELECT 1 FROM PayrollRuns
        WHERE Month = @Month AND Year = @Year
    )
    BEGIN
        RAISERROR('Payroll for this month/year already exists.', 16, 1, 50001);
        RETURN;
    END

    -- Make sure there's actually attendance data to work with
    IF NOT EXISTS (
        SELECT 1 FROM AttendanceRecords
        WHERE Month = @Month AND Year = @Year
    )
    BEGIN
        RAISERROR('No attendance records found for the given period.', 16, 1, 50002);
        RETURN;
    END

    BEGIN TRANSACTION;

    -- Create the run header
    INSERT INTO PayrollRuns (Month, Year, IsFinalized)
    VALUES (@Month, @Year, 1);

    DECLARE @RunId INT = SCOPE_IDENTITY();

    -- Calculate and insert all employee records in one shot
    -- GrossPay = (BasicSalary / WorkingDays) * DaysPresent
    -- PF       = 12% of BasicSalary (not gross — as per spec)
    -- ProfTax  = flat 200
    -- NetPay   = GrossPay - PF - ProfTax
    INSERT INTO PayrollDetails (
        RunId, EmployeeId, BasicSalary, WorkingDays, DaysPresent,
        GrossPay, PFDeduction, ProfessionalTax, NetPay
    )
    SELECT
        @RunId,
        e.EmployeeId,
        e.BasicSalary,
        a.WorkingDays,
        a.DaysPresent,
        -- Round to 2 decimal places to avoid floating surprises
        ROUND((e.BasicSalary / CAST(a.WorkingDays AS DECIMAL(10,2))) * a.DaysPresent, 2),
        ROUND(e.BasicSalary * 0.12, 2),
        200.00,
        ROUND(
            (e.BasicSalary / CAST(a.WorkingDays AS DECIMAL(10,2))) * a.DaysPresent
            - (e.BasicSalary * 0.12)
            - 200.00,
        2)
    FROM Employees e
    INNER JOIN AttendanceRecords a
        ON  a.EmployeeId = e.EmployeeId
        AND a.Month      = @Month
        AND a.Year       = @Year
    WHERE e.IsActive = 1;

    COMMIT TRANSACTION;

    -- Return the full run details back to the caller
    SELECT
        pr.RunId,
        pr.Month,
        pr.Year,
        pr.RunAt,
        pd.DetailId,
        pd.EmployeeId,
        e.FullName          AS EmployeeName,
        e.EmployeeCode,
        d.Name              AS Department,
        pd.BasicSalary,
        pd.WorkingDays,
        pd.DaysPresent,
        pd.GrossPay,
        pd.PFDeduction,
        pd.ProfessionalTax,
        pd.NetPay
    FROM PayrollRuns pr
    INNER JOIN PayrollDetails pd ON pd.RunId = pr.RunId
    INNER JOIN Employees e       ON e.EmployeeId = pd.EmployeeId
    INNER JOIN Departments d     ON d.DepartmentId = e.DepartmentId
    WHERE pr.RunId = @RunId
    ORDER BY e.FullName;

END
GO
