# Currency Converter Platform

A full-stack currency conversion platform with ASP.NET Core backend API and React frontend, demonstrating scalable architecture, resilience, security, observability, and performance optimization.

## Overview

This project implements a production-ready currency conversion platform with the following key features:

- **Backend API**: ASP.NET Core 8.0 with RESTful endpoints, JWT authentication, rate limiting, and comprehensive error handling
- **Frontend**: React 18+ with TypeScript, modern UI/UX, and responsive design
- **Resilience**: Retry policies, circuit breakers, and timeout handling via Polly
- **Observability**: Structured logging with Serilog, correlation IDs, and request/response tracking
- **Performance**: Caching, connection pooling, response compression, and parallel API calls
- **Security**: JWT authentication, role-based access control (RBAC), and API rate limiting
- **Testing**: Comprehensive unit and integration tests for both backend and frontend
- **Deployment**: Multi-environment support (Dev/Test/Prod), API versioning, and CI/CD pipeline configurations

## Table of Contents

- [Architecture Overview](#architecture-overview)
- [Setup Instructions](#setup-instructions)
- [API Endpoints](#api-endpoints)
- [Features](#features)
- [AI Usage Explanation](#ai-usage-explanation)
- [Assumptions & Trade-offs](#assumptions--trade-offs)
- [Potential Future Improvements](#potential-future-improvements)
- [Configuration](#configuration)
- [Security Considerations](#security-considerations)
- [Observability](#observability)
- [Testing Strategy](#testing-strategy)
- [Deployment](#deployment)
- [Troubleshooting](#troubleshooting)

## Architecture Overview

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    React Frontend (TypeScript)               │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │   HomePage   │  │ LatestRates  │  │ Historical   │      │
│  │  (Convert)   │  │     Page     │  │    Rates     │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
│         │                  │                  │             │
│         └──────────────────┼──────────────────┘             │
│                            │                                │
│                    ┌───────▼────────┐                       │
│                    │  API Client     │                       │
│                    │  (Axios)        │                       │
│                    └───────┬────────┘                       │
└────────────────────────────┼────────────────────────────────┘
                             │ HTTPS/JWT
                             │
┌────────────────────────────▼────────────────────────────────┐
│              ASP.NET Core 8.0 API Gateway                   │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  Middleware Pipeline                                   │ │
│  │  • CorrelationIdMiddleware                             │ │
│  │  • RequestLoggingMiddleware                            │ │
│  │  • ErrorHandlingMiddleware                             │ │
│  │  • Rate Limiting (AspNetCoreRateLimit)                 │ │
│  │  • JWT Authentication                                  │ │
│  │  • Response Compression                                │ │
│  └────────────────────────────────────────────────────────┘ │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  API Controllers (v1)                                  │ │
│  │  • AuthController                                      │ │
│  │  • ExchangeRatesController                             │ │
│  │  • CurrencyConversionController                        │ │
│  │  • HistoricalRatesController                           │ │
│  └────────────────────────────────────────────────────────┘ │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  Application Services                                  │ │
│  │  • ExchangeRateService (with caching)                  │ │
│  │  • CurrencyConversionService                          │ │
│  │  • HistoricalRatesService (optimized pagination)       │ │
│  └────────────────────────────────────────────────────────┘ │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  Provider Pattern                                      │ │
│  │  • ExchangeRateProviderFactory                         │ │
│  │  • IExchangeRateProvider                               │ │
│  │  • FrankfurterProvider (current implementation)        │ │
│  └────────────────────────────────────────────────────────┘ │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  Resilience Layer (Polly)                              │ │
│  │  • Retry Policy (exponential backoff, 2 retries)      │ │
│  │  • Circuit Breaker (5 failures threshold)             │ │
│  │  • Timeout Policy (8 seconds)                         │ │
│  └────────────────────────────────────────────────────────┘ │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  Caching Layer                                         │ │
│  │  • IMemoryCache (in-memory, configurable TTL)          │ │
│  │  • Historical rates cached indefinitely                │ │
│  │  • Latest rates cached for 60 minutes                 │ │
│  └────────────────────────────────────────────────────────┘ │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  Observability                                         │ │
│  │  • Serilog (structured logging)                        │ │
│  │  • Correlation IDs (per request)                       │ │
│  │  • Request/Response logging                           │ │
│  │  • Performance metrics                                 │ │
│  └────────────────────────────────────────────────────────┘ │
└────────────────────────────┬─────────────────────────────────┘
                             │ HTTP/HTTPS
                             │ (Connection Pooling, Keep-Alive)
                             │
                    ┌────────▼────────┐
                    │ Frankfurter API │
                    │  (External)     │
                    └─────────────────┘
```

### Key Design Principles

1. **Separation of Concerns**: Clear separation between controllers, services, and providers
2. **Dependency Injection**: Loose coupling through interfaces and DI container
3. **Provider Pattern**: Extensible design for multiple exchange rate providers
4. **Resilience First**: Retry, circuit breaker, and timeout policies for external API calls
5. **Stateless Design**: No server-side sessions, enabling horizontal scaling
6. **API Versioning**: URL-based versioning (`/api/v1/...`) for backward compatibility
7. **Observability**: Comprehensive logging, correlation IDs, and request tracking
8. **Security by Design**: JWT authentication, RBAC, and rate limiting from the start

### Technology Stack

**Backend:**
- ASP.NET Core 8.0 (Web API)
- Polly (Resilience patterns: retry, circuit breaker, timeout)
- Serilog (Structured logging with file and console outputs)
- JWT Bearer Authentication
- AspNetCoreRateLimit (Rate limiting)
- Swagger/OpenAPI (API documentation)
- Response Compression (Brotli & Gzip)
- IMemoryCache (In-memory caching)
- xUnit, Moq, FluentAssertions (Testing)

**Frontend:**
- React 18+ with TypeScript
- React Router DOM (routing)
- Axios (HTTP client with interceptors)
- React Query / TanStack Query (data fetching, caching, background refetching)
- React Hook Form (form handling)
- Zod (schema validation)
- Vite (build tool and dev server)
- Vitest, React Testing Library (Testing)

**Performance Optimizations:**
- HTTP connection pooling (20 connections per server)
- Response compression (Brotli & Gzip)
- Parallel API calls with concurrency limits (20 concurrent requests)
- Pagination-first approach (only fetch needed data)
- Optimized cache checking (cache-first strategy)
- JSON serialization optimization

### Project Structure

```
CurrencyConverter.API/
├── Controllers/
│   ├── v1/                      # Versioned API controllers
│   │   ├── ExchangeRatesController.cs
│   │   ├── CurrencyConversionController.cs
│   │   └── HistoricalRatesController.cs
│   ├── AuthController.cs        # Authentication endpoint
│   └── HomeController.cs       # Root redirect to Swagger
├── Services/
│   ├── Interfaces/              # Service contracts
│   │   ├── IExchangeRateService.cs
│   │   ├── ICurrencyConversionService.cs
│   │   ├── IHistoricalRatesService.cs
│   │   └── IExchangeRateProvider.cs
│   ├── Providers/               # Exchange rate providers
│   │   ├── FrankfurterProvider.cs
│   │   └── ExchangeRateProviderFactory.cs
│   ├── ExchangeRateService.cs
│   ├── CurrencyConversionService.cs
│   └── HistoricalRatesService.cs
├── Models/
│   ├── DTOs/                    # Data transfer objects
│   │   ├── ExchangeRateResponse.cs
│   │   ├── ConversionRequest.cs
│   │   ├── ConversionResponse.cs
│   │   ├── HistoricalRatesRequest.cs
│   │   ├── HistoricalRatesResponse.cs
│   │   ├── FrankfurterResponse.cs
│   │   └── FrankfurterHistoricalResponse.cs
│   └── Exceptions/              # Custom exceptions
│       ├── CurrencyNotSupportedException.cs
│       └── ExternalApiException.cs
├── Middleware/                  # Custom middleware
│   ├── CorrelationIdMiddleware.cs
│   ├── RequestLoggingMiddleware.cs
│   └── ErrorHandlingMiddleware.cs
├── Policies/                    # Resilience policies (Polly)
│   └── ResiliencePolicies.cs
├── Configuration/               # Configuration classes
│   └── JwtSettings.cs
├── Attributes/                  # Custom attributes
│   └── AuthorizeRolesAttribute.cs
└── Program.cs                   # Application entry point

currency-converter-frontend/
├── src/
│   ├── components/              # React components
│   │   ├── common/             # Reusable components
│   │   │   ├── LoadingSpinner.tsx
│   │   │   ├── ErrorMessage.tsx
│   │   │   └── Pagination.tsx
│   │   ├── conversion/          # Conversion form
│   │   │   └── ConversionForm.tsx
│   │   ├── rates/              # Latest rates display
│   │   │   └── LatestRates.tsx
│   │   ├── historical/         # Historical rates table
│   │   │   └── HistoricalRates.tsx
│   │   └── Navigation.tsx       # Navigation bar
│   ├── pages/                  # Page components
│   │   ├── HomePage.tsx
│   │   ├── LatestRatesPage.tsx
│   │   ├── HistoricalRatesPage.tsx
│   │   └── LoginPage.tsx
│   ├── services/               # API client services
│   │   └── api/
│   │       ├── client.ts       # Axios instance with interceptors
│   │       ├── authApi.ts
│   │       ├── exchangeRatesApi.ts
│   │       ├── conversionApi.ts
│   │       └── historicalRatesApi.ts
│   ├── hooks/                  # Custom React hooks
│   │   ├── useAuth.ts
│   │   ├── useCurrencyConversion.ts
│   │   ├── useExchangeRates.ts
│   │   └── useHistoricalRates.ts
│   ├── types/                  # TypeScript types
│   │   └── api.types.ts
│   ├── utils/                  # Utility functions
│   │   ├── constants.ts
│   │   └── formatters.ts
│   ├── App.tsx                 # Main app component
│   └── main.tsx                # Entry point
├── vite.config.ts              # Vite configuration
└── package.json
```

## Setup Instructions

### Prerequisites

- **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+ and npm** - [Download](https://nodejs.org/)
- **Git** - [Download](https://git-scm.com/)
- **(Optional) Docker and Docker Compose** - For containerized deployment

### Backend Setup

1. **Navigate to the API directory:**
   ```bash
   cd CurrencyConverter.API
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Review configuration** (`appsettings.json`):
   - JWT secret key is pre-configured for development
   - **Important**: Change the JWT secret key for production
   - Exchange rate provider settings (Frankfurter API)
   - Cache and resilience policy settings

4. **Run the API:**
   ```bash
   dotnet run
   ```

   The API will be available at:
   - **HTTP**: `http://localhost:5000`
   - **HTTPS**: `https://localhost:5001` (if configured)
   - **Swagger UI**: `http://localhost:5000/swagger` (available in all environments)

5. **Verify the API is running:**
   - Open `http://localhost:5000/swagger` in your browser
   - You should see the Swagger UI with all available endpoints

**Note:** The API runs on HTTP by default. For HTTPS, configure it in `launchSettings.json` or use the `--urls` parameter.

### Frontend Setup

1. **Navigate to the frontend directory:**
   ```bash
   cd currency-converter-frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Configure API endpoint** (if needed):
   The frontend is pre-configured to use `http://localhost:5000` as the API base URL. If your API runs on a different port, update `vite.config.ts`:
   ```typescript
   proxy: {
     '/api': {
       target: 'http://localhost:5000',
       changeOrigin: true
     }
   }
   ```

4. **Run the development server:**

   **Option 1 (Recommended for Windows):**
   ```bash
   npm run dev -- --host 0.0.0.0 --port 3000
   ```
   The frontend will be available at `http://localhost:3000`

   **Option 2 (Default Vite port):**
   ```bash
   npm run dev
   ```
   The frontend will be available at `http://localhost:5173`

   **Note:** If you encounter "connection refused" errors on Windows, use Option 1 with `--host 0.0.0.0` to bind to all network interfaces.

5. **Access the application:**
   - Open `http://localhost:3000` (or `http://localhost:5173`) in your browser
   - You'll be redirected to the login page
   - Use any username/password (e.g., `admin/admin` for admin role)

### Running Tests

#### Backend Tests

1. **Navigate to the Tests directory:**
   ```bash
   cd CurrencyConverter.API/Tests
   ```

2. **Run all tests:**
   ```bash
   dotnet test
   ```

3. **Run tests with coverage:**
   ```bash
   dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
   ```

4. **View test results:**
   - Test results are displayed in the terminal
   - Coverage reports are generated in `TestResults/` directory

For more details, see `CurrencyConverter.API/Tests/README.md`.

#### Frontend Tests

1. **Navigate to the frontend directory:**
   ```bash
   cd currency-converter-frontend
   ```

2. **Run all tests:**
   ```bash
   npm test
   ```

3. **Run tests with coverage:**
   ```bash
   npm run test:coverage
   ```

4. **Run tests in watch mode:**
   ```bash
   npm test -- --watch
   ```

5. **Run tests with UI:**
   ```bash
   npm run test:ui
   ```

For more details, see `currency-converter-frontend/src/test/README.md`.

### Quick Start (Both Services)

**Terminal 1 - Backend:**
```bash
cd CurrencyConverter.API
dotnet run
```

**Terminal 2 - Frontend:**
```bash
cd currency-converter-frontend
npm run dev -- --host 0.0.0.0 --port 3000
```

Then:
1. Open `http://localhost:3000` in your browser
2. Login with any credentials (e.g., `admin/admin`)
3. Start using the currency converter!

## API Endpoints

### Authentication

- **`POST /api/auth/login`** - Login and get JWT token
  - **Body:**
    ```json
    {
      "username": "admin",
      "password": "admin"
    }
    ```
  - **Response:**
    ```json
    {
      "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
      "username": "admin",
      "role": "Admin",
      "expiresIn": 3600
    }
    ```
  - **Note:** Any username/password combination works for demo purposes. The role is determined by the username (admin = Admin, others = User).

### Exchange Rates

- **`GET /api/v1/exchangerates/latest?baseCurrency=EUR`** - Get latest exchange rates
  - **Requires:** JWT Bearer token
  - **Query Parameters:**
    - `baseCurrency` (optional, default: EUR) - Base currency code
  - **Response:** Latest exchange rates for the base currency
  - **Caching:** Results are cached for 60 minutes

### Currency Conversion

- **`POST /api/v1/currency/convert`** - Convert currency
  - **Requires:** JWT Bearer token
  - **Body:**
    ```json
    {
      "amount": 100,
      "sourceCurrency": "USD",
      "targetCurrency": "EUR"
    }
    ```
  - **Response:**
    ```json
    {
      "amount": 100,
      "sourceCurrency": "USD",
      "targetCurrency": "EUR",
      "convertedAmount": 92.50,
      "exchangeRate": 0.9250,
      "date": "2024-01-15T00:00:00Z"
    }
    ```
  - **Validation:** 
    - TRY, PLN, THB, and MXN are excluded and will return `400 Bad Request`
    - Source and target currencies must be different
    - Amount must be positive

### Historical Rates

- **`GET /api/v1/exchangerates/historical?baseCurrency=EUR&startDate=2024-01-01&endDate=2024-01-31&page=1&pageSize=5`** - Get historical rates
  - **Requires:** JWT Bearer token
  - **Query Parameters:**
    - `baseCurrency` (optional, default: EUR) - Base currency code
    - `startDate` (optional, default: 30 days ago) - Start date (yyyy-MM-dd)
    - `endDate` (optional, default: today) - End date (yyyy-MM-dd)
    - `page` (optional, default: 1) - Page number
    - `pageSize` (optional, default: 5) - Items per page (supported: 5, 10, 20, 50, max: 100)
  - **Response:** Paginated historical exchange rates
  - **Performance:** 
    - Only fetches dates needed for the current page
    - Parallel fetching with 20 concurrent requests
    - Cached indefinitely (historical data doesn't change)

## Features

### Backend Features

✅ **Latest Exchange Rates Endpoint**
- Real-time exchange rates from Frankfurter API
- Configurable base currency
- Caching (60 minutes TTL)
- Resilience policies (retry, circuit breaker, timeout)

✅ **Currency Conversion**
- Single currency conversion
- Exchange rate calculation
- Excluded currency validation (TRY, PLN, THB, MXN)
- Input validation

✅ **Historical Exchange Rates**
- Date range selection
- Pagination support (default: 5 items per page)
- Optimized fetching (only requested dates)
- Parallel API calls (20 concurrent)
- Cache-first strategy

✅ **Resilience & Performance**
- Retry policies with exponential backoff (2 retries)
- Circuit breaker pattern (5 failure threshold)
- Timeout handling (8 seconds)
- HTTP connection pooling (20 connections per server)
- Response compression (Brotli & Gzip)
- Optimized JSON serialization

✅ **Security**
- JWT authentication
- Role-based access control (Admin/User)
- Rate limiting (200 requests/minute per IP)
- CORS configuration
- Input validation and sanitization

✅ **Observability**
- Structured logging with Serilog
- Correlation IDs for request tracking
- Request/response logging middleware
- Performance metrics (response time)
- Log levels: Debug, Information, Warning, Error, Fatal

✅ **API Features**
- API versioning (v1)
- Swagger/OpenAPI documentation
- Error handling middleware
- Comprehensive error messages

### Frontend Features

✅ **Currency Conversion Form**
- Real-time conversion
- Form validation (Zod)
- Error handling
- Loading states
- Success feedback with detailed results

✅ **Latest Exchange Rates Display**
- Grid layout with currency cards
- Base currency selector
- Refresh functionality
- Responsive design
- Hover effects and animations

✅ **Historical Rates View**
- Interactive table with sticky headers
- Date range selector
- Pagination controls
- Rows per page selector (5, 10, 20, 50)
- Horizontal scrolling for many currencies
- User-friendly UI with icons and badges

✅ **User Experience**
- Modern, intuitive UI design
- Responsive layout (mobile-friendly)
- Loading spinners
- Error messages with dismiss functionality
- Smooth animations and transitions
- User info display in navigation
- Logout functionality

✅ **Technical Features**
- TypeScript for type safety
- React Query for data fetching and caching
- React Hook Form for form handling
- Axios with interceptors
- React Router for navigation
- Protected routes

## AI Usage Explanation

### How AI Was Used in This Project

This project extensively utilized AI assistance (Claude/Anthropic AI via Cursor) throughout the development lifecycle.

#### 1. **Initial Design & Architecture** (AI-Assisted)
- **Architecture Design**,
 suggesting:
  - Provider pattern for extensibility
  - Resilience patterns (Polly)
  - Observability approach (Serilog, correlation IDs)
  - API versioning strategy
  - Frontend architecture with React Query

- **Pattern Selection**: AI suggested appropriate design patterns:
  - Factory pattern for exchange rate providers
  - Dependency injection structure
  - Middleware pipeline design
  - Service layer abstraction

#### 2. **Code Generation** (AI-Generated)
AI generated significant portions of boilerplate and implementation code:

- **Project Structure**: Initial project setup, folder structure, and configuration files
- **Service Interfaces**: `IExchangeRateService`, `ICurrencyConversionService`, `IHistoricalRatesService`, `IExchangeRateProvider`
- **Service Implementations**: Core business logic for all services
- **Controllers**: All API controllers with proper routing and validation
- **Middleware**: CorrelationIdMiddleware, RequestLoggingMiddleware, ErrorHandlingMiddleware
- **DTOs**: All data transfer objects and response models
- **Frontend Components**: React components, hooks, and API clients
- **Configuration**: Dependency injection setup, JWT configuration, rate limiting setup

#### 3. **Pattern Implementation** (AI-Suggested & Implemented)
- **Provider Pattern**: AI suggested and implemented the extensible provider system
- **Polly Resilience Policies**: Retry, circuit breaker, and timeout policies
- **Serilog Structured Logging**: Configuration and usage patterns
- **JWT Authentication**: Complete authentication setup
- **React Query Integration**: Data fetching patterns and cache management
- **Form Validation**: Zod schema validation patterns

#### 4. **Refactoring & Optimization** (AI-Assisted)
AI assisted in multiple refactoring iterations:

- **Code Organization**: Restructuring for better maintainability
- **Error Handling**: Comprehensive exception handling
- **Performance Optimization**:
  - Parallel fetching for historical rates
  - Cache-first strategy
  - HTTP connection pooling
  - Response compression
  - Pagination-first approach
- **UI/UX Improvements**: Multiple iterations of UI enhancements
- **Code Cleanup**: Removing redundant code, improving readability

#### 5. **Bug Fixes & Troubleshooting** (AI-Assisted)
- **Route Mismatches**: Fixed API route inconsistencies between frontend and backend
- **Rate Limiting Issues**: Resolved AspNetCoreRateLimit configuration problems
- **Frontend Connection Issues**: Fixed Vite dev server binding on Windows
- **CORS Configuration**: Resolved cross-origin issues
- **Swagger Configuration**: Fixed Swagger availability in all environments

### Manual Validation & Changes

While AI generated significant code, all output was carefully reviewed and manually validated:

#### 1. **Security Review** (Manual)
- **JWT Implementation**: Manually reviewed JWT token generation, validation, and expiration
- **Rate Limiting**: Validated rate limiting configuration and thresholds
- **Authentication Middleware Order**: Ensured proper middleware pipeline order
- **Input Validation**: Verified all input validation and sanitization
- **CORS Configuration**: Reviewed and adjusted CORS settings for security

#### 2. **Business Logic Validation** (Manual)
- **Currency Exclusion**: Manually verified the exclusion logic for TRY, PLN, THB, MXN
- **Conversion Calculations**: Validated exchange rate calculations and rounding
- **Pagination Logic**: Reviewed pagination implementation for correctness
- **Date Range Validation**: Ensured proper date range handling and validation
- **Error Messages**: Reviewed and improved error messages for clarity

#### 3. **Configuration Review** (Manual)
- **Cache TTL Values**: Adjusted cache expiration times based on requirements
- **Resilience Policy Parameters**: Tuned retry counts, circuit breaker thresholds, and timeouts
- **API Versioning**: Verified API versioning setup and routing
- **Logging Configuration**: Reviewed and adjusted log levels and outputs
- **Performance Settings**: Optimized HTTP client settings, connection pooling, and compression

#### 4. **Code Quality** (Manual)
- **Code Review**: All AI-generated code was reviewed for:
  - Correctness and completeness
  - Best practices adherence
  - Performance implications
  - Maintainability
- **Refactoring**: Multiple manual refactoring passes for:
  - Code organization
  - Naming conventions
  - Code duplication removal
  - Performance optimization

#### 5. **Testing & Validation** (Manual)
- **API Testing**: Manually tested all endpoints via Swagger and cURL
- **Frontend Testing**: Tested all user flows and edge cases
- **Integration Testing**: Verified frontend-backend integration
- **Performance Testing**: Validated performance optimizations
- **Error Scenario Testing**: Tested error handling and edge cases

### What Was NOT Blindly Accepted

Critical decisions and implementations were not blindly accepted from AI:

1. **Architecture Decisions**: All architectural patterns were reviewed against:
   - Project requirements
   - Industry best practices
   - Scalability considerations
   - Maintainability concerns

2. **Security Implementation**: Security-related code was carefully reviewed:
   - JWT token handling
   - Authentication flow
   - Rate limiting configuration
   - Input validation
   - CORS settings

3. **External API Integration**: Frankfurter API integration was validated:
   - Against actual API documentation
   - Error handling scenarios
   - Rate limiting considerations
   - Response format validation

4. **Performance Optimizations**: All performance changes were validated:
   - Through actual testing
   - Performance impact assessment
   - Trade-off analysis
   - Resource usage considerations

5. **UI/UX Decisions**: Frontend changes were reviewed for:
   - User experience quality
   - Accessibility considerations
   - Responsive design
   - Visual consistency

6. **Configuration Values**: All default values were:
   - Validated against requirements
   - Adjusted based on testing
   - Documented with rationale
   - Reviewed for production readiness

### AI Contribution Summary

- **Estimated AI Contribution**: ~60-70% of initial code generation
- **Manual Contribution**: ~30-40% of code (critical logic, security, validation, optimization)
- **Review & Refinement**: 100% of code was manually reviewed and refined
- **Architecture Decisions**: Collaborative (AI suggestions + manual decisions)
- **Final Implementation**: All code reflects manual validation and refinement

## Assumptions & Trade-offs

### Assumptions

1. **External API Reliability**
   - Assumed Frankfurter API is reliable and available
   - Assumed API response times are acceptable
   - Assumed API rate limits are sufficient for the use case

2. **User Requirements**
   - Single currency conversion at a time (not batch operations)
   - Historical data pagination is acceptable (users don't need all data at once)
   - Date range selection is sufficient (no need for complex filtering)

3. **Authentication**
   - Simple demo authentication (any username/password works)
   - Production would require proper user database and password hashing
   - JWT tokens are sufficient for session management

4. **Deployment**
   - ✅ Multiple environment support (Dev/Test/Prod) implemented
   - ✅ API versioning (v1) implemented
   - ✅ Stateless API design supports horizontal scaling
   - ✅ CI/CD pipeline configurations provided (GitHub Actions, Azure DevOps)
   - In-memory cache is sufficient for single-instance scenarios
   - Redis can be enabled for distributed caching when scaling horizontally

5. **Data Requirements**
   - Historical exchange rates don't change (can be cached indefinitely)
   - Latest rates change frequently (60-minute cache TTL)
   - Excluded currencies (TRY, PLN, THB, MXN) are business requirements

6. **Performance**
   - Network latency to Frankfurter API is acceptable
   - Parallel API calls improve performance for historical data
   - Response compression reduces bandwidth usage

### Trade-offs

#### 1. **Caching Strategy**

**Chosen:** In-memory caching (IMemoryCache)

**Trade-offs:**
- ✅ **Pros**: Simple, fast, no external dependencies, sufficient for single-instance
- ❌ **Cons**: Not shared across instances, lost on restart, memory usage

**Alternative Considered:** Redis for distributed caching
- Would enable horizontal scaling
- Adds infrastructure complexity
- Requires additional setup and maintenance

**Decision Rationale:** Chosen for simplicity and sufficiency for current requirements. Redis can be added later if scaling is needed.

#### 2. **Authentication**

**Chosen:** Simple demo authentication (any credentials work)

**Trade-offs:**
- ✅ **Pros**: Quick to implement, sufficient for demo, no database required
- ❌ **Cons**: Not production-ready, no password security, no user management

**Alternative Considered:** Full user database with password hashing
- Would be production-ready
- Requires database setup
- More complex implementation

**Decision Rationale:** Chosen for demo purposes. Production would require proper user management system.

#### 3. **Error Handling**

**Chosen:** Comprehensive but pragmatic error handling

**Trade-offs:**
- ✅ **Pros**: Good user experience, informative error messages, proper HTTP status codes
- ❌ **Cons**: Some edge cases may not be fully covered, error messages could be more detailed

**Alternative Considered:** Extremely detailed error handling for all scenarios
- Would cover all edge cases
- More development time
- Potentially verbose error messages

**Decision Rationale:** Balanced approach - covers common scenarios with clear messages, sufficient for MVP.

#### 4. **Performance vs. Resource Usage**

**Chosen:** Optimized for performance with reasonable resource usage

**Trade-offs:**
- ✅ **Pros**: Fast response times, good user experience, efficient API usage
- ❌ **Cons**: Higher memory usage (caching), more concurrent connections

**Specific Trade-offs:**
- **Connection Pooling (20 connections)**: Faster but uses more resources
- **Parallel Fetching (20 concurrent)**: Faster but higher API load
- **Response Compression**: Smaller payloads but CPU usage
- **Caching**: Faster responses but memory usage

**Decision Rationale:** Performance is prioritized for better user experience. Resource usage is within acceptable limits.

#### 5. **Testing Coverage**

**Chosen:** Focus on critical paths and manual testing

**Trade-offs:**
- ✅ **Pros**: Faster development, covers critical functionality
- ❌ **Cons**: Not comprehensive automated test coverage

**Alternative Considered:** 90%+ automated test coverage
- Would provide comprehensive coverage
- Requires significant development time
- Better long-term maintainability

**Decision Rationale:** Manual testing covers critical paths for MVP. Comprehensive test suite is planned for future phases.

#### 6. **UI Complexity**

**Chosen:** Modern, user-friendly UI with animations and responsive design

**Trade-offs:**
- ✅ **Pros**: Excellent user experience, professional appearance, accessible
- ❌ **Cons**: More CSS, slightly larger bundle size, more development time

**Alternative Considered:** Minimal, functional UI
- Faster to implement
- Smaller bundle
- Less polished appearance

**Decision Rationale:** User experience is prioritized. Modern UI demonstrates attention to detail and professionalism.

#### 7. **API Versioning**

**Chosen:** URL-based versioning (`/api/v1/...`)

**Trade-offs:**
- ✅ **Pros**: Clear versioning, easy to understand, supports multiple versions
- ❌ **Cons**: URL changes between versions, more routing complexity

**Alternative Considered:** Header-based versioning
- Cleaner URLs
- Less obvious to users
- More complex implementation

**Decision Rationale:** URL-based versioning is more explicit and easier to work with for API consumers.

#### 8. **Historical Data Fetching**

**Chosen:** Pagination-first approach with parallel fetching

**Trade-offs:**
- ✅ **Pros**: Fast for paginated requests, efficient API usage, good user experience
- ❌ **Cons**: Multiple API calls for different pages, requires pagination logic

**Alternative Considered:** Fetch all data, paginate in memory
- Simpler implementation
- Slower initial load
- Higher memory usage
- Poor scalability

**Decision Rationale:** Pagination-first is more scalable and provides better performance for large date ranges.

## Potential Future Improvements

### Short-Term Enhancements (Next Sprint)

1. **Comprehensive Test Suite**
   - [x] Unit tests for all services (target: 90%+ coverage) - ✅ Implemented
   - [x] Unit tests for controllers - ✅ Implemented
   - [x] Unit tests for middleware - ✅ Implemented
   - [x] Frontend component tests with React Testing Library - ✅ Implemented
   - [x] Frontend integration tests for key flows - ✅ Implemented
   - [ ] E2E tests for critical user flows (Cypress/Playwright)
   - [ ] Performance/load testing
   - [ ] Integration tests for external API interactions (FrankfurterProvider)

2. **Enhanced Caching**
   - [ ] Redis integration for distributed caching
   - [ ] Cache warming strategies
   - [ ] Cache invalidation policies
   - [ ] Cache hit/miss metrics

3. **Improved Error Handling**
   - [ ] More detailed error messages
   - [ ] Error codes for programmatic handling
   - [ ] Retry strategies for failed requests
   - [ ] Error recovery mechanisms

4. **Documentation**
   - [ ] API documentation improvements
   - [ ] Code comments and XML documentation
   - [ ] Architecture decision records (ADRs)
   - [ ] Deployment guides

### Medium-Term Enhancements (Next Quarter)

5. **Multiple Exchange Rate Providers**
   - [ ] Provider abstraction for easy switching
   - [ ] Fallback mechanism (if primary provider fails)
   - [ ] Provider comparison and selection
   - [ ] Rate aggregation from multiple sources

6. **Advanced Features**
   - [ ] Batch currency conversion
   - [ ] User conversion history
   - [ ] Favorites/watchlist functionality
   - [ ] Currency alerts (rate thresholds)
   - [ ] Export functionality (CSV, PDF)

7. **Performance Optimizations**
   - [ ] Database for user data (instead of in-memory)
   - [ ] Query optimization
   - [ ] CDN for static assets
   - [ ] API response caching at edge
   - [ ] Database indexing strategies

8. **Monitoring & Observability**
   - [ ] Application Performance Monitoring (APM)
   - [ ] Distributed tracing
   - [ ] Health check endpoints
   - [ ] Metrics dashboard (Prometheus/Grafana)
   - [ ] Alerting system

### Long-Term Enhancements (Future)

9. **Real-Time Features**
   - [ ] WebSocket support for real-time rate updates
   - [ ] Server-Sent Events (SSE) for live data
   - [ ] Push notifications for rate alerts

10. **Mobile Application**
    - [ ] React Native mobile app
    - [ ] Native iOS/Android apps
    - [ ] Offline functionality
    - [ ] Mobile-optimized UI

11. **Advanced Analytics**
    - [ ] Currency trend analysis
    - [ ] Historical data visualization
    - [ ] Predictive analytics
    - [ ] Custom reports and dashboards

12. **API Enhancements**
    - [ ] GraphQL API option
    - [ ] Webhook support
    - [ ] API key management
    - [ ] Rate limit customization per user
    - [ ] API usage analytics

13. **Internationalization**
    - [ ] Multi-language support
    - [ ] Localized currency formatting
    - [ ] Regional exchange rate preferences
    - [ ] Timezone handling

14. **Security Enhancements**
    - [ ] OAuth2/OpenID Connect integration
    - [ ] Two-factor authentication (2FA)
    - [ ] API key rotation
    - [ ] Security audit logging
    - [ ] Penetration testing

15. **DevOps & Infrastructure**
    - [x] CI/CD pipeline (GitHub Actions, Azure DevOps) - ✅ Implemented
    - [ ] Kubernetes deployment
    - [ ] Auto-scaling configuration
    - [ ] Blue-green deployment
    - [ ] Infrastructure as Code (Terraform)

16. **Data & Analytics**
    - [ ] User behavior analytics
    - [ ] Conversion pattern analysis
    - [ ] A/B testing framework
    - [ ] Business intelligence integration

## Configuration

### Backend Configuration (`appsettings.json`)

```json
{
  "ExchangeRateProvider": {
    "Provider": "Frankfurter",
    "BaseUrl": "https://api.frankfurter.app",
    "TimeoutSeconds": 8
  },
  "CacheSettings": {
    "LatestRatesCacheMinutes": 60,
    "UseRedis": false,
    "RedisConnectionString": ""
  },
  "Resilience": {
    "RetryCount": 2,
    "CircuitBreakerFailureThreshold": 5,
    "CircuitBreakerDurationSeconds": 30
  },
  "JwtSettings": {
    "SecretKey": "YourSecretKeyHere-MustBeChangedInProduction",
    "Issuer": "CurrencyConverterAPI",
    "Audience": "CurrencyConverterClient",
    "ExpirationMinutes": 60
  },
  "RateLimitSettings": {
    "RequestsPerMinute": 100,
    "RequestsPerMinutePerIp": 200
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    }
  }
}
```

### Frontend Configuration

The frontend uses Vite's proxy configuration in `vite.config.ts`:

```typescript
server: {
  proxy: {
    '/api': {
      target: 'http://localhost:5000',
      changeOrigin: true
    }
  }
}
```

## Security Considerations

### Implemented Security Measures

- **JWT Tokens**: Secure token generation with configurable expiration (60 minutes)
- **HTTPS**: Enforced in production (configurable)
- **CORS**: Configured for specific origins (localhost:3000, localhost:5173)
- **Rate Limiting**: Prevents abuse (200 requests/minute per IP, 100 per user)
- **Input Validation**: All inputs validated on both client and server
- **Excluded Currencies**: TRY, PLN, THB, MXN blocked as per requirements
- **Error Messages**: Sanitized to prevent information leakage
- **Authentication**: JWT-based with role-based access control

### Security Best Practices

- **Secret Key**: Must be changed in production (use strong, random key)
- **HTTPS**: Always use HTTPS in production
- **Token Expiration**: Tokens expire after 60 minutes (configurable)
- **Rate Limiting**: Protects against DDoS and abuse
- **Input Sanitization**: All user inputs are validated and sanitized
- **Error Handling**: Errors don't expose sensitive information

### Production Security Checklist

- [ ] Change JWT secret key to strong, random value
- [ ] Enable HTTPS only
- [ ] Configure proper CORS origins
- [ ] Set up proper user authentication (database)
- [ ] Implement password hashing (bcrypt/Argon2)
- [ ] Enable security headers (HSTS, CSP, etc.)
- [ ] Set up security monitoring and alerting
- [ ] Regular security audits
- [ ] Dependency vulnerability scanning

## Observability

### Logging

The application uses **Serilog** for structured logging:

- **Log Levels**: Debug, Information, Warning, Error, Fatal
- **Outputs**: Console and File (daily rolling)
- **Structured Data**: JSON format with correlation IDs
- **Log Location**: `logs/log-YYYYMMDD.txt`

### Logged Information

Each request logs:
- **Correlation ID**: Unique identifier for request tracking
- **Client IP**: Request origin IP address
- **Client ID**: User identifier from JWT (if authenticated)
- **HTTP Method**: GET, POST, etc.
- **Endpoint**: Requested API endpoint
- **Response Status Code**: HTTP status (200, 400, 500, etc.)
- **Response Time**: Request processing time in milliseconds
- **Timestamp**: Request timestamp

### Correlation IDs

- Generated per request (or from `X-Correlation-Id` header)
- Included in all logs for the request
- Returned in response headers (`X-Correlation-Id`)
- Enables request tracing across services

### Example Log Entry

```json
{
  "Timestamp": "2024-01-15T10:30:45.123Z",
  "Level": "Information",
  "Message": "Request completed",
  "CorrelationId": "abc123-def456-ghi789",
  "ClientIP": "127.0.0.1",
  "ClientId": "admin",
  "Method": "GET",
  "Endpoint": "/api/v1/exchangerates/latest",
  "StatusCode": 200,
  "ResponseTimeMs": 245
}
```

## Testing Strategy

### Backend Testing

**Planned Test Coverage:**
- Unit tests for services, providers, and utilities (target: 90%+)
- Integration tests for API endpoints
- Test projects: `CurrencyConverter.API.Tests`

**Test Framework:**
- xUnit for test framework
- Moq for mocking
- FluentAssertions for assertions
- Coverlet for code coverage

### Frontend Testing

**Planned Test Coverage:**
- Component tests with React Testing Library
- Integration tests for user flows
- API mocking with MSW (Mock Service Worker)

**Test Framework:**
- Vitest for test runner
- React Testing Library for component testing
- MSW for API mocking

### Manual Testing

Currently, the application is tested manually:
- All API endpoints tested via Swagger
- Frontend flows tested in browser
- Error scenarios validated
- Performance validated through usage

## Deployment

### Docker Support

**Backend Dockerfile:**
- Multi-stage build for optimized image size
- .NET 8.0 runtime
- Exposed port: 5000

**Frontend Dockerfile:**
- Nginx for serving static files
- Optimized production build
- Exposed port: 80

**Docker Compose:**
- Orchestrates backend and frontend
- Network configuration
- Volume mounts for development

### Environment Support

The application supports multiple environments through configuration files:

- **Development**: `appsettings.Development.json` - Enhanced logging, debug mode
- **Test**: `appsettings.Test.json` - Optimized for testing with moderate rate limits
- **Production**: `appsettings.Production.json` - Production-optimized with warning-level logging

Environment-specific settings override base `appsettings.json`. The active environment is determined by:
- `ASPNETCORE_ENVIRONMENT` environment variable
- Launch settings (for local development)
- Hosting environment configuration (for deployed applications)

**Setting the environment:**
```bash
# Development (default)
export ASPNETCORE_ENVIRONMENT=Development

# Test
export ASPNETCORE_ENVIRONMENT=Test

# Production
export ASPNETCORE_ENVIRONMENT=Production
```

### Horizontal Scaling

The API is designed for horizontal scaling with the following characteristics:

- **Stateless API Design**: 
  - No server-side session state
  - JWT tokens for authentication (client-side storage)
  - All request context in HTTP headers
  - No sticky sessions required

- **Distributed Cache Support**: 
  - Currently using `IMemoryCache` (in-memory, per-instance)
  - Redis configuration available in `appsettings.json` (`CacheSettings:UseRedis`)
  - When enabled, all instances share the same cache

- **Load Balancer Ready**: 
  - Stateless design allows any instance to handle any request
  - Health check endpoints can be added (currently using standard ASP.NET Core health checks)
  - Response compression reduces bandwidth usage

- **Connection Pooling**: 
  - HTTP client configured with connection pooling
  - Keep-alive connections to external APIs
  - Automatic decompression support

- **Database Considerations**: 
  - Currently in-memory authentication (demo purposes)
  - Can be extended with shared database for user data
  - No database required for core functionality (exchange rates are external)

**Scaling Recommendations:**
1. Use a load balancer (Azure Load Balancer, AWS ALB, Nginx, etc.)
2. Enable Redis for distributed caching when using multiple instances
3. Configure health checks for automatic instance management
4. Use container orchestration (Kubernetes, Docker Swarm) for auto-scaling

### Deployment Options

1. **Traditional Deployment**
   - IIS (Windows)
   - Nginx/Apache (Linux)
   - Systemd service

2. **Container Deployment**
   - Docker containers
   - Kubernetes
   - Docker Swarm

3. **Cloud Deployment**
   - Azure App Service
   - AWS Elastic Beanstalk
   - Google Cloud Run
   - Heroku

### CI/CD Pipeline

The project includes CI/CD pipeline configurations for automated testing and deployment:

**GitHub Actions** (`.github/workflows/ci-cd.yml`):
- Automated build and test on push/PR
- Backend: .NET 8.0 build, unit tests, code coverage
- Frontend: Node.js build, tests, linting
- Coverage reporting to Codecov
- Deployment artifacts generation

**Azure DevOps** (`azure-pipelines.yml`):
- Multi-stage pipeline (Build → Test → Deploy)
- Separate deployment stages for Test and Production
- Azure App Service deployment integration
- Code coverage reporting

**Pipeline Features:**
- ✅ Automated testing on every commit
- ✅ Code coverage reporting
- ✅ Multi-environment deployment support
- ✅ Artifact generation for deployment
- ✅ Parallel job execution for faster builds

**Setting up CI/CD:**

1. **GitHub Actions:**
   - Push the repository to GitHub
   - The workflow will automatically run on push/PR
   - Configure secrets for deployment (if needed)

2. **Azure DevOps:**
   - Import the repository to Azure DevOps
   - Create service connections for Azure resources
   - Update `azure-pipelines.yml` with your subscription details
   - Configure environments (Test, Production) in Azure DevOps

3. **Custom CI/CD:**
   - Use the pipeline files as templates
   - Adapt for your specific deployment target
   - Configure environment variables and secrets

## Troubleshooting

### Frontend Connection Issues

**Problem:** `ERR_CONNECTION_REFUSED` when accessing `http://localhost:5173`

**Solution:** Use the `--host` flag to bind to all network interfaces:
```bash
npm run dev -- --host 0.0.0.0 --port 3000
```
Then access the frontend at `http://localhost:3000`

**Why:** On Windows, Vite may not properly bind to localhost. Using `0.0.0.0` ensures it's accessible.

### Backend Swagger Not Available

**Problem:** Getting 404 when accessing `/swagger`

**Solution:** 
1. Make sure the API is running (`dotnet run`)
2. Verify you're accessing `http://localhost:5000/swagger` (not https)
3. Check that the API started successfully (look for startup logs)
4. If still not working, restart the API and try again

**Note:** Swagger is enabled in all environments, so no environment variable is needed.

### Authentication Errors

**Problem:** Getting 401 Unauthorized on protected endpoints

**Solution:** 
1. First login via `/api/auth/login` to get a JWT token
2. Include the token in the `Authorization` header: `Bearer <your-token>`
3. Make sure the token hasn't expired (default: 60 minutes)
4. Verify the token format is correct (should start with "Bearer ")

### API Response Time Issues

**Problem:** Historical rates taking too long to load

**Solutions:**
1. Check network connectivity to Frankfurter API
2. Verify cache is working (cached dates should be instant)
3. Reduce page size if fetching many dates
4. Check API logs for errors or timeouts
5. Verify resilience policies are configured correctly

### CORS Errors

**Problem:** CORS errors in browser console

**Solution:**
1. Verify frontend URL is in CORS configuration (`Program.cs`)
2. Check that backend is running and accessible
3. Ensure frontend is using the correct API URL
4. Clear browser cache and try again

### Build Errors

**Problem:** `dotnet build` or `npm install` fails

**Solutions:**
1. **Backend**: Ensure .NET 8.0 SDK is installed
   ```bash
   dotnet --version  # Should show 8.x.x
   ```

2. **Frontend**: Ensure Node.js 18+ is installed
   ```bash
   node --version  # Should show v18.x.x or higher
   ```

3. Clear caches:
   ```bash
   # Backend
   dotnet clean
   dotnet restore
   
   # Frontend
   rm -rf node_modules package-lock.json
   npm install
   ```
