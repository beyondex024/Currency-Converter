using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Models.Exceptions;
using CurrencyConverter.API.Services.Interfaces;

namespace CurrencyConverter.API.Services;

public class CurrencyConversionService : ICurrencyConversionService
{
    private static readonly HashSet<string> ExcludedCurrencies = new(StringComparer.OrdinalIgnoreCase)
    {
        "TRY", "PLN", "THB", "MXN"
    };

    private readonly IExchangeRateService _exchangeRateService;
    private readonly ILogger<CurrencyConversionService> _logger;

    public CurrencyConversionService(
        IExchangeRateService exchangeRateService,
        ILogger<CurrencyConversionService> logger)
    {
        _exchangeRateService = exchangeRateService;
        _logger = logger;
    }

    public async Task<ConversionResponse> ConvertCurrencyAsync(ConversionRequest request, CancellationToken cancellationToken = default)
    {
        // Validate excluded currencies
        if (ExcludedCurrencies.Contains(request.SourceCurrency))
        {
            _logger.LogWarning("Attempted conversion with excluded source currency: {Currency}", request.SourceCurrency);
            throw new CurrencyNotSupportedException(request.SourceCurrency);
        }

        if (ExcludedCurrencies.Contains(request.TargetCurrency))
        {
            _logger.LogWarning("Attempted conversion with excluded target currency: {Currency}", request.TargetCurrency);
            throw new CurrencyNotSupportedException(request.TargetCurrency);
        }

        // If source and target are the same, return 1:1 conversion
        if (string.Equals(request.SourceCurrency, request.TargetCurrency, StringComparison.OrdinalIgnoreCase))
        {
            return new ConversionResponse
            {
                Amount = request.Amount,
                SourceCurrency = request.SourceCurrency.ToUpper(),
                TargetCurrency = request.TargetCurrency.ToUpper(),
                ConvertedAmount = request.Amount,
                ExchangeRate = 1m,
                Date = DateTime.UtcNow
            };
        }

        // Get latest rates for source currency
        var rates = await _exchangeRateService.GetLatestRatesAsync(request.SourceCurrency, cancellationToken);

        if (!rates.Rates.TryGetValue(request.TargetCurrency.ToUpper(), out var exchangeRate))
        {
            _logger.LogWarning("Target currency not found in exchange rates: {Currency}", request.TargetCurrency);
            throw new CurrencyNotSupportedException(request.TargetCurrency);
        }

        var convertedAmount = request.Amount * exchangeRate;

        _logger.LogInformation(
            "Converted {Amount} {SourceCurrency} to {ConvertedAmount} {TargetCurrency} at rate {Rate}",
            request.Amount, request.SourceCurrency, convertedAmount, request.TargetCurrency, exchangeRate);

        return new ConversionResponse
        {
            Amount = request.Amount,
            SourceCurrency = request.SourceCurrency.ToUpper(),
            TargetCurrency = request.TargetCurrency.ToUpper(),
            ConvertedAmount = convertedAmount,
            ExchangeRate = exchangeRate,
            Date = rates.Date
        };
    }
}
