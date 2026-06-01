namespace Planner.Server.Models;

public class MonthRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AppUser User { get; set; } = null!;
    public List<PlannedPayment> PlannedPayments { get; set; } = [];
    public List<ImportantDate> ImportantDates { get; set; } = [];
    public List<MonthTask> Tasks { get; set; } = [];
    public List<Transaction> Transactions { get; set; } = [];
}
