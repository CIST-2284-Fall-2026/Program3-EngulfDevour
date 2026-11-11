using Common.Models;

namespace Common.Services;

public static class ReserveStudyService
{
    public const int HorizonYears = 30;

    public static ReserveProjection Calculate(IEnumerable<ReserveComponent> inventory, int units)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(units, 1);
        var annual = new decimal[HorizonYears];

        foreach (var component in inventory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(component.Name);
            ArgumentOutOfRangeException.ThrowIfLessThan(component.UsefulLife, 1);
            ArgumentOutOfRangeException.ThrowIfNegative(component.ReplacementCost);

            for (int year = component.UsefulLife; year <= HorizonYears; year += component.UsefulLife)
            {
                annual[year - 1] += component.ReplacementCost;
            }
        }

        var total = annual.Sum();
        return new ReserveProjection(Array.AsReadOnly(annual), total, total / (HorizonYears * 12) / units);
    }
}

public sealed record ReserveProjection(IReadOnlyList<decimal> AnnualExpenditures, decimal Total, decimal MonthlyFeePerUnit);
