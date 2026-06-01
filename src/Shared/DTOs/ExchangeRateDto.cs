namespace Planner.Shared.DTOs;

public class ExchangeRateDto
{
    public decimal EUR { get; set; } = 1m;
    public decimal PLN { get; set; }
    public decimal UAH { get; set; }
    public DateTime FetchedAt { get; set; }
}
