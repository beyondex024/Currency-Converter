using Microsoft.Extensions.Caching.Memory;
using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Services.Interfaces;
using CurrencyConverter.API.Services.Providers;
using System.Collections.Concurrent;

namespace CurrencyConverter.API.Services;

public class HistoricalRatesService : IHistoricalRatesService
{
    private readonly ExchangeRateProviderFactory _providerFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<HistoricalRatesService> _logger;
    private const int MaxConcurrentRequests = 20; // Limit concurrent API calls

    public HistoricalRatesService(
        ExchangeRateProviderFactory providerFactory,
        IMemoryCache cache,
        ILogger<HistoricalRatesService> logger)
    {
        _providerFactory = providerFactory;
        _cache = cache;
        _logger = logger;
    }

    public async Task<HistoricalRatesResponse> GetHistoricalRatesAsync(HistoricalRatesRequest request, CancellationToken cancellationToken = default)
    {
        // Validate date range
        if (request.StartDate > request.EndDate)
        {
            throw new ArgumentException("Start date must be before or equal to end date.");
        }

        if (request.Page < 1)
        {
            request.Page = 1;
        }

        if (request.PageSize < 1 || request.PageSize > 100)
        {
            request.PageSize = Math.Min(Math.Max(request.PageSize, 1), 100);
        }

        // Calculate total dates in range (for pagination metadata)
        var totalDates = 0;
        var tempDate = request.StartDate;
        while (tempDate <= request.EndDate && tempDate <= DateTime.UtcNow.Date)
        {
            totalDates++;
            tempDate = tempDate.AddDays(1);
        }

        // Calculate which dates we need for the current page
        var skip = (request.Page - 1) * request.PageSize;
        var take = request.PageSize;
        var datesToFetch = new List<DateTime>();
        var currentDate = request.StartDate;
        var dateIndex = 0;

        while (currentDate <= request.EndDate && currentDate <= DateTime.UtcNow.Date)
        {
            if (dateIndex >= skip && dateIndex < skip + take)
            {
                datesToFetch.Add(currentDate);
            }
            dateIndex++;
            currentDate = currentDate.AddDays(1);
        }

        // Check cache first for all dates (no semaphore needed for cache checks)
        var rates = new ConcurrentDictionary<DateTime, ExchangeRateResponse?>();
        var datesToFetchFromApi = new List<DateTime>();

        foreach (var date in datesToFetch)
        {
            var cacheKey = $"historical_rate_{request.BaseCurrency.ToUpper()}_{date:yyyy-MM-dd}";
            if (_cache.TryGetValue(cacheKey, out ExchangeRateResponse? cachedRate) && cachedRate != null)
            {
                _logger.LogDebug("Retrieved historical rate from cache for {BaseCurrency} on {Date}", request.BaseCurrency, date);
                rates[date] = cachedRate;
            }
            else
            {
                datesToFetchFromApi.Add(date);
            }
        }

        // Fetch only uncached dates in parallel with concurrency limit
        if (datesToFetchFromApi.Count > 0)
        {
            var semaphore = new SemaphoreSlim(MaxConcurrentRequests);
            
            var fetchTasks = datesToFetchFromApi.Select(async date =>
            {
                await semaphore.WaitAsync(cancellationToken);
                try
                {
                    var cacheKey = $"historical_rate_{request.BaseCurrency.ToUpper()}_{date:yyyy-MM-dd}";

                    // Double-check cache after acquiring semaphore (another request might have cached it)
                    if (_cache.TryGetValue(cacheKey, out ExchangeRateResponse? cachedRate) && cachedRate != null)
                    {
                        _logger.LogDebug("Retrieved historical rate from cache (race condition) for {BaseCurrency} on {Date}", request.BaseCurrency, date);
                        rates[date] = cachedRate;
                        return;
                    }

                    try
                    {
                        var provider = _providerFactory.CreateProvider();
                        var rate = await provider.GetHistoricalRatesAsync(request.BaseCurrency, date, cancellationToken);

                        // Cache historical rates indefinitely (they don't change)
                        _cache.Set(cacheKey, rate);
                        rates[date] = rate;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to fetch historical rate for {BaseCurrency} on {Date}", request.BaseCurrency, date);
                        rates[date] = null; // Mark as failed
                    }
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(fetchTasks);
        }

        // Build ordered list of rates (sorted by date)
        var allRates = datesToFetch
            .Where(date => rates.ContainsKey(date) && rates[date] != null)
            .Select(date => rates[date]!)
            .OrderBy(r => r.Date)
            .ToList();

        var totalPages = (int)Math.Ceiling(totalDates / (double)request.PageSize);

        return new HistoricalRatesResponse
        {
            Rates = allRates,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalDates,
            TotalPages = totalPages
        };
    }
}
