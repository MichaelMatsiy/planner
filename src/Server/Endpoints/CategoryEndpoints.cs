using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Models;
using Planner.Shared.DTOs;

namespace Planner.Server.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories").RequireAuthorization();

        group.MapGet("/", async (HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var cats = await db.Categories
                .Where(c => c.IsDefault || c.UserId == userId)
                .OrderBy(c => c.Type).ThenBy(c => c.Name)
                .Select(c => new CategoryDto { Id = c.Id, Name = c.Name, Type = c.Type.ToString(), Color = c.Color, IsDefault = c.IsDefault })
                .ToListAsync();

            return Results.Ok(cats);
        });

        group.MapPost("/", async (HttpContext ctx, AppDbContext db, CreateCategoryRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var catType = Enum.Parse<CategoryType>(req.Type);
            var cat = new Category { UserId = userId.Value, Name = req.Name, Type = catType, Color = req.Color };
            db.Categories.Add(cat);
            await db.SaveChangesAsync();

            return Results.Created($"/api/categories/{cat.Id}",
                new CategoryDto { Id = cat.Id, Name = cat.Name, Type = cat.Type.ToString(), Color = cat.Color, IsDefault = cat.IsDefault });
        });

        group.MapDelete("/{id:int}", async (int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var cat = await db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId && !c.IsDefault);
            if (cat is null) return Results.NotFound();

            db.Categories.Remove(cat);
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
