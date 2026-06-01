namespace Planner.Server.Models;

public class MonthTask
{
    public int Id { get; set; }
    public int MonthRecordId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int Order { get; set; }

    public MonthRecord MonthRecord { get; set; } = null!;
}
