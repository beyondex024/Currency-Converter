using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Services;
using CurrencyConverter.API.Services.Interfaces;
using CurrencyConverter.API.Services.Providers;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CurrencyConverter.API.Tests.Services;

public class ExchangeRateServiceTests
{
    private readonly Mock<IExchangeRateProvider> _providerMock;
    private readonly Mock<ILogger<ExchangeRateService>> _loggerMock;
    private readonly IMemoryCache _cache;
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly Mock<ExchangeRateProviderFactory> _providerFactoryMock;
    private readonly ExchangeRateService _service;

    public ExchangeRateServiceTests()
    {
        _providerMock = new Mock<IExchangeRateProvider>();
        _loggerMock = new Mock<ILogger<ExchangeRateService>>();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _configurationMock = new Mock<IConfiguration>();
        
        _configurationMock.Setup(x => x["CacheSettings:LatestRatesCacheMinutes"]).Returns("60");
        
        // Mock the factory to return our mock provider
        _providerFactoryMock = new Mock<ExchangeRateProviderFactory>(Mock.Of<IServiceProvider>(), _configurationMock.Object);
        _providerFactoryMock.Setup(x => x.CreateProvider()).Returns(_providerMock.Object);
        
        _service = new ExchangeRateService(_providerFactoryMock.Object, _cache, _loggerMock.Object, _configurationMock.Object);
    }

    [Fact]
    public async Task GetLatestRatesAsync_WhenNotCached_CallsProviderAndCachesResult()
    {
        // Arrange
        var baseCurrency = "EUR";
        var expectedResponse = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = DateTime.UtcNow.Date,
            Rates = new Dictionary<string, decimal> { { "USD", 1.10m } }
        };

        _providerMock
            .Setup(x => x.GetLatestRatesAsync(baseCurrency, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _service.GetLatestRatesAsync(baseCurrency);

        // Assert
        result.Should().BeEquivalentTo(expectedResponse);
        _providerMock.Verify(x => x.GetLatestRatesAsync(baseCurrency, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetLatestRatesAsync_WhenCached_ReturnsCachedResult()
    {
        // Arrange
        var baseCurrency = "EUR";
        var cachedResponse = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = DateTime.UtcNow.Date,
            Rates = new Dictionary<string, decimal> { { "USD", 1.10m } }
        };

        var cacheKey = $"latest_rates_{baseCurrency.ToUpper()}";
        _cache.Set(cacheKey, cachedResponse, TimeSpan.FromMinutes(60));

        // Act
        var result = await _service.GetLatestRatesAsync(baseCurrency);

        // Assert
        result.Should().BeEquivalentTo(cachedResponse);
        _providerMock.Verify(x => x.GetLatestRatesAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetLatestRatesAsync_WithDifferentBaseCurrencies_UsesCorrectCacheKey()
    {
        // Arrange
        var eurResponse = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = DateTime.UtcNow.Date,
            Rates = new Dictionary<string, decimal> { { "USD", 1.10m } }
        };

        var usdResponse = new ExchangeRateResponse
        {
            Base = "USD",
            Date = DateTime.UtcNow.Date,
            Rates = new Dictionary<string, decimal> { { "EUR", 0.91m } }
        };

        _providerMock
            .Setup(x => x.GetLatestRatesAsync("EUR", It.IsAny<CancellationToken>()))
            .ReturnsAsync(eurResponse);

        _providerMock
            .Setup(x => x.GetLatestRatesAsync("USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usdResponse);

        // Act
        var eurResult = await _service.GetLatestRatesAsync("EUR");
        var usdResult = await _service.GetLatestRatesAsync("USD");

        // Assert
        eurResult.Base.Should().Be("EUR");
        usdResult.Base.Should().Be("USD");
    }
}
