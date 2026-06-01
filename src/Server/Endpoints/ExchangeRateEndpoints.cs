using Planner.Server.Services;

namespace Planner.Server.Endpoints;

public static class ExchangeRateEndpoints
{
    public static void MapExchangeRateEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/exchange-rates", async (ExchangeRateService svc) =>
            Results.Ok(await svc.GetRatesAsync()));
    }
}
