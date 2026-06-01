namespace Planner.Server.Models;

public class ImportantDate
{
    public int Id { get; set; }
    public int MonthRecordId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public bool IsCompleted { get; set; }

    public MonthRecord MonthRecord { get; set; } = null!;
}
