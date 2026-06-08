namespace PayrollAPI.Models;

public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public DateOnly JoinedOn { get; set; }
}

public class PayrollRun
{
    public int RunId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public DateTime RunAt { get; set; }
    public List<PayrollDetail> Details { get; set; } = new();
}

public class PayrollDetail
{
    public int DetailId { get; set; }
    public int RunId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public int WorkingDays { get; set; }
    public int DaysPresent { get; set; }
    public decimal GrossPay { get; set; }
    public decimal PFDeduction { get; set; }
    public decimal ProfessionalTax { get; set; }
    public decimal NetPay { get; set; }
}
