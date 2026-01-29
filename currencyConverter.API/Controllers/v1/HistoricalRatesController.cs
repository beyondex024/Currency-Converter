using CurrencyConverter.API.Attributes;
using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.API.Controllers.v1;

[ApiController]
[Route("api/v1/exchangerates")]
[AuthorizeRoles("Admin")]
public class HistoricalRatesController : ControllerBase
{
    private readonly IHistoricalRatesService _historicalRatesService;
    private readonly ILogger<HistoricalRatesController> _logger;

    public HistoricalRatesController(
        IHistoricalRatesService historicalRatesService,
        ILogger<HistoricalRatesController> logger)
    {
        _historicalRatesService = historicalRatesService;
        _logger = logger;
    }

    /// <summary>
    /// Get historical exchange rates for a base currency within a date range with pagination
    /// </summary>
    /// <param name="baseCurrency">The base currency code (e.g., EUR, USD)</param>
    /// <param name="startDate">Start date of the range (format: yyyy-MM-dd)</param>
    /// <param name="endDate">End date of the range (format: yyyy-MM-dd)</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Number of items per page (default: 5, supported: 5, 10, 20, 50, max: 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated historical exchange rates</returns>
    [HttpGet("historical")]
    [ProducesResponseType(typeof(HistoricalRatesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HistoricalRatesResponse>> GetHistoricalRates(
        [FromQuery] string baseCurrency = "EUR",
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(baseCurrency))
        {
            return BadRequest("Base currency is required.");
        }

        // Default to last 30 days if dates not provided
        if (!startDate.HasValue)
        {
            startDate = DateTime.UtcNow.AddDays(-30).Date;
        }

        if (!endDate.HasValue)
        {
            endDate = DateTime.UtcNow.Date;
        }

        if (startDate > endDate)
        {
            return BadRequest("Start date must be before or equal to end date.");
        }

        if (page < 1)
        {
            page = 1;
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return BadRequest("Page size must be between 1 and 100.");
        }

        try
        {
            var request = new HistoricalRatesRequest
            {
                BaseCurrency = baseCurrency,
                StartDate = startDate.Value,
                EndDate = endDate.Value,
                Page = page,
                PageSize = pageSize
            };

            var result = await _historicalRatesService.GetHistoricalRatesAsync(request, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving historical exchange rates for base currency: {BaseCurrency}", baseCurrency);
            return StatusCode(500, "An error occurred while retrieving historical exchange rates.");
        }
    }
}
