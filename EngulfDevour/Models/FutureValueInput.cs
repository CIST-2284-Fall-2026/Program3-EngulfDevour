using System.ComponentModel.DataAnnotations;

namespace EngulfDevour.Models;

public sealed class FutureValueInput
{
    [Range(typeof(decimal), "0", "79228162514264337593543950335",
        ErrorMessage = "Enter a principal of zero or more.")]
    public decimal Principal { get; set; } = 1000m;

    [Range(typeof(decimal), "0", "79228162514264337593543950335",
        ErrorMessage = "Enter an annual interest rate of zero or more.")]
    public decimal AnnualRatePercent { get; set; } = 5m;

    [Range(0, int.MaxValue, ErrorMessage = "Enter zero or more years.")]
    public int Years { get; set; } = 10;

    [Range(1, int.MaxValue, ErrorMessage = "Enter at least one compound per year.")]
    public int CompoundsPerYear { get; set; } = 12;
}
