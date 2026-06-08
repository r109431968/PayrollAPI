using Microsoft.AspNetCore.Mvc;
using PayrollAPI.DTOs;
using PayrollAPI.Services;

namespace PayrollAPI.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _svc;

    public EmployeesController(IEmployeeService svc)
    {
        _svc = svc;
    }

    // GET /api/employees
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _svc.GetAllAsync();
        return Ok(employees);
    }
}

// -------------------------------------------------------

[ApiController]
[Route("api/payroll")]
public class PayrollController : ControllerBase
{
    private readonly IPayrollService _svc;
    private readonly ILogger<PayrollController> _logger;

    public PayrollController(IPayrollService svc, ILogger<PayrollController> logger)
    {
        _svc    = svc;
        _logger = logger;
    }

    // POST /api/payroll/run
    // Body: { "month": 6, "year": 2025 }
    [HttpPost("run")]
    public async Task<IActionResult> RunPayroll([FromBody] RunPayrollRequest req)
    {
        if (req.Month < 1 || req.Month > 12)
            return BadRequest(new { error = "Month must be between 1 and 12." });

        if (req.Year < 2000)
            return BadRequest(new { error = "Year looks off. Please check." });

        // Bonus: 409 if already run
        if (await _svc.RunAlreadyExistsAsync(req.Month, req.Year))
            return Conflict(new { error = $"Payroll for {req.Month}/{req.Year} has already been finalized." });

        try
        {
            var result = await _svc.RunPayrollAsync(req.Month, req.Year);
            return StatusCode(201, result);
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Message.Contains("No attendance records"))
        {
            return UnprocessableEntity(new { error = $"No attendance data found for {req.Month}/{req.Year}. Please upload attendance first." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll run failed for {Month}/{Year}", req.Month, req.Year);
            return StatusCode(500, new { error = "Payroll run failed. Check server logs." });
        }
    }

    // GET /api/payroll/{month}/{year}
    [HttpGet("{month:int}/{year:int}")]
    public async Task<IActionResult> GetRun(int month, int year)
    {
        var run = await _svc.GetRunAsync(month, year);
        if (run is null)
            return NotFound(new { error = $"No payroll run found for {month}/{year}." });

        return Ok(run);
    }

    // GET /api/payroll/{runId}/slip/{employeeId}
    [HttpGet("{runId:int}/slip/{employeeId:int}")]
    public async Task<IActionResult> GetSlip(int runId, int employeeId)
    {
        var slip = await _svc.GetSlipAsync(runId, employeeId);
        if (slip is null)
            return NotFound(new { error = "Payslip not found." });

        return Ok(slip);
    }
}
