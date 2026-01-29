namespace CurrencyConverter.API.Models.DTOs;

public class ConversionResponse
{
    public decimal Amount { get; set; }
    public string SourceCurrency { get; set; } = string.Empty;
    public string TargetCurrency { get; set; } = string.Empty;
    public decimal ConvertedAmount { get; set; }
    public decimal ExchangeRate { get; set; }
    public DateTime Date { get; set; }
}
