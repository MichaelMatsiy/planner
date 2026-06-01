using System.ComponentModel.DataAnnotations;

namespace Planner.Shared.DTOs;

public class MonthDto
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
    public decimal TotalIncomeEur { get; set; }
    public decimal TotalOutcomeEur { get; set; }
    public int TransactionCount { get; set; }
}

public class CreateMonthRequest
{
    [Range(2020, 2100)]
    public int Year { get; set; }

    [Range(1, 12)]
    public int Month { get; set; }
}
