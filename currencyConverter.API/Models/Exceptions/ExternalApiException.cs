namespace CurrencyConverter.API.Models.Exceptions;

public class ExternalApiException : Exception
{
    public ExternalApiException(string message, int? statusCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    public int? StatusCode { get; }
}
