namespace Common;

public static class FutureValueCalculator
{
    public static decimal Calculate(decimal principal, decimal annualRatePercent, int years, int compoundsPerYear)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(principal);
        ArgumentOutOfRangeException.ThrowIfNegative(annualRatePercent);
        ArgumentOutOfRangeException.ThrowIfNegative(years);
        ArgumentOutOfRangeException.ThrowIfLessThan(compoundsPerYear, 1);

        if (principal == 0 || annualRatePercent == 0 || years == 0)
        {
            return principal;
        }

        decimal factor = 1m + annualRatePercent / 100m / compoundsPerYear;
        long periods = (long)compoundsPerYear * years;
        decimal amount = principal;

        // Multiply by the powers selected by the bits of the period count.
        while (periods > 0)
        {
            if ((periods & 1) != 0)
            {
                amount *= factor;
            }

            periods >>= 1;
            if (periods > 0)
            {
                factor *= factor;
            }
        }

        return amount;
    }
}
