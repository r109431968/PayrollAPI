namespace PayrollAPI.DTOs;

public record RunPayrollRequest(int Month, int Year);

// What we send back on GET /api/employees
public record EmployeeDto(
    int EmployeeId,
    string EmployeeCode,
    string FullName,
    string Department,
    decimal BasicSalary
);

// Per-employee row in payroll results
public record PayrollDetailDto(
    int EmployeeId,
    string EmployeeName,
    string EmployeeCode,
    string Department,
    decimal BasicSalary,
    int WorkingDays,
    int DaysPresent,
    decimal GrossPay,
    decimal PFDeduction,
    decimal ProfessionalTax,
    decimal NetPay
);

// Full run summary
public record PayrollRunDto(
    int RunId,
    int Month,
    int Year,
    DateTime RunAt,
    List<PayrollDetailDto> Details
);
