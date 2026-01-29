using CurrencyConverter.API.Controllers.v1;
using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CurrencyConverter.API.Tests.Controllers;

public class ExchangeRatesControllerTests
{
    private readonly Mock<IExchangeRateService> _serviceMock;
    private readonly Mock<ILogger<ExchangeRatesController>> _loggerMock;
    private readonly ExchangeRatesController _controller;

    public ExchangeRatesControllerTests()
    {
        _serviceMock = new Mock<IExchangeRateService>();
        _loggerMock = new Mock<ILogger<ExchangeRatesController>>();
        _controller = new ExchangeRatesController(_serviceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetLatestRates_WithValidBaseCurrency_ReturnsOk()
    {
        // Arrange
        var baseCurrency = "EUR";
        var expectedResponse = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = DateTime.UtcNow.Date,
            Rates = new Dictionary<string, decimal> { { "USD", 1.10m } }
        };

        _serviceMock
            .Setup(x => x.GetLatestRatesAsync(baseCurrency, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.GetLatestRates(baseCurrency);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedResponse);
    }

    [Fact]
    public async Task GetLatestRates_WithEmptyBaseCurrency_ReturnsBadRequest()
    {
        // Arrange
        var baseCurrency = "";

        // Act
        var result = await _controller.GetLatestRates(baseCurrency);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task GetLatestRates_WithWhitespaceBaseCurrency_ReturnsBadRequest()
    {
        // Arrange
        var baseCurrency = "   ";

        // Act
        var result = await _controller.GetLatestRates(baseCurrency);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task GetLatestRates_WhenServiceThrowsException_ReturnsInternalServerError()
    {
        // Arrange
        var baseCurrency = "EUR";
        _serviceMock
            .Setup(x => x.GetLatestRatesAsync(baseCurrency, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Service error"));

        // Act
        var result = await _controller.GetLatestRates(baseCurrency);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetLatestRates_WithDefaultParameter_UsesEUR()
    {
        // Arrange
        var expectedResponse = new ExchangeRateResponse
        {
            Base = "EUR",
            Date = DateTime.UtcNow.Date,
            Rates = new Dictionary<string, decimal> { { "USD", 1.10m } }
        };

        _serviceMock
            .Setup(x => x.GetLatestRatesAsync("EUR", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.GetLatestRates();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        _serviceMock.Verify(x => x.GetLatestRatesAsync("EUR", It.IsAny<CancellationToken>()), Times.Once);
    }
}
