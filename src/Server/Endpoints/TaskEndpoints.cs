using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Models;
using Planner.Shared.DTOs;

namespace Planner.Server.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/months/{monthId:int}/tasks").RequireAuthorization();

        group.MapPost("/", async (int monthId, HttpContext ctx, AppDbContext db, CreateMonthTaskRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var month = await db.MonthRecords.FirstOrDefaultAsync(m => m.Id == monthId && m.UserId == userId);
            if (month is null) return Results.NotFound();

            var maxOrder = await db.MonthTasks.Where(t => t.MonthRecordId == monthId).MaxAsync(t => (int?)t.Order) ?? -1;
            var task = new MonthTask { MonthRecordId = monthId, Title = req.Title, Order = maxOrder + 1 };
            db.MonthTasks.Add(task);
            await db.SaveChangesAsync();

            return Results.Created($"/api/months/{monthId}/tasks/{task.Id}",
                new MonthTaskDto { Id = task.Id, Title = task.Title, IsCompleted = task.IsCompleted, Order = task.Order });
        });

        group.MapPatch("/{id:int}", async (int monthId, int id, HttpContext ctx, AppDbContext db, UpdateMonthTaskRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var task = await db.MonthTasks
                .Include(t => t.MonthRecord)
                .FirstOrDefaultAsync(t => t.Id == id && t.MonthRecordId == monthId && t.MonthRecord.UserId == userId);
            if (task is null) return Results.NotFound();

            if (req.Title is not null) task.Title = req.Title;
            if (req.IsCompleted is not null) task.IsCompleted = req.IsCompleted.Value;
            if (req.Order is not null) task.Order = req.Order.Value;

            await db.SaveChangesAsync();
            return Results.Ok(new MonthTaskDto { Id = task.Id, Title = task.Title, IsCompleted = task.IsCompleted, Order = task.Order });
        });

        group.MapDelete("/{id:int}", async (int monthId, int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var task = await db.MonthTasks
                .Include(t => t.MonthRecord)
                .FirstOrDefaultAsync(t => t.Id == id && t.MonthRecordId == monthId && t.MonthRecord.UserId == userId);
            if (task is null) return Results.NotFound();

            db.MonthTasks.Remove(task);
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
