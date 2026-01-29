using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Services.Interfaces;
using CurrencyConverter.API.Services.Providers;
using Microsoft.Extensions.Caching.Memory;

namespace CurrencyConverter.API.Services;

public class ExchangeRateService : IExchangeRateService
{
    private readonly ExchangeRateProviderFactory _providerFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ExchangeRateService> _logger;
    private readonly int _cacheMinutes;

    public ExchangeRateService(
        ExchangeRateProviderFactory providerFactory,
        IMemoryCache cache,
        ILogger<ExchangeRateService> logger,
        IConfiguration configuration)
    {
        _providerFactory = providerFactory;
        _cache = cache;
        _logger = logger;
        _cacheMinutes = int.Parse(configuration["CacheSettings:LatestRatesCacheMinutes"] ?? "60");
    }

    public async Task<ExchangeRateResponse> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"latest_rates_{baseCurrency.ToUpper()}";

        if (_cache.TryGetValue(cacheKey, out ExchangeRateResponse? cachedResponse) && cachedResponse != null)
        {
            _logger.LogInformation("Retrieved latest rates from cache for base currency: {BaseCurrency}", baseCurrency);
            return cachedResponse;
        }

        var provider = _providerFactory.CreateProvider();
        var response = await provider.GetLatestRatesAsync(baseCurrency, cancellationToken);

        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_cacheMinutes)
        };

        _cache.Set(cacheKey, response, cacheOptions);
        _logger.LogInformation("Cached latest rates for base currency: {BaseCurrency}", baseCurrency);

        return response;
    }
}
