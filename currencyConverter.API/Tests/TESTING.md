# Testing Guide

## Backend Tests

### Running Tests

```bash
cd CurrencyConverter.API/Tests
dotnet test
```

### Running Tests with Coverage

```bash
cd CurrencyConverter.API/Tests
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover /p:CoverletOutput=./TestResults/coverage.opencover.xml
```

### Generating Coverage Report

Install ReportGenerator:
```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

Generate HTML report:
```bash
reportgenerator -reports:"CurrencyConverter.API/Tests/TestResults/coverage.opencover.xml" -targetdir:"CurrencyConverter.API/Tests/TestResults/CoverageReport" -reporttypes:Html
```

## Test Structure

- **Services Tests**: `Services/` - Unit tests for business logic services
- **Controllers Tests**: `Controllers/` - Unit tests for API controllers
- **Middleware Tests**: `Middleware/` - Unit tests for middleware components
- **Integration Tests**: `Integration/` - Integration tests for external API interactions

## Frontend Tests

### Running Tests

```bash
cd currency-converter-frontend
npm test
```

### Running Tests with Coverage

```bash
cd currency-converter-frontend
npm test -- --coverage
```

### Running Tests in UI Mode

```bash
cd currency-converter-frontend
npm run test:ui
```
