using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Models;
using Planner.Server.Services;
using Planner.Shared.DTOs;

namespace Planner.Server.Endpoints;

public static class MonthEndpoints
{
    public static void MapMonthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/months").RequireAuthorization();

        group.MapGet("/", async (HttpContext ctx, AppDbContext db, ExchangeRateService fx) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var rates = await fx.GetRatesAsync();

            var raw = await db.MonthRecords
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.Year).ThenByDescending(m => m.Month)
                .Select(m => new
                {
                    m.Id, m.Year, m.Month,
                    TransactionCount = m.Transactions.Count,
                    IncomeEur  = m.Transactions.Where(t => t.Type == TransactionType.Income  && t.Currency == "EUR").Sum(t => (decimal?)t.Amount) ?? 0m,
                    OutcomeEur = m.Transactions.Where(t => t.Type == TransactionType.Outcome && t.Currency == "EUR").Sum(t => (decimal?)t.Amount) ?? 0m,
                    IncomePln  = m.Transactions.Where(t => t.Type == TransactionType.Income  && t.Currency == "PLN").Sum(t => (decimal?)t.Amount) ?? 0m,
                    OutcomePln = m.Transactions.Where(t => t.Type == TransactionType.Outcome && t.Currency == "PLN").Sum(t => (decimal?)t.Amount) ?? 0m,
                    IncomeUah  = m.Transactions.Where(t => t.Type == TransactionType.Income  && t.Currency == "UAH").Sum(t => (decimal?)t.Amount) ?? 0m,
                    OutcomeUah = m.Transactions.Where(t => t.Type == TransactionType.Outcome && t.Currency == "UAH").Sum(t => (decimal?)t.Amount) ?? 0m,
                })
                .ToListAsync();

            decimal plnRate = rates.PLN > 0 ? rates.PLN : 4.25m;
            decimal uahRate = rates.UAH > 0 ? rates.UAH : 44m;

            var months = raw.Select(m => new MonthDto
            {
                Id = m.Id, Year = m.Year, Month = m.Month,
                TransactionCount = m.TransactionCount,
                TotalIncomeEur  = m.IncomeEur  + m.IncomePln  / plnRate + m.IncomeUah  / uahRate,
                TotalOutcomeEur = m.OutcomeEur + m.OutcomePln / plnRate + m.OutcomeUah / uahRate,
            }).ToList();

            return Results.Ok(months);
        });

        group.MapPost("/", async (HttpContext ctx, AppDbContext db, CreateMonthRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var exists = await db.MonthRecords.AnyAsync(m => m.UserId == userId && m.Year == req.Year && m.Month == req.Month);
            if (exists) return Results.Conflict("Month record already exists.");

            var month = new MonthRecord { UserId = userId.Value, Year = req.Year, Month = req.Month };
            db.MonthRecords.Add(month);
            await db.SaveChangesAsync();

            // Auto-populate from templates
            var templates = await db.PaymentTemplates
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.Order)
                .ToListAsync();

            for (int i = 0; i < templates.Count; i++)
            {
                db.PlannedPayments.Add(new PlannedPayment
                {
                    MonthRecordId = month.Id,
                    Name = templates[i].Name,
                    Amount = templates[i].Amount,
                    Currency = templates[i].Currency,
                    Order = i
                });
            }
            await db.SaveChangesAsync();

            return Results.Created($"/api/months/{month.Id}", new MonthDto { Id = month.Id, Year = month.Year, Month = month.Month });
        });

        group.MapGet("/{id:int}", async (int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var month = await db.MonthRecords
                .Include(m => m.PlannedPayments)
                .Include(m => m.ImportantDates)
                .Include(m => m.Tasks)
                .Include(m => m.Transactions).ThenInclude(t => t.Category)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (month is null) return Results.NotFound();

            return Results.Ok(MapToDetailDto(month));
        });

        group.MapDelete("/{id:int}", async (int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var month = await db.MonthRecords.FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
            if (month is null) return Results.NotFound();

            db.MonthRecords.Remove(month);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static int? GetUserId(HttpContext ctx, AppDbContext db)
    {
        var googleId = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (googleId is null) return null;
        var user = db.Users.FirstOrDefault(u => u.GoogleId == googleId);
        return user?.Id;
    }

    private static MonthDetailDto MapToDetailDto(MonthRecord m) => new()
    {
        Id = m.Id,
        Year = m.Year,
        Month = m.Month,
        PlannedPayments = m.PlannedPayments.OrderBy(p => p.Order).Select(p => new PlannedPaymentDto
        {
            Id = p.Id, Name = p.Name, Amount = p.Amount, Currency = p.Currency, IsPaid = p.IsPaid, Order = p.Order
        }).ToList(),
        ImportantDates = m.ImportantDates.OrderBy(d => d.Date).Select(d => new ImportantDateDto
        {
            Id = d.Id, Title = d.Title, Date = d.Date, IsCompleted = d.IsCompleted
        }).ToList(),
        Tasks = m.Tasks.OrderBy(t => t.Order).Select(t => new MonthTaskDto
        {
            Id = t.Id, Title = t.Title, IsCompleted = t.IsCompleted, Order = t.Order
        }).ToList(),
        Transactions = m.Transactions.OrderByDescending(t => t.Date).Select(t => new TransactionDto
        {
            Id = t.Id, Amount = t.Amount, Currency = t.Currency, Type = t.Type.ToString(),
            CategoryId = t.CategoryId, CategoryName = t.Category.Name, CategoryColor = t.Category.Color,
            Date = t.Date, Notes = t.Notes
        }).ToList(),
    };
}
