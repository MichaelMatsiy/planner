using System.ComponentModel.DataAnnotations;

namespace Planner.Shared.DTOs;

public class TransactionDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public string Type { get; set; } = "Outcome";
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = "#607D8B";
    public DateOnly Date { get; set; }
    public string? Notes { get; set; }
}

public class CreateTransactionRequest
{
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public string Currency { get; set; } = "EUR";

    [Required]
    public string Type { get; set; } = "Outcome";

    public int CategoryId { get; set; }

    public DateOnly Date { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class UpdateTransactionRequest
{
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
    public string? Type { get; set; }
    public int? CategoryId { get; set; }
    public DateOnly? Date { get; set; }
    public string? Notes { get; set; }
    public int? TargetMonthId { get; set; }
}
