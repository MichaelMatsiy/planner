using Microsoft.EntityFrameworkCore;
using Planner.Server.Models;

namespace Planner.Server.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<MonthRecord> MonthRecords => Set<MonthRecord>();
    public DbSet<PlannedPayment> PlannedPayments => Set<PlannedPayment>();
    public DbSet<PaymentTemplate> PaymentTemplates => Set<PaymentTemplate>();
    public DbSet<ImportantDate> ImportantDates => Set<ImportantDate>();
    public DbSet<MonthTask> MonthTasks => Set<MonthTask>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>()
            .Property(t => t.Type)
            .HasConversion<string>();

        modelBuilder.Entity<Category>()
            .Property(c => c.Type)
            .HasConversion<string>();

        modelBuilder.Entity<MonthRecord>()
            .HasIndex(m => new { m.UserId, m.Year, m.Month })
            .IsUnique();

        SeedDefaultCategories(modelBuilder);
    }

    private static void SeedDefaultCategories(ModelBuilder modelBuilder)
    {
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Food", Type = CategoryType.Outcome, Color = "#4CAF50", IsDefault = true },
            new() { Id = 2, Name = "Fuel", Type = CategoryType.Outcome, Color = "#FF9800", IsDefault = true },
            new() { Id = 3, Name = "Cafe", Type = CategoryType.Outcome, Color = "#795548", IsDefault = true },
            new() { Id = 4, Name = "Subscriptions", Type = CategoryType.Outcome, Color = "#9C27B0", IsDefault = true },
            new() { Id = 5, Name = "Rent", Type = CategoryType.Outcome, Color = "#F44336", IsDefault = true },
            new() { Id = 6, Name = "Utilities", Type = CategoryType.Outcome, Color = "#2196F3", IsDefault = true },
            new() { Id = 7, Name = "Health", Type = CategoryType.Outcome, Color = "#E91E63", IsDefault = true },
            new() { Id = 8, Name = "Transport", Type = CategoryType.Outcome, Color = "#00BCD4", IsDefault = true },
            new() { Id = 9, Name = "Entertainment", Type = CategoryType.Outcome, Color = "#FF5722", IsDefault = true },
            new() { Id = 10, Name = "Other", Type = CategoryType.Outcome, Color = "#607D8B", IsDefault = true },
            new() { Id = 14, Name = "Travelling", Type = CategoryType.Outcome, Color = "#009688", IsDefault = true },
            new() { Id = 15, Name = "Cloth", Type = CategoryType.Outcome, Color = "#F06292", IsDefault = true },
            new() { Id = 16, Name = "Gifts", Type = CategoryType.Outcome, Color = "#FF9800", IsDefault = true },
            new() { Id = 17, Name = "Smoking", Type = CategoryType.Outcome, Color = "#78909C", IsDefault = true },
            new() { Id = 11, Name = "Salary", Type = CategoryType.Income, Color = "#4CAF50", IsDefault = true },
            new() { Id = 12, Name = "Freelance", Type = CategoryType.Income, Color = "#8BC34A", IsDefault = true },
            new() { Id = 13, Name = "Other Income", Type = CategoryType.Income, Color = "#CDDC39", IsDefault = true },
        };

        modelBuilder.Entity<Category>().HasData(categories);
    }
}
