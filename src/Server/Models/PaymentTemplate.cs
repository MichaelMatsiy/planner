namespace Planner.Server.Models;

public class PaymentTemplate
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public int Order { get; set; }

    public AppUser User { get; set; } = null!;
}
