using CurrencyConverter.API.Middleware;
using CurrencyConverter.API.Models.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;
using System.Text;
using System.Text.Json;
using Xunit;

namespace CurrencyConverter.API.Tests.Middleware;

public class ErrorHandlingMiddlewareTests
{
    private readonly Mock<ILogger<ErrorHandlingMiddleware>> _loggerMock;

    public ErrorHandlingMiddlewareTests()
    {
        _loggerMock = new Mock<ILogger<ErrorHandlingMiddleware>>();
    }

    [Fact]
    public async Task InvokeAsync_WithNoException_DoesNotHandleError()
    {
        // Arrange
        RequestDelegate next = (ctx) => Task.CompletedTask;
        var middleware = new ErrorHandlingMiddleware(next, _loggerMock.Object);
        var context = new DefaultHttpContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvokeAsync_WithCurrencyNotSupportedException_ReturnsBadRequest()
    {
        // Arrange
        RequestDelegate next = (ctx) => throw new CurrencyNotSupportedException("TRY");
        var middleware = new ErrorHandlingMiddleware(next, _loggerMock.Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        context.Response.ContentType.Should().Be("application/json");
        
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var reader = new StreamReader(context.Response.Body);
        var responseBody = await reader.ReadToEndAsync();
        var errorResponse = JsonSerializer.Deserialize<Dictionary<string, string>>(responseBody);
        errorResponse.Should().ContainKey("error");
    }

    [Fact]
    public async Task InvokeAsync_WithExternalApiException_ReturnsBadGateway()
    {
        // Arrange
        RequestDelegate next = (ctx) => throw new ExternalApiException("External API error");
        var middleware = new ErrorHandlingMiddleware(next, _loggerMock.Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.Should().Be((int)HttpStatusCode.BadGateway);
        context.Response.ContentType.Should().Be("application/json");
    }

    [Fact]
    public async Task InvokeAsync_WithExternalApiExceptionWithStatusCode_ReturnsThatStatusCode()
    {
        // Arrange
        RequestDelegate next = (ctx) => throw new ExternalApiException("Not Found", 404);
        var middleware = new ErrorHandlingMiddleware(next, _loggerMock.Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task InvokeAsync_WithArgumentException_ReturnsBadRequest()
    {
        // Arrange
        RequestDelegate next = (ctx) => throw new ArgumentException("Invalid argument");
        var middleware = new ErrorHandlingMiddleware(next, _loggerMock.Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        context.Response.ContentType.Should().Be("application/json");
    }

    [Fact]
    public async Task InvokeAsync_WithGenericException_ReturnsInternalServerError()
    {
        // Arrange
        RequestDelegate next = (ctx) => throw new Exception("Generic error");
        var middleware = new ErrorHandlingMiddleware(next, _loggerMock.Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        context.Response.ContentType.Should().Be("application/json");
        
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var reader = new StreamReader(context.Response.Body);
        var responseBody = await reader.ReadToEndAsync();
        var errorResponse = JsonSerializer.Deserialize<Dictionary<string, string>>(responseBody);
        errorResponse!["error"].Should().Be("An internal server error occurred.");
    }

    [Fact]
    public async Task InvokeAsync_LogsException()
    {
        // Arrange
        RequestDelegate next = (ctx) => throw new Exception("Test exception");
        var middleware = new ErrorHandlingMiddleware(next, _loggerMock.Object);
        var context = new DefaultHttpContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("An unhandled exception occurred")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
