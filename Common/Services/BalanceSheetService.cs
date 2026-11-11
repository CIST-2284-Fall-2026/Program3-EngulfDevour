using Common.Models;

namespace Common.Services;

public static class BalanceSheetService
{
    public static BalanceTotals Calculate(IEnumerable<BalanceLine> assets, IEnumerable<BalanceLine> liabilities)
    {
        var assetTotal = assets.Sum(line => line.Amount);
        var liabilityTotal = liabilities.Sum(line => line.Amount);
        return new BalanceTotals(assetTotal, liabilityTotal, assetTotal - liabilityTotal);
    }
}

public sealed record BalanceTotals(decimal Assets, decimal Liabilities, decimal Equity);
