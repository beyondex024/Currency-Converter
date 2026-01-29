using System.Net.Http.Json;
using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Models.Exceptions;
using CurrencyConverter.API.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace CurrencyConverter.API.Services.Providers;

public class FrankfurterProvider : IExchangeRateProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<FrankfurterProvider> _logger;
    private readonly string _baseUrl;

    public string ProviderName => "Frankfurter";

    public FrankfurterProvider(HttpClient httpClient, ILogger<FrankfurterProvider> logger, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _baseUrl = configuration["ExchangeRateProvider:BaseUrl"] ?? "https://api.frankfurter.app";
        _httpClient.BaseAddress = new Uri(_baseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(
            int.Parse(configuration["ExchangeRateProvider:TimeoutSeconds"] ?? "10")
        );
    }

    public async Task<ExchangeRateResponse> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}/latest?from={baseCurrency.ToUpper()}";
            _logger.LogInformation("Fetching latest rates from Frankfurter API for base currency: {BaseCurrency}", baseCurrency);

            var response = await _httpClient.GetFromJsonAsync<FrankfurterResponse>(url, cancellationToken);

            if (response == null)
            {
                throw new ExternalApiException("Failed to retrieve exchange rates from Frankfurter API.");
            }

            return new ExchangeRateResponse
            {
                Base = response.Base,
                Date = DateTime.Parse(response.Date),
                Rates = response.Rates
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while fetching latest rates from Frankfurter API");
            throw new ExternalApiException("Failed to communicate with Frankfurter API.", null, ex);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Timeout while fetching latest rates from Frankfurter API");
            throw new ExternalApiException("Request to Frankfurter API timed out.", null, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while fetching latest rates from Frankfurter API");
            throw new ExternalApiException("An unexpected error occurred while fetching exchange rates.", null, ex);
        }
    }

    public async Task<ExchangeRateResponse> GetHistoricalRatesAsync(string baseCurrency, DateTime date, CancellationToken cancellationToken = default)
    {
        try
        {
            var dateString = date.ToString("yyyy-MM-dd");
            var url = $"{_baseUrl}/{dateString}?from={baseCurrency.ToUpper()}";
            _logger.LogInformation("Fetching historical rates from Frankfurter API for base currency: {BaseCurrency}, date: {Date}", baseCurrency, dateString);

            var response = await _httpClient.GetFromJsonAsync<FrankfurterResponse>(url, cancellationToken);

            if (response == null)
            {
                throw new ExternalApiException("Failed to retrieve historical exchange rates from Frankfurter API.");
            }

            return new ExchangeRateResponse
            {
                Base = response.Base,
                Date = DateTime.Parse(response.Date),
                Rates = response.Rates
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while fetching historical rates from Frankfurter API");
            throw new ExternalApiException("Failed to communicate with Frankfurter API.", null, ex);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Timeout while fetching historical rates from Frankfurter API");
            throw new ExternalApiException("Request to Frankfurter API timed out.", null, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while fetching historical rates from Frankfurter API");
            throw new ExternalApiException("An unexpected error occurred while fetching historical exchange rates.", null, ex);
        }
    }
}
