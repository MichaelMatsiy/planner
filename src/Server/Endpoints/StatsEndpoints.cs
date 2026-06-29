using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Models;
using Planner.Server.Services;
using Planner.Shared.DTOs;

namespace Planner.Server.Endpoints;

public static class StatsEndpoints
{
    private static readonly HashSet<string> ExcludedCategories =
        new(StringComparer.OrdinalIgnoreCase) { "Rent", "Utilities" };

    public static void MapStatsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/stats/weekly-spend", async (HttpContext ctx, AppDbContext db, ExchangeRateService fx) =>
        {
            var googleId = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (googleId is null) return Results.Unauthorized();
            var user = db.Users.FirstOrDefault(u => u.GoogleId == googleId);
            if (user is null) return Results.Unauthorized();

            var rates = await fx.GetRatesAsync();
            decimal plnRate = rates.PLN > 0 ? rates.PLN : 4.25m;
            decimal uahRate = rates.UAH > 0 ? rates.UAH : 44m;

            var today = DateOnly.FromDateTime(DateTime.Today);
            var currentWeekStart = GetWeekStart(today);
            var rangeStart = currentWeekStart.AddDays(-9 * 7); // earliest Monday in the 10-week window

            var rows = await db.Transactions
                .Include(t => t.Category)
                .Include(t => t.MonthRecord)
                .Where(t => t.MonthRecord.UserId == user.Id
                         && t.Type == TransactionType.Outcome
                         && t.Date >= rangeStart
                         && !ExcludedCategories.Contains(t.Category.Name))
                .Select(t => new { t.Date, t.Amount, t.Currency })
                .ToListAsync();

            var grouped = rows
                .GroupBy(t => GetWeekStart(t.Date))
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Currency switch
                {
                    "PLN" => t.Amount / plnRate,
                    "UAH" => t.Amount / uahRate,
                    _ => t.Amount
                }));

            var result = Enumerable.Range(0, 10)
                .Select(i => currentWeekStart.AddDays(-i * 7))
                .OrderBy(w => w)
                .Select(w => new WeeklySpendPoint
                {
                    WeekStart = w,
                    Label = w.ToString("MMM d"),
                    TotalEur = grouped.TryGetValue(w, out var v) ? Math.Round(v, 2) : 0m
                })
                .ToList();

            return Results.Ok(result);
        }).RequireAuthorization();
    }

    private static DateOnly GetWeekStart(DateOnly date)
    {
        int dow = (int)date.DayOfWeek; // 0 = Sunday
        int subtract = dow == 0 ? 6 : dow - 1;
        return date.AddDays(-subtract);
    }
}
