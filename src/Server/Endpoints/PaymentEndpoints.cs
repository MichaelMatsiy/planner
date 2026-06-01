using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Models;
using Planner.Shared.DTOs;

namespace Planner.Server.Endpoints;

public static class PaymentEndpoints
{
    public static void MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/months/{monthId:int}/payments").RequireAuthorization();

        group.MapPost("/", async (int monthId, HttpContext ctx, AppDbContext db, CreatePlannedPaymentRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var month = await db.MonthRecords.FirstOrDefaultAsync(m => m.Id == monthId && m.UserId == userId);
            if (month is null) return Results.NotFound();

            var maxOrder = await db.PlannedPayments.Where(p => p.MonthRecordId == monthId).MaxAsync(p => (int?)p.Order) ?? -1;
            var payment = new PlannedPayment
            {
                MonthRecordId = monthId,
                Name = req.Name,
                Amount = req.Amount,
                Currency = req.Currency,
                Order = maxOrder + 1
            };
            db.PlannedPayments.Add(payment);
            await db.SaveChangesAsync();

            return Results.Created($"/api/months/{monthId}/payments/{payment.Id}",
                new PlannedPaymentDto { Id = payment.Id, Name = payment.Name, Amount = payment.Amount, Currency = payment.Currency, IsPaid = payment.IsPaid, Order = payment.Order });
        });

        group.MapPatch("/{id:int}", async (int monthId, int id, HttpContext ctx, AppDbContext db, UpdatePlannedPaymentRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var payment = await db.PlannedPayments
                .Include(p => p.MonthRecord)
                .FirstOrDefaultAsync(p => p.Id == id && p.MonthRecordId == monthId && p.MonthRecord.UserId == userId);
            if (payment is null) return Results.NotFound();

            if (req.Name is not null) payment.Name = req.Name;
            if (req.Amount is not null) payment.Amount = req.Amount.Value;
            if (req.Currency is not null) payment.Currency = req.Currency;
            if (req.IsPaid is not null) payment.IsPaid = req.IsPaid.Value;

            await db.SaveChangesAsync();
            return Results.Ok(new PlannedPaymentDto { Id = payment.Id, Name = payment.Name, Amount = payment.Amount, Currency = payment.Currency, IsPaid = payment.IsPaid, Order = payment.Order });
        });

        group.MapDelete("/{id:int}", async (int monthId, int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var payment = await db.PlannedPayments
                .Include(p => p.MonthRecord)
                .FirstOrDefaultAsync(p => p.Id == id && p.MonthRecordId == monthId && p.MonthRecord.UserId == userId);
            if (payment is null) return Results.NotFound();

            db.PlannedPayments.Remove(payment);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static int? GetUserId(HttpContext ctx, AppDbContext db)
    {
        var googleId = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (googleId is null) return null;
        return db.Users.FirstOrDefault(u => u.GoogleId == googleId)?.Id;
    }
}
