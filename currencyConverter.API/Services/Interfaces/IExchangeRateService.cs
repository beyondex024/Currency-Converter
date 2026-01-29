using CurrencyConverter.API.Models.DTOs;

namespace CurrencyConverter.API.Services.Interfaces;

public interface IExchangeRateService
{
    Task<ExchangeRateResponse> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default);
}
