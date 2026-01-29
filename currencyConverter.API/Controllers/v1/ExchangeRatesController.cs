using CurrencyConverter.API.Attributes;
using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.API.Controllers.v1;

[ApiController]
[Route("api/v1/exchangerates")]
[AuthorizeRoles("User", "Admin")]
public class ExchangeRatesController : ControllerBase
{
    private readonly IExchangeRateService _exchangeRateService;
    private readonly ILogger<ExchangeRatesController> _logger;

    public ExchangeRatesController(
        IExchangeRateService exchangeRateService,
        ILogger<ExchangeRatesController> logger)
    {
        _exchangeRateService = exchangeRateService;
        _logger = logger;
    }

    /// <summary>
    /// Get the latest exchange rates for a given base currency
    /// </summary>
    /// <param name="baseCurrency">The base currency code (e.g., EUR, USD)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Latest exchange rates</returns>
    [HttpGet("latest")]
    [ProducesResponseType(typeof(ExchangeRateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ExchangeRateResponse>> GetLatestRates(
        [FromQuery] string baseCurrency = "EUR",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(baseCurrency))
        {
            return BadRequest("Base currency is required.");
        }

        try
        {
            var rates = await _exchangeRateService.GetLatestRatesAsync(baseCurrency, cancellationToken);
            return Ok(rates);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving latest exchange rates for base currency: {BaseCurrency}", baseCurrency);
            return StatusCode(500, "An error occurred while retrieving exchange rates.");
        }
    }
}
