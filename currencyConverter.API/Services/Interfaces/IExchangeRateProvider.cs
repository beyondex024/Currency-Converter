using CurrencyConverter.API.Models.DTOs;

namespace CurrencyConverter.API.Services.Interfaces;

public interface IExchangeRateProvider
{
    Task<ExchangeRateResponse> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default);
    Task<ExchangeRateResponse> GetHistoricalRatesAsync(string baseCurrency, DateTime date, CancellationToken cancellationToken = default);
    string ProviderName { get; }
}
