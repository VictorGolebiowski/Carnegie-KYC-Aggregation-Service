using System.Net;

namespace KycAggregation.Api.Exceptions;

public class CustomerDataApiException : Exception
{
    public CustomerDataApiException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public CustomerDataApiException(HttpStatusCode statusCode, string message, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }
}

public class CustomerNotFoundException : CustomerDataApiException
{
    public CustomerNotFoundException(string ssn)
        : base(HttpStatusCode.NotFound, $"Customer data was not found for SSN {ssn}.")
    {
        Ssn = ssn;
    }

    public string Ssn { get; }
}

public class InvalidCustomerRequestException : CustomerDataApiException
{
    public InvalidCustomerRequestException(string ssn)
        : base(HttpStatusCode.BadRequest, $"The Customer Data API rejected SSN {ssn}.")
    {
        Ssn = ssn;
    }

    public string Ssn { get; }
}
