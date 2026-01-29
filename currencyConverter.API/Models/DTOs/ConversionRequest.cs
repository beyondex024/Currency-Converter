namespace CurrencyConverter.API.Models.DTOs;

public class ConversionRequest
{
    public decimal Amount { get; set; }
    public string SourceCurrency { get; set; } = string.Empty;
    public string TargetCurrency { get; set; } = string.Empty;
}
