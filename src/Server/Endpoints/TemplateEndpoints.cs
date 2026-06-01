using Microsoft.EntityFrameworkCore;
using Planner.Server.Data;
using Planner.Server.Models;
using Planner.Shared.DTOs;

namespace Planner.Server.Endpoints;

public static class TemplateEndpoints
{
    public static void MapTemplateEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/templates").RequireAuthorization();

        group.MapGet("/", async (HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var templates = await db.PaymentTemplates
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.Order)
                .Select(t => new PaymentTemplateDto { Id = t.Id, Name = t.Name, Amount = t.Amount, Currency = t.Currency, Order = t.Order })
                .ToListAsync();

            return Results.Ok(templates);
        });

        group.MapPost("/", async (HttpContext ctx, AppDbContext db, CreatePaymentTemplateRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var maxOrder = await db.PaymentTemplates.Where(t => t.UserId == userId).MaxAsync(t => (int?)t.Order) ?? -1;
            var template = new PaymentTemplate { UserId = userId.Value, Name = req.Name, Amount = req.Amount, Currency = req.Currency, Order = maxOrder + 1 };
            db.PaymentTemplates.Add(template);
            await db.SaveChangesAsync();

            return Results.Created($"/api/templates/{template.Id}",
                new PaymentTemplateDto { Id = template.Id, Name = template.Name, Amount = template.Amount, Currency = template.Currency, Order = template.Order });
        });

        group.MapPatch("/{id:int}", async (int id, HttpContext ctx, AppDbContext db, UpdatePaymentTemplateRequest req) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var template = await db.PaymentTemplates.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (template is null) return Results.NotFound();

            if (req.Name is not null) template.Name = req.Name;
            if (req.Amount is not null) template.Amount = req.Amount.Value;
            if (req.Currency is not null) template.Currency = req.Currency;
            if (req.Order is not null) template.Order = req.Order.Value;

            await db.SaveChangesAsync();
            return Results.Ok(new PaymentTemplateDto { Id = template.Id, Name = template.Name, Amount = template.Amount, Currency = template.Currency, Order = template.Order });
        });

        group.MapDelete("/{id:int}", async (int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = GetUserId(ctx, db);
            if (userId is null) return Results.Unauthorized();

            var template = await db.PaymentTemplates.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (template is null) return Results.NotFound();

            db.PaymentTemplates.Remove(template);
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
