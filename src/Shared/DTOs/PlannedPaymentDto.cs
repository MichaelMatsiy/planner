using System.ComponentModel.DataAnnotations;

namespace Planner.Shared.DTOs;

public class PlannedPaymentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public bool IsPaid { get; set; }
    public int Order { get; set; }
}

public class CreatePlannedPaymentRequest
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public string Currency { get; set; } = "EUR";
}

public class UpdatePlannedPaymentRequest
{
    public string? Name { get; set; }
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
    public bool? IsPaid { get; set; }
}
