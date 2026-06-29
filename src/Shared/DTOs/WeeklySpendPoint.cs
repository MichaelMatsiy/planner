namespace Planner.Shared.DTOs;

public class WeeklySpendPoint
{
    public DateOnly WeekStart { get; set; }
    public string Label { get; set; } = "";
    public decimal TotalEur { get; set; }
}
