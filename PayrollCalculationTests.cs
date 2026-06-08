// PayrollCalculationTests.cs
// xUnit tests — pure calculation logic, no DB needed

using Xunit;

namespace PayrollAPI.Tests;

// Extracted pure function — copy this into a static class in your service layer
// or test the service directly via an in-memory setup.
public static class PayrollCalculator
{
    public const decimal PF_RATE        = 0.12m;
    public const decimal PROFESSIONAL_TAX = 200m;

    public static decimal GrossPay(decimal basicSalary, int workingDays, int daysPresent)
    {
        if (workingDays <= 0)
            throw new ArgumentException("Working days must be positive.", nameof(workingDays));
        if (daysPresent < 0)
            throw new ArgumentException("Days present cannot be negative.", nameof(daysPresent));
        if (daysPresent > workingDays)
            throw new ArgumentException("Days present cannot exceed working days.");

        return Math.Round((basicSalary / workingDays) * daysPresent, 2);
    }

    public static decimal PFDeduction(decimal basicSalary)
        => Math.Round(basicSalary * PF_RATE, 2);

    public static decimal NetPay(decimal grossPay, decimal pf, decimal profTax)
        => Math.Round(grossPay - pf - profTax, 2);
}

// -------------------------------------------------------

public class PayrollCalculationTests
{
    // Example from the brief: Ravi Sharma
    [Fact]
    public void GrossPay_RaviSharma_ShouldBe27692()
    {
        var gross = PayrollCalculator.GrossPay(30000m, 26, 24);
        Assert.Equal(27692.31m, gross);  // 30000/26*24 = 27692.307... → 27692.31
    }

    [Fact]
    public void PFDeduction_ShouldBe12PercentOfBasic()
    {
        var pf = PayrollCalculator.PFDeduction(30000m);
        Assert.Equal(3600m, pf);
    }

    [Fact]
    public void NetPay_RaviSharma_ShouldBeCorrect()
    {
        var gross  = PayrollCalculator.GrossPay(30000m, 26, 24);
        var pf     = PayrollCalculator.PFDeduction(30000m);
        var netPay = PayrollCalculator.NetPay(gross, pf, 200m);

        // 27692.31 - 3600 - 200 = 23892.31
        Assert.Equal(23892.31m, netPay);
    }

    // Edge case: employee on full leave (0 days present)
    [Fact]
    public void GrossPay_ZeroDaysPresent_ShouldBeZero()
    {
        var gross = PayrollCalculator.GrossPay(30000m, 26, 0);
        Assert.Equal(0m, gross);
    }

    // Edge case: full attendance
    [Fact]
    public void GrossPay_FullAttendance_ShouldEqualBasicSalary()
    {
        var gross = PayrollCalculator.GrossPay(30000m, 26, 26);
        Assert.Equal(30000m, gross);
    }

    // Guard: days present more than working days should throw
    [Fact]
    public void GrossPay_DaysPresentExceedsWorkingDays_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            PayrollCalculator.GrossPay(30000m, 26, 27));
    }

    // Guard: zero working days
    [Fact]
    public void GrossPay_ZeroWorkingDays_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            PayrollCalculator.GrossPay(30000m, 0, 0));
    }

    // NetPay can technically go negative if gross is very low
    // (won't happen with the current rules but worth knowing)
    [Fact]
    public void NetPay_WithZeroGross_ShouldBeNegative()
    {
        var netPay = PayrollCalculator.NetPay(0m, 0m, 200m);
        Assert.Equal(-200m, netPay);
    }
}
