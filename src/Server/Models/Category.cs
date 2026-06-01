namespace Planner.Server.Models;

public enum CategoryType { Income, Outcome }

public class Category
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public CategoryType Type { get; set; }
    public string Color { get; set; } = "#607D8B";
    public bool IsDefault { get; set; }

    public AppUser? User { get; set; }
    public List<Transaction> Transactions { get; set; } = [];
}
