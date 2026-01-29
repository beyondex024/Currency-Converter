namespace CurrencyConverter.API.Models.DTOs;

public class HistoricalRatesResponse
{
    public List<ExchangeRateResponse> Rates { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
