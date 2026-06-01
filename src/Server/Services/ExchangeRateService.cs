using Microsoft.Extensions.Caching.Memory;
using Planner.Shared.DTOs;
using System.Text.Json;

namespace Planner.Server.Services;

public class ExchangeRateService(HttpClient http, IMemoryCache cache)
{
    private const string CacheKey = "exchange_rates";

    public async Task<ExchangeRateDto> GetRatesAsync()
    {
        if (cache.TryGetValue(CacheKey, out ExchangeRateDto? cached) && cached is not null)
            return cached;

        try
        {
            var response = await http.GetFromJsonAsync<FrankfurterResponse>(
                "https://api.frankfurter.app/latest?from=EUR&to=PLN,UAH");

            var rates = new ExchangeRateDto
            {
                EUR = 1m,
                PLN = response?.Rates?.GetValueOrDefault("PLN") ?? 4.25m,
                UAH = response?.Rates?.GetValueOrDefault("UAH") ?? 44m,
                FetchedAt = DateTime.UtcNow
            };

            cache.Set(CacheKey, rates, TimeSpan.FromHours(1));
            return rates;
        }
        catch
        {
            return new ExchangeRateDto { EUR = 1m, PLN = 4.25m, UAH = 44m, FetchedAt = DateTime.UtcNow };
        }
    }

    private class FrankfurterResponse
    {
        public Dictionary<string, decimal>? Rates { get; set; }
    }
}
