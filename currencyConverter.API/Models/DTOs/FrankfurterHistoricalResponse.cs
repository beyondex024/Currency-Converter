namespace CurrencyConverter.API.Models.DTOs;

public class FrankfurterHistoricalResponse
{
    public string Base { get; set; } = string.Empty;
    public Dictionary<string, Dictionary<string, decimal>> Rates { get; set; } = new();
}
