using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Models.Exceptions;
using CurrencyConverter.API.Services;
using CurrencyConverter.API.Services.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CurrencyConverter.API.Tests.Services;

public class CurrencyConversionServiceTests
{
    private readonly Mock<IExchangeRateService> _exchangeRateServiceMock;
    private readonly Mock<ILogger<CurrencyConversionService>> _loggerMock;
    private readonly CurrencyConversionService _service;

    public CurrencyConversionServiceTests()
    {
        _exchangeRateServiceMock = new Mock<IExchangeRateService>();
        _loggerMock = new Mock<ILogger<CurrencyConversionService>>();
        _service = new CurrencyConversionService(_exchangeRateServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithExcludedSourceCurrency_ThrowsCurrencyNotSupportedException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100,
            SourceCurrency = "TRY",
            TargetCurrency = "USD"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<CurrencyNotSupportedException>(
            () => _service.ConvertCurrencyAsync(request));
        
        exception.Currency.Should().Be("TRY");
        exception.Message.Should().Contain("TRY");
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithExcludedTargetCurrency_ThrowsCurrencyNotSupportedException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100,
            SourceCurrency = "USD",
            TargetCurrency = "PLN"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<CurrencyNotSupportedException>(
            () => _service.ConvertCurrencyAsync(request));
        
        exception.Currency.Should().Be("PLN");
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithSameSourceAndTarget_ReturnsOneToOneConversion()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100,
            SourceCurrency = "USD",
            TargetCurrency = "USD"
        };

        // Act
        var result = await _service.ConvertCurrencyAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Amount.Should().Be(100);
        result.ConvertedAmount.Should().Be(100);
        result.ExchangeRate.Should().Be(1m);
        result.SourceCurrency.Should().Be("USD");
        result.TargetCurrency.Should().Be("USD");
        _exchangeRateServiceMock.Verify(x => x.GetLatestRatesAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithValidCurrencies_ReturnsCorrectConversion()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100,
            SourceCurrency = "EUR",
            TargetCurrency = "USD"
        };

        var exchangeRateResponse = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = DateTime.UtcNow.Date,
            Rates = new Dictionary<string, decimal>
            {
                { "USD", 1.10m },
                { "GBP", 0.85m }
            }
        };

        _exchangeRateServiceMock
            .Setup(x => x.GetLatestRatesAsync("EUR", It.IsAny<CancellationToken>()))
            .ReturnsAsync(exchangeRateResponse);

        // Act
        var result = await _service.ConvertCurrencyAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Amount.Should().Be(100);
        result.ConvertedAmount.Should().Be(110m);
        result.ExchangeRate.Should().Be(1.10m);
        result.SourceCurrency.Should().Be("EUR");
        result.TargetCurrency.Should().Be("USD");
        result.Date.Should().Be(exchangeRateResponse.Date);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithTargetCurrencyNotInRates_ThrowsCurrencyNotSupportedException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100,
            SourceCurrency = "EUR",
            TargetCurrency = "XYZ"
        };

        var exchangeRateResponse = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = DateTime.UtcNow.Date,
            Rates = new Dictionary<string, decimal>
            {
                { "USD", 1.10m }
            }
        };

        _exchangeRateServiceMock
            .Setup(x => x.GetLatestRatesAsync("EUR", It.IsAny<CancellationToken>()))
            .ReturnsAsync(exchangeRateResponse);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<CurrencyNotSupportedException>(
            () => _service.ConvertCurrencyAsync(request));
        
        exception.Currency.Should().Be("XYZ");
    }

    [Theory]
    [InlineData("TRY")]
    [InlineData("PLN")]
    [InlineData("THB")]
    [InlineData("MXN")]
    public async Task ConvertCurrencyAsync_WithAllExcludedCurrencies_ThrowsException(string currency)
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100,
            SourceCurrency = currency,
            TargetCurrency = "USD"
        };

        // Act & Assert
        await Assert.ThrowsAsync<CurrencyNotSupportedException>(
            () => _service.ConvertCurrencyAsync(request));
    }
}
