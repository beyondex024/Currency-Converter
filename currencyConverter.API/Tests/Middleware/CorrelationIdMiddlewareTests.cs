using CurrencyConverter.API.Middleware;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Text;
using Xunit;

namespace CurrencyConverter.API.Tests.Middleware;

public class CorrelationIdMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenCorrelationIdHeaderExists_UsesProvidedCorrelationId()
    {
        // Arrange
        var correlationId = "test-correlation-id-123";
        var context = new DefaultHttpContext();
        context.Request.Headers["X-Correlation-Id"] = correlationId;

        var nextCalled = false;
        RequestDelegate next = (ctx) =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        };

        var middleware = new CorrelationIdMiddleware(next);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        nextCalled.Should().BeTrue();
        context.Items["CorrelationId"].Should().Be(correlationId);
        context.Response.Headers["X-Correlation-Id"].ToString().Should().Be(correlationId);
    }

    [Fact]
    public async Task InvokeAsync_WhenCorrelationIdHeaderMissing_GeneratesNewCorrelationId()
    {
        // Arrange
        var context = new DefaultHttpContext();

        RequestDelegate next = (ctx) => Task.CompletedTask;
        var middleware = new CorrelationIdMiddleware(next);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Items["CorrelationId"].Should().NotBeNull();
        context.Items["CorrelationId"].Should().BeOfType<string>();
        var correlationId = context.Items["CorrelationId"]!.ToString();
        Guid.TryParse(correlationId, out _).Should().BeTrue();
        context.Response.Headers["X-Correlation-Id"].ToString().Should().Be(correlationId);
    }

    [Fact]
    public async Task InvokeAsync_SetsCorrelationIdInResponseHeader()
    {
        // Arrange
        var correlationId = "custom-correlation-id";
        var context = new DefaultHttpContext();
        context.Request.Headers["X-Correlation-Id"] = correlationId;

        RequestDelegate next = (ctx) => Task.CompletedTask;
        var middleware = new CorrelationIdMiddleware(next);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.Headers["X-Correlation-Id"].ToString().Should().Be(correlationId);
    }
}
