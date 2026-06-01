using System.ComponentModel.DataAnnotations;

namespace Planner.Shared.DTOs;

public class PaymentTemplateDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public int Order { get; set; }
}

public class CreatePaymentTemplateRequest
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public string Currency { get; set; } = "EUR";
}

public class UpdatePaymentTemplateRequest
{
    public string? Name { get; set; }
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
    public int? Order { get; set; }
}
