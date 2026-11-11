using Common;

namespace Tests;

[TestClass]
public sealed class FutureValueCalculatorTests
{
    [TestMethod]
    public void AnnualCompoundingForTwoYears()
    {
        var actual = FutureValueCalculator.Calculate(1000m, 5m, 2, 1);

        Assert.AreEqual(1102.50m, actual);
    }

    [TestMethod]
    public void MonthlyCompoundingForTenYears()
    {
        var actual = FutureValueCalculator.Calculate(5000m, 4.5m, 10, 12);

        Assert.AreEqual(7834.96m, decimal.Round(actual, 2, MidpointRounding.AwayFromZero));
    }

    [TestMethod]
    public void ZeroCompoundsPerYearIsRejected()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => FutureValueCalculator.Calculate(1000m, 5m, 1, 0));
    }

    [TestMethod]
    public void ZeroYearsReturnsOriginalPrincipal()
    {
        Assert.AreEqual(1000m, FutureValueCalculator.Calculate(1000m, 5m, 0, 12));
    }
}
