using Common.Models;
using Common.Services;

namespace Tests;

[TestClass]
public sealed class ReserveStudyServiceTests
{
    [TestMethod]
    public void ReplacementsOccurAtMultiplesOfUsefulLife()
    {
        var result = ReserveStudyService.Calculate(
            [new ReserveComponent { Name = "Roof", UsefulLife = 10, ReplacementCost = 900m }], 1);

        Assert.AreEqual(30, result.AnnualExpenditures.Count);
        var replacementYears = Enumerable.Range(1, 30)
            .Where(year => result.AnnualExpenditures[year - 1] != 0).ToArray();
        CollectionAssert.AreEqual(new[] { 10, 20, 30 }, replacementYears);
        Assert.AreEqual(900m, result.AnnualExpenditures[29]);
    }

    [TestMethod]
    public void TotalsIncludeOverlappingReplacementsAndExcludeLifeBeyondHorizon()
    {
        var result = ReserveStudyService.Calculate(
            [
                new() { Name = "Roof", UsefulLife = 10, ReplacementCost = 900m },
                new() { Name = "Gate", UsefulLife = 15, ReplacementCost = 600m },
                new() { Name = "Foundation", UsefulLife = 31, ReplacementCost = 5000m }
            ], 5);

        Assert.AreEqual(1500m, result.AnnualExpenditures[29]);
        Assert.AreEqual(3900m, result.Total);
    }

    [TestMethod]
    public void MonthlyFeeDividesTotalByMonthsAndUnits()
    {
        var result = ReserveStudyService.Calculate(
            [new ReserveComponent { Name = "Roof", UsefulLife = 10, ReplacementCost = 1200m }], 5);

        Assert.AreEqual(2m, result.MonthlyFeePerUnit);
    }
}
