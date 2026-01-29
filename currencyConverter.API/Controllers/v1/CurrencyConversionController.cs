using CurrencyConverter.API.Attributes;
using CurrencyConverter.API.Models.DTOs;
using CurrencyConverter.API.Models.Exceptions;
using CurrencyConverter.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.API.Controllers.v1;

[ApiController]
[Route("api/v1/currency")]
[AuthorizeRoles("User", "Admin")]
public class CurrencyConversionController : ControllerBase
{
    private readonly ICurrencyConversionService _conversionService;
    private readonly ILogger<CurrencyConversionController> _logger;

    public CurrencyConversionController(
        ICurrencyConversionService conversionService,
        ILogger<CurrencyConversionController> logger)
    {
        _conversionService = conversionService;
        _logger = logger;
    }

    /// <summary>
    /// Convert an amount from one currency to another
    /// </summary>
    /// <param name="request">Conversion request containing amount, source currency, and target currency</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Conversion result</returns>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ConversionResponse>> ConvertCurrency(
        [FromBody] ConversionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return BadRequest("Conversion request is required.");
        }

        if (request.Amount < 0)
        {
            return BadRequest("Amount must be non-negative.");
        }

        if (string.IsNullOrWhiteSpace(request.SourceCurrency))
        {
            return BadRequest("Source currency is required.");
        }

        if (string.IsNullOrWhiteSpace(request.TargetCurrency))
        {
            return BadRequest("Target currency is required.");
        }

        try
        {
            var result = await _conversionService.ConvertCurrencyAsync(request, cancellationToken);
            return Ok(result);
        }
        catch (CurrencyNotSupportedException ex)
        {
            _logger.LogWarning(ex, "Currency conversion attempted with unsupported currency: {Currency}", ex.Currency);
            return BadRequest(new { error = ex.Message, currency = ex.Currency });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting currency from {SourceCurrency} to {TargetCurrency}", 
                request.SourceCurrency, request.TargetCurrency);
            return StatusCode(500, "An error occurred while converting currency.");
        }
    }
}
