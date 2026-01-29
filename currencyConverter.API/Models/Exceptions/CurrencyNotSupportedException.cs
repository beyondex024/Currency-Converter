namespace CurrencyConverter.API.Models.Exceptions;

public class CurrencyNotSupportedException : Exception
{
    public CurrencyNotSupportedException(string currency)
        : base($"Currency '{currency}' (TRY, PLN, THB, or MXN) is not supported for conversion. Please use a different currency.")
    {
        Currency = currency;
    }

    public string Currency { get; }
}
