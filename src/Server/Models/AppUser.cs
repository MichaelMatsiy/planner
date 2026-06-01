namespace Planner.Server.Models;

public class AppUser
{
    public int Id { get; set; }
    public string GoogleId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<MonthRecord> MonthRecords { get; set; } = [];
    public List<PaymentTemplate> PaymentTemplates { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
}
