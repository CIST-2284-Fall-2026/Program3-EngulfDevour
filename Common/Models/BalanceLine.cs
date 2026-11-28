namespace Common.Models;

public sealed class BalanceLine
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Amount { get; set; }
}
