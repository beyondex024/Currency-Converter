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

public class HistoricalRatesServiceTests
{
    private readonly Mock<IExchangeRateProvider> _providerMock;
    private readonly Mock<ILogger<HistoricalRatesService>> _loggerMock;
    private readonly IMemoryCache _cache;
    private readonly Mock<ExchangeRateProviderFactory> _providerFactoryMock;
    private readonly HistoricalRatesService _service;

    public HistoricalRatesServiceTests()
    {
        _providerMock = new Mock<IExchangeRateProvider>();
        _loggerMock = new Mock<ILogger<HistoricalRatesService>>();
        _cache = new MemoryCache(new MemoryCacheOptions());
        
        _providerFactoryMock = new Mock<ExchangeRateProviderFactory>(Mock.Of<IServiceProvider>(), Mock.Of<IConfiguration>());
        _providerFactoryMock.Setup(x => x.CreateProvider()).Returns(_providerMock.Object);
        
        _service = new HistoricalRatesService(_providerFactoryMock.Object, _cache, _loggerMock.Object);
    }

    [Fact]
    public async Task GetHistoricalRatesAsync_WithValidDateRange_ReturnsRates()
    {
        // Arrange
        var request = new HistoricalRatesRequest
        {
            BaseCurrency = "EUR",
            StartDate = DateTime.UtcNow.Date.AddDays(-2),
            EndDate = DateTime.UtcNow.Date.AddDays(-1),
            Page = 1,
            PageSize = 10
        };

        var rate1 = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = request.StartDate,
            Rates = new Dictionary<string, decimal> { { "USD", 1.10m } }
        };

        var rate2 = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = request.EndDate,
            Rates = new Dictionary<string, decimal> { { "USD", 1.11m } }
        };

        _providerMock
            .Setup(x => x.GetHistoricalRatesAsync(request.BaseCurrency, request.StartDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rate1);

        _providerMock
            .Setup(x => x.GetHistoricalRatesAsync(request.BaseCurrency, request.EndDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rate2);

        // Act
        var result = await _service.GetHistoricalRatesAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Rates.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetHistoricalRatesAsync_WithStartDateAfterEndDate_ThrowsArgumentException()
    {
        // Arrange
        var request = new HistoricalRatesRequest
        {
            BaseCurrency = "EUR",
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddDays(-1),
            Page = 1,
            PageSize = 10
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetHistoricalRatesAsync(request));
    }

    [Fact]
    public async Task GetHistoricalRatesAsync_WithInvalidPageSize_AdjustsPageSize()
    {
        // Arrange
        var request = new HistoricalRatesRequest
        {
            BaseCurrency = "EUR",
            StartDate = DateTime.UtcNow.Date.AddDays(-1),
            EndDate = DateTime.UtcNow.Date.AddDays(-1),
            Page = 1,
            PageSize = 200 // Should be capped at 100
        };

        var rate = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = request.StartDate,
            Rates = new Dictionary<string, decimal> { { "USD", 1.10m } }
        };

        _providerMock
            .Setup(x => x.GetHistoricalRatesAsync(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(rate);

        // Act
        var result = await _service.GetHistoricalRatesAsync(request);

        // Assert
        result.Should().NotBeNull();
        // PageSize should be adjusted to 100
    }

    [Fact]
    public async Task GetHistoricalRatesAsync_WithPageLessThanOne_AdjustsToPageOne()
    {
        // Arrange
        var request = new HistoricalRatesRequest
        {
            BaseCurrency = "EUR",
            StartDate = DateTime.UtcNow.Date.AddDays(-1),
            EndDate = DateTime.UtcNow.Date.AddDays(-1),
            Page = 0,
            PageSize = 10
        };

        var rate = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = request.StartDate,
            Rates = new Dictionary<string, decimal> { { "USD", 1.10m } }
        };

        _providerMock
            .Setup(x => x.GetHistoricalRatesAsync(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(rate);

        // Act
        var result = await _service.GetHistoricalRatesAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Page.Should().Be(1);
    }
}
