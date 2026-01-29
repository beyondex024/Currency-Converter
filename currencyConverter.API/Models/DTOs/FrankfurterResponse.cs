namespace CurrencyConverter.API.Models.DTOs;

public class FrankfurterResponse
{
    public string Base { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public Dictionary<string, decimal> Rates { get; set; } = new();
}
