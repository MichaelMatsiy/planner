using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Models;
using Planner.Shared.DTOs;

namespace Planner.Server.Endpoints;

public static class TransactionEndpoints
{
    public static void MapTransactionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/months/{monthId:int}/transactions").RequireAuthorization();

        group.MapPost("/", async (int monthId, HttpContext ctx, AppDbContext db, CreateTransactionRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var month = await db.MonthRecords.FirstOrDefaultAsync(m => m.Id == monthId && m.UserId == userId);
            if (month is null) return Results.NotFound();

            var txType = Enum.Parse<TransactionType>(req.Type);
            var tx = new Transaction
            {
                MonthRecordId = monthId,
                UserId = userId.Value,
                Amount = req.Amount,
                Currency = req.Currency,
                Type = txType,
                CategoryId = req.CategoryId,
                Date = req.Date,
                Notes = req.Notes
            };
            db.Transactions.Add(tx);
            await db.SaveChangesAsync();

            await db.Entry(tx).Reference(t => t.Category).LoadAsync();

            return Results.Created($"/api/months/{monthId}/transactions/{tx.Id}",
                MapDto(tx));
        });

        group.MapPatch("/{id:int}", async (int monthId, int id, HttpContext ctx, AppDbContext db, UpdateTransactionRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var tx = await db.Transactions
                .Include(t => t.Category)
                .Include(t => t.MonthRecord)
                .FirstOrDefaultAsync(t => t.Id == id && t.MonthRecordId == monthId && t.MonthRecord.UserId == userId);
            if (tx is null) return Results.NotFound();

            if (req.Amount is not null) tx.Amount = req.Amount.Value;
            if (req.Currency is not null) tx.Currency = req.Currency;
            if (req.Type is not null) tx.Type = Enum.Parse<TransactionType>(req.Type);
            if (req.CategoryId is not null)
            {
                tx.CategoryId = req.CategoryId.Value;
                await db.Entry(tx).Reference(t => t.Category).LoadAsync();
            }
            if (req.Date is not null) tx.Date = req.Date.Value;
            tx.Notes = req.Notes;
            if (req.TargetMonthId is not null)
            {
                var targetMonth = await db.MonthRecords
                    .FirstOrDefaultAsync(m => m.Id == req.TargetMonthId && m.UserId == userId);
                if (targetMonth is null) return Results.NotFound();
                tx.MonthRecordId = req.TargetMonthId.Value;
            }

            await db.SaveChangesAsync();
            return Results.Ok(MapDto(tx));
        });

        group.MapDelete("/{id:int}", async (int monthId, int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var tx = await db.Transactions
                .Include(t => t.MonthRecord)
                .FirstOrDefaultAsync(t => t.Id == id && t.MonthRecordId == monthId && t.MonthRecord.UserId == userId);
            if (tx is null) return Results.NotFound();

            db.Transactions.Remove(tx);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static TransactionDto MapDto(Transaction t) => new()
    {
        Id = t.Id,
        Amount = t.Amount,
        Currency = t.Currency,
        Type = t.Type.ToString(),
        CategoryId = t.CategoryId,
        CategoryName = t.Category?.Name ?? "",
        CategoryColor = t.Category?.Color ?? "#607D8B",
        Date = t.Date,
        Notes = t.Notes
    };

    private static int? GetUserId(HttpContext ctx, AppDbContext db)
    {
        var googleId = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (googleId is null) return null;
        return db.Users.FirstOrDefault(u => u.GoogleId == googleId)?.Id;
    }
}
