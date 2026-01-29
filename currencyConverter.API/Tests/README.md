# Testing Guide

## Setup

The test project is located at `CurrencyConverter.API/Tests/` and uses:
- **xUnit** - Test framework
- **Moq** - Mocking library
- **FluentAssertions** - Assertion library
- **Coverlet** - Code coverage tool

## Running Tests

### Prerequisites
1. **Stop the running API** (if it's running) - The API process locks files and prevents building
2. Ensure all dependencies are restored

### Basic Test Execution

```bash
cd CurrencyConverter.API/Tests
dotnet test
```

### Run Tests with Coverage

```bash
cd CurrencyConverter.API/Tests
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover /p:CoverletOutput=./TestResults/coverage.opencover.xml
```

### Generate HTML Coverage Report

1. Install ReportGenerator (one-time):
```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

2. Generate report:
```bash
reportgenerator -reports:"CurrencyConverter.API/Tests/TestResults/coverage.opencover.xml" -targetdir:"CurrencyConverter.API/Tests/TestResults/CoverageReport" -reporttypes:Html
```

3. Open the report:
```bash
# Windows
start CurrencyConverter.API/Tests/TestResults/CoverageReport/index.html
```

## Test Structure

### Services Tests
- `Services/CurrencyConversionServiceTests.cs` - Tests currency conversion logic, excluded currencies, validation (7 tests)
- `Services/ExchangeRateServiceTests.cs` - Tests caching, provider calls (3 tests)
- `Services/HistoricalRatesServiceTests.cs` - Tests historical rates retrieval, pagination, validation (4 tests)

### Controllers Tests
- `Controllers/AuthControllerTests.cs` - Tests authentication, JWT token generation, role assignment (6 tests)
- `Controllers/ExchangeRatesControllerTests.cs` - Tests latest rates endpoint, validation, error handling (5 tests)
- `Controllers/CurrencyConversionControllerTests.cs` - Tests conversion endpoint, validation, error handling (7 tests)

### Middleware Tests
- `Middleware/CorrelationIdMiddlewareTests.cs` - Tests correlation ID generation and propagation (3 tests)
- `Middleware/RequestLoggingMiddlewareTests.cs` - Tests request logging, structured logging, error logging (4 tests)
- `Middleware/ErrorHandlingMiddlewareTests.cs` - Tests exception handling, status codes, error responses (7 tests)

## Current Test Coverage

- ✅ CurrencyConversionService - 7 test cases
- ✅ ExchangeRateService - 3 test cases
- ✅ HistoricalRatesService - 4 test cases
- ✅ AuthController - 6 test cases
- ✅ ExchangeRatesController - 5 test cases
- ✅ CurrencyConversionController - 7 test cases
- ✅ CorrelationIdMiddleware - 3 test cases
- ✅ RequestLoggingMiddleware - 4 test cases
- ✅ ErrorHandlingMiddleware - 7 test cases

**Total: 46 test cases**

## Next Steps

To achieve 90%+ coverage, additional tests needed:
- HistoricalRatesController tests
- Integration tests for FrankfurterProvider (external API interactions)
- More edge cases and boundary conditions

## Troubleshooting

### Error: "The type or namespace name 'Xunit' could not be found"
- **Solution**: The test files are being compiled against the wrong project. Ensure the `Tests` folder is excluded from the main project (see `CurrencyConverter.API.csproj`)

### Error: "File is locked by CurrencyConverter.API"
- **Solution**: Stop the running API process before building/running tests

### Error: "Could not copy CurrencyConverter.API.dll"
- **Solution**: The main API project needs to be built first. Run `dotnet build` in the `CurrencyConverter.API` directory (after stopping the running API)
