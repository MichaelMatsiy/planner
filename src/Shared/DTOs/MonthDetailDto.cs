namespace Planner.Shared.DTOs;

public class MonthDetailDto
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
    public List<PlannedPaymentDto> PlannedPayments { get; set; } = [];
    public List<ImportantDateDto> ImportantDates { get; set; } = [];
    public List<MonthTaskDto> Tasks { get; set; } = [];
    public List<TransactionDto> Transactions { get; set; } = [];
}
