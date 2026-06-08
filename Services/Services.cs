using PayrollAPI.DTOs;
using PayrollAPI.Models;
using PayrollAPI.Repositories;

namespace PayrollAPI.Services;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllAsync();
}

public interface IPayrollService
{
    Task<PayrollRunDto> RunPayrollAsync(int month, int year);
    Task<PayrollRunDto?> GetRunAsync(int month, int year);
    Task<PayrollDetailDto?> GetSlipAsync(int runId, int employeeId);
    Task<bool> RunAlreadyExistsAsync(int month, int year);
}

// -------------------------------------------------------

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;

    public EmployeeService(IEmployeeRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        var employees = await _repo.GetAllActiveAsync();
        return employees.Select(ToDto);
    }

    private static EmployeeDto ToDto(Employee e) => new(
        e.EmployeeId,
        e.EmployeeCode,
        e.FullName,
        e.Department,
        e.BasicSalary
    );
}

// -------------------------------------------------------

public class PayrollService : IPayrollService
{
    private readonly IPayrollRepository _repo;

    public PayrollService(IPayrollRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> RunAlreadyExistsAsync(int month, int year)
        => await _repo.RunExistsAsync(month, year);

    public async Task<PayrollRunDto> RunPayrollAsync(int month, int year)
    {
        var run = await _repo.RunPayrollAsync(month, year);
        return ToDto(run);
    }

    public async Task<PayrollRunDto?> GetRunAsync(int month, int year)
    {
        var run = await _repo.GetByMonthYearAsync(month, year);
        return run is null ? null : ToDto(run);
    }

    public async Task<PayrollDetailDto?> GetSlipAsync(int runId, int employeeId)
    {
        var detail = await _repo.GetSlipAsync(runId, employeeId);
        return detail is null ? null : ToDetailDto(detail);
    }

    // Map domain model → DTO. Kept here so controllers stay thin.
    private static PayrollRunDto ToDto(PayrollRun run) => new(
        run.RunId,
        run.Month,
        run.Year,
        run.RunAt,
        run.Details.Select(ToDetailDto).ToList()
    );

    private static PayrollDetailDto ToDetailDto(PayrollDetail d) => new(
        d.EmployeeId,
        d.EmployeeName,
        d.EmployeeCode,
        d.Department,
        d.BasicSalary,
        d.WorkingDays,
        d.DaysPresent,
        d.GrossPay,
        d.PFDeduction,
        d.ProfessionalTax,
        d.NetPay
    );
}
