using CurrencyConverter.API.Models.DTOs;

namespace CurrencyConverter.API.Services.Interfaces;

public interface IHistoricalRatesService
{
    Task<HistoricalRatesResponse> GetHistoricalRatesAsync(HistoricalRatesRequest request, CancellationToken cancellationToken = default);
}
