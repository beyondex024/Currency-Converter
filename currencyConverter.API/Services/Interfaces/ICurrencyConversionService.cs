using CurrencyConverter.API.Models.DTOs;

namespace CurrencyConverter.API.Services.Interfaces;

public interface ICurrencyConversionService
{
    Task<ConversionResponse> ConvertCurrencyAsync(ConversionRequest request, CancellationToken cancellationToken = default);
}
