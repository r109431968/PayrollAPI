using Dapper;
using Microsoft.Data.SqlClient;
using PayrollAPI.Models;

namespace PayrollAPI.Repositories;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllActiveAsync();
}

public interface IPayrollRepository
{
    Task<PayrollRun?> GetByMonthYearAsync(int month, int year);
    Task<PayrollDetail?> GetSlipAsync(int runId, int employeeId);
    Task<PayrollRun> RunPayrollAsync(int month, int year);
    Task<bool> RunExistsAsync(int month, int year);
}

// -------------------------------------------------------

public class EmployeeRepository : IEmployeeRepository
{
    private readonly string _connStr;

    public EmployeeRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing.");
    }

    public async Task<IEnumerable<Employee>> GetAllActiveAsync()
    {
        const string sql = @"
            SELECT
                e.EmployeeId,
                e.EmployeeCode,
                e.FullName,
                d.Name      AS Department,
                e.BasicSalary,
                e.JoinedOn
            FROM Employees e
            INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
            WHERE e.IsActive = 1
            ORDER BY e.FullName";

        using var conn = new SqlConnection(_connStr);
        return await conn.QueryAsync<Employee>(sql);
    }
}

// -------------------------------------------------------

public class PayrollRepository : IPayrollRepository
{
    private readonly string _connStr;

    public PayrollRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing.");
    }

    public async Task<bool> RunExistsAsync(int month, int year)
    {
        const string sql = "SELECT COUNT(1) FROM PayrollRuns WHERE Month = @Month AND Year = @Year";
        using var conn = new SqlConnection(_connStr);
        var count = await conn.ExecuteScalarAsync<int>(sql, new { Month = month, Year = year });
        return count > 0;
    }

    public async Task<PayrollRun?> GetByMonthYearAsync(int month, int year)
    {
        const string sql = @"
            SELECT
                pr.RunId, pr.Month, pr.Year, pr.RunAt,
                pd.DetailId, pd.RunId, pd.EmployeeId,
                e.FullName  AS EmployeeName,
                e.EmployeeCode,
                d.Name      AS Department,
                pd.BasicSalary, pd.WorkingDays, pd.DaysPresent,
                pd.GrossPay, pd.PFDeduction, pd.ProfessionalTax, pd.NetPay
            FROM PayrollRuns pr
            INNER JOIN PayrollDetails pd ON pd.RunId = pr.RunId
            INNER JOIN Employees e       ON e.EmployeeId = pd.EmployeeId
            INNER JOIN Departments d     ON d.DepartmentId = e.DepartmentId
            WHERE pr.Month = @Month AND pr.Year = @Year
            ORDER BY e.FullName";

        using var conn = new SqlConnection(_connStr);

        PayrollRun? run = null;

        // Multi-row query that maps into one PayrollRun + its detail list
        await conn.QueryAsync<PayrollRun, PayrollDetail, PayrollRun>(
            sql,
            (header, detail) =>
            {
                if (run == null)
                {
                    run = header;
                    run.Details = new List<PayrollDetail>();
                }
                run.Details.Add(detail);
                return run;
            },
            new { Month = month, Year = year },
            splitOn: "DetailId"
        );

        return run;
    }

    public async Task<PayrollDetail?> GetSlipAsync(int runId, int employeeId)
    {
        const string sql = @"
            SELECT
                pd.DetailId, pd.RunId, pd.EmployeeId,
                e.FullName  AS EmployeeName,
                e.EmployeeCode,
                d.Name      AS Department,
                pd.BasicSalary, pd.WorkingDays, pd.DaysPresent,
                pd.GrossPay, pd.PFDeduction, pd.ProfessionalTax, pd.NetPay
            FROM PayrollDetails pd
            INNER JOIN Employees e   ON e.EmployeeId = pd.EmployeeId
            INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
            WHERE pd.RunId = @RunId AND pd.EmployeeId = @EmployeeId";

        using var conn = new SqlConnection(_connStr);
        return await conn.QueryFirstOrDefaultAsync<PayrollDetail>(sql, new { RunId = runId, EmployeeId = employeeId });
    }

    public async Task<PayrollRun> RunPayrollAsync(int month, int year)
    {
        const string sql = "EXEC usp_RunPayroll @Month, @Year";

        using var conn = new SqlConnection(_connStr);

        // SP returns a flat resultset; we reconstruct the run + details from it
        PayrollRun? run = null;

        var rows = await conn.QueryAsync<dynamic>(sql, new { Month = month, Year = year });

        foreach (var row in rows)
        {
            if (run == null)
            {
                run = new PayrollRun
                {
                    RunId = (int)row.RunId,
                    Month = (int)row.Month,
                    Year  = (int)row.Year,
                    RunAt = (DateTime)row.RunAt,
                    Details = new List<PayrollDetail>()
                };
            }

            run.Details.Add(new PayrollDetail
            {
                DetailId        = (int)row.DetailId,
                RunId           = (int)row.RunId,
                EmployeeId      = (int)row.EmployeeId,
                EmployeeName    = (string)row.EmployeeName,
                EmployeeCode    = (string)row.EmployeeCode,
                Department      = (string)row.Department,
                BasicSalary     = (decimal)row.BasicSalary,
                WorkingDays     = (int)row.WorkingDays,
                DaysPresent     = (int)row.DaysPresent,
                GrossPay        = (decimal)row.GrossPay,
                PFDeduction     = (decimal)row.PFDeduction,
                ProfessionalTax = (decimal)row.ProfessionalTax,
                NetPay          = (decimal)row.NetPay
            });
        }

        return run!;
    }
}
