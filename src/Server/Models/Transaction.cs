namespace Planner.Server.Models;

public enum TransactionType { Income, Outcome }

public class Transaction
{
    public int Id { get; set; }
    public int MonthRecordId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public TransactionType Type { get; set; }
    public int CategoryId { get; set; }
    public DateOnly Date { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public MonthRecord MonthRecord { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
