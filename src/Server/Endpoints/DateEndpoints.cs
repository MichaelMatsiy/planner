using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Models;
using Planner.Shared.DTOs;

namespace Planner.Server.Endpoints;

public static class DateEndpoints
{
    public static void MapDateEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/months/{monthId:int}/dates").RequireAuthorization();

        group.MapPost("/", async (int monthId, HttpContext ctx, AppDbContext db, CreateImportantDateRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var month = await db.MonthRecords.FirstOrDefaultAsync(m => m.Id == monthId && m.UserId == userId);
            if (month is null) return Results.NotFound();

            var date = new ImportantDate { MonthRecordId = monthId, Title = req.Title, Date = req.Date };
            db.ImportantDates.Add(date);
            await db.SaveChangesAsync();

            return Results.Created($"/api/months/{monthId}/dates/{date.Id}",
                new ImportantDateDto { Id = date.Id, Title = date.Title, Date = date.Date, IsCompleted = date.IsCompleted });
        });

        group.MapPatch("/{id:int}", async (int monthId, int id, HttpContext ctx, AppDbContext db, UpdateImportantDateRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var date = await db.ImportantDates
                .Include(d => d.MonthRecord)
                .FirstOrDefaultAsync(d => d.Id == id && d.MonthRecordId == monthId && d.MonthRecord.UserId == userId);
            if (date is null) return Results.NotFound();

            if (req.Title is not null) date.Title = req.Title;
            if (req.Date is not null) date.Date = req.Date.Value;
            if (req.IsCompleted is not null) date.IsCompleted = req.IsCompleted.Value;

            await db.SaveChangesAsync();
            return Results.Ok(new ImportantDateDto { Id = date.Id, Title = date.Title, Date = date.Date, IsCompleted = date.IsCompleted });
        });

        group.MapDelete("/{id:int}", async (int monthId, int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var date = await db.ImportantDates
                .Include(d => d.MonthRecord)
                .FirstOrDefaultAsync(d => d.Id == id && d.MonthRecordId == monthId && d.MonthRecord.UserId == userId);
            if (date is null) return Results.NotFound();

            db.ImportantDates.Remove(date);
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
