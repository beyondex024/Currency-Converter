using CurrencyConverter.API.Controllers.v1;
using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Models.Exceptions;
using CurrencyConverter.API.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CurrencyConverter.API.Tests.Controllers;

public class CurrencyConversionControllerTests
{
    private readonly Mock<ICurrencyConversionService> _serviceMock;
    private readonly Mock<ILogger<CurrencyConversionController>> _loggerMock;
    private readonly CurrencyConversionController _controller;

    public CurrencyConversionControllerTests()
    {
        _serviceMock = new Mock<ICurrencyConversionService>();
        _loggerMock = new Mock<ILogger<CurrencyConversionController>>();
        _controller = new CurrencyConversionController(_serviceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ConvertCurrency_WithValidRequest_ReturnsOk()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100m,
            SourceCurrency = "EUR",
            TargetCurrency = "USD"
        };

        var expectedResponse = new ConversionResponse
        {
            Amount = 100m,
            SourceCurrency = "EUR",
            TargetCurrency = "USD",
            ConvertedAmount = 110m,
            ExchangeRate = 1.10m,
            Date = DateTime.UtcNow.Date
        };

        _serviceMock
            .Setup(x => x.ConvertCurrencyAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.ConvertCurrency(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedResponse);
    }

    [Fact]
    public async Task ConvertCurrency_WithNullRequest_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.ConvertCurrency(null!);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ConvertCurrency_WithNegativeAmount_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = -100m,
            SourceCurrency = "EUR",
            TargetCurrency = "USD"
        };

        // Act
        var result = await _controller.ConvertCurrency(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ConvertCurrency_WithEmptySourceCurrency_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100m,
            SourceCurrency = "",
            TargetCurrency = "USD"
        };

        // Act
        var result = await _controller.ConvertCurrency(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ConvertCurrency_WithEmptyTargetCurrency_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100m,
            SourceCurrency = "EUR",
            TargetCurrency = ""
        };

        // Act
        var result = await _controller.ConvertCurrency(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ConvertCurrency_WithUnsupportedCurrency_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100m,
            SourceCurrency = "TRY",
            TargetCurrency = "USD"
        };

        _serviceMock
            .Setup(x => x.ConvertCurrencyAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new CurrencyNotSupportedException("TRY"));

        // Act
        var result = await _controller.ConvertCurrency(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult!.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task ConvertCurrency_WhenServiceThrowsException_ReturnsInternalServerError()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Amount = 100m,
            SourceCurrency = "EUR",
            TargetCurrency = "USD"
        };

        _serviceMock
            .Setup(x => x.ConvertCurrencyAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Service error"));

        // Act
        var result = await _controller.ConvertCurrency(request);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }
}
