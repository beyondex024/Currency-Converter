using CurrencyConverter.API.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyConverter.API.Services.Providers;

public class ExchangeRateProviderFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public ExchangeRateProviderFactory(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    public virtual IExchangeRateProvider CreateProvider()
    {
        var providerName = _configuration["ExchangeRateProvider:Provider"] ?? "Frankfurter";

        return providerName switch
        {
            "Frankfurter" => _serviceProvider.GetRequiredService<FrankfurterProvider>(),
            _ => throw new NotSupportedException($"Exchange rate provider '{providerName}' is not supported.")
        };
    }
}
