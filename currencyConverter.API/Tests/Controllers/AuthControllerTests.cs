using CurrencyConverter.API.Configuration;
using CurrencyConverter.API.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CurrencyConverter.API.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly Mock<ILogger<AuthController>> _loggerMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _loggerMock = new Mock<ILogger<AuthController>>();

        // Create a real configuration object with JWT settings
        var configurationBuilder = new ConfigurationBuilder();
        configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "JwtSettings:SecretKey", "test-secret-key-that-is-at-least-32-characters-long-for-hmac-sha256" },
            { "JwtSettings:Issuer", "TestIssuer" },
            { "JwtSettings:Audience", "TestAudience" },
            { "JwtSettings:ExpirationMinutes", "60" }
        });
        
        _configurationMock = new Mock<IConfiguration>();
        var realConfiguration = configurationBuilder.Build();
        
        // Setup the mock to delegate to the real configuration
        _configurationMock.Setup(x => x.GetSection(It.IsAny<string>()))
            .Returns<string>(key => realConfiguration.GetSection(key));

        _controller = new AuthController(_configurationMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void Login_WithValidCredentials_ReturnsOkWithToken()
    {
        // Arrange
        var request = new AuthController.LoginRequest
        {
            Username = "testuser",
            Password = "password"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().NotBeNull();
        
        var response = okResult.Value;
        var tokenProperty = response!.GetType().GetProperty("token");
        tokenProperty.Should().NotBeNull();
        var tokenValue = tokenProperty!.GetValue(response);
        tokenValue.Should().NotBeNull();
        tokenValue!.ToString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Login_WithAdminUsername_ReturnsAdminRole()
    {
        // Arrange
        var request = new AuthController.LoginRequest
        {
            Username = "admin",
            Password = "password"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        var response = okResult!.Value;
        var roleProperty = response!.GetType().GetProperty("role");
        roleProperty!.GetValue(response).Should().Be("Admin");
    }

    [Fact]
    public void Login_WithNonAdminUsername_ReturnsUserRole()
    {
        // Arrange
        var request = new AuthController.LoginRequest
        {
            Username = "user",
            Password = "password"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        var response = okResult!.Value;
        var roleProperty = response!.GetType().GetProperty("role");
        roleProperty!.GetValue(response).Should().Be("User");
    }

    [Fact]
    public void Login_WithEmptyUsername_ReturnsUnauthorized()
    {
        // Arrange
        var request = new AuthController.LoginRequest
        {
            Username = "",
            Password = "password"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public void Login_WithEmptyPassword_ReturnsUnauthorized()
    {
        // Arrange
        var request = new AuthController.LoginRequest
        {
            Username = "user",
            Password = ""
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public void Login_WithNullUsername_ReturnsUnauthorized()
    {
        // Arrange
        var request = new AuthController.LoginRequest
        {
            Username = null!,
            Password = "password"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }
}
