using System.Net;
using System.Text.Json;
using KycAggregation.Api.Exceptions;
using KycAggregation.Api.Models.CustomerData;

namespace KycAggregation.Api.Clients;

public class CustomerDataClient : ICustomerDataClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CustomerDataClient> _logger;

    public CustomerDataClient(HttpClient httpClient, ILogger<CustomerDataClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Task<PersonalDetails> GetPersonalDetails(string ssn, CancellationToken cancellationToken = default)
    {
        return GetAsync<PersonalDetails>($"personal-details/{EscapeSsn(ssn)}", ssn, cancellationToken);
    }

    public Task<ContactDetails> GetContactDetails(string ssn, CancellationToken cancellationToken = default)
    {
        return GetAsync<ContactDetails>($"contact-details/{EscapeSsn(ssn)}", ssn, cancellationToken);
    }

    // The legacy route /kyc-form/{ssn}/{asOfDate} returns the same data. New clients use /kyc-form/{ssn}.
    public Task<KycForm> GetKycForm(string ssn, CancellationToken cancellationToken = default)
    {
        return GetAsync<KycForm>($"kyc-form/{EscapeSsn(ssn)}", ssn, cancellationToken);
    }

    private async Task<T> GetAsync<T>(string relativeUrl, string ssn, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(ssn))
        {
            throw new ArgumentException("SSN is required.", nameof(ssn));
        }

        using var response = await _httpClient.GetAsync(relativeUrl, cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            return await ReadBodyAsync<T>(response, cancellationToken);
        }

        _logger.LogWarning(
            "Customer Data API returned {StatusCode} for {RelativeUrl}.",
            (int)response.StatusCode,
            relativeUrl);

        throw response.StatusCode switch
        {
            HttpStatusCode.NotFound => new CustomerNotFoundException(ssn),
            HttpStatusCode.BadRequest => new InvalidCustomerRequestException(ssn),
            _ => new CustomerDataApiException(
                response.StatusCode,
                $"Customer Data API returned {(int)response.StatusCode} for SSN {ssn}.")
        };
    }

    private static async Task<T> ReadBodyAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var body = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            if (body is null)
            {
                throw new CustomerDataApiException(response.StatusCode, "Customer Data API returned an empty body.");
            }

            return body;
        }
        catch (JsonException exception)
        {
            throw new CustomerDataApiException(
                response.StatusCode,
                "Customer Data API returned a body that could not be read.",
                exception);
        }
    }

    private static string EscapeSsn(string ssn) => Uri.EscapeDataString(ssn);
}
