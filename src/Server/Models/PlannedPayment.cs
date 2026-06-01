namespace Planner.Server.Models;

public class PlannedPayment
{
    public int Id { get; set; }
    public int MonthRecordId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public bool IsPaid { get; set; }
    public int Order { get; set; }

    public MonthRecord MonthRecord { get; set; } = null!;
}
