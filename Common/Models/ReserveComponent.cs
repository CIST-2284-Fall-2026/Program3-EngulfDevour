namespace Common.Models;

public sealed class ReserveComponent
{
    public string Name { get; set; } = "";
    public int UsefulLife { get; set; } = 10;
    public decimal ReplacementCost { get; set; }
}
