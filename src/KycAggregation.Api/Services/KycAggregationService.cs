using System.Net;
using System.Runtime.ExceptionServices;
using KycAggregation.Api.Clients;
using KycAggregation.Api.Data;
using KycAggregation.Api.Exceptions;
using KycAggregation.Api.Models;

namespace KycAggregation.Api.Services;

public class KycAggregationService : IKycAggregationService
{
    private readonly IKycRepository _repository;
    private readonly ICustomerDataClient _customerDataClient;
    private readonly ILogger<KycAggregationService> _logger;

    public KycAggregationService(
        IKycRepository repository,
        ICustomerDataClient customerDataClient,
        ILogger<KycAggregationService> logger)
    {
        _repository = repository;
        _customerDataClient = customerDataClient;
        _logger = logger;
    }

    public async Task<AggregatedKycData> GetBySsnAsync(string ssn, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ssn))
        {
            throw new ArgumentException("SSN is required.", nameof(ssn));
        }

        ssn = ssn.Trim();

        var stored = await _repository.GetBySsnAsync(ssn, cancellationToken);
        if (stored is not null)
        {
            _logger.LogInformation("Returning stored KYC data for {Ssn}.", ssn);
            return stored;
        }

        var personalTask = _customerDataClient.GetPersonalDetails(ssn, cancellationToken);
        var contactTask = _customerDataClient.GetContactDetails(ssn, cancellationToken);
        var kycTask = _customerDataClient.GetKycForm(ssn, cancellationToken);

        try
        {
            await Task.WhenAll(personalTask, contactTask, kycTask);
        }
        catch
        {
            var failure = FirstFailure(personalTask, contactTask, kycTask);
            if (failure is null)
            {
                throw;
            }

            ExceptionDispatchInfo.Capture(failure).Throw();
        }

        var aggregated = KycAggregationMapper.Map(
            ssn,
            personalTask.Result,
            contactTask.Result,
            kycTask.Result);

        if (string.IsNullOrWhiteSpace(aggregated.FirstName)
            || string.IsNullOrWhiteSpace(aggregated.LastName)
            || string.IsNullOrWhiteSpace(aggregated.Address))
        {
            throw new CustomerDataApiException(
                HttpStatusCode.BadGateway,
                $"Customer Data API returned incomplete personal details for SSN {ssn}.");
        }

        await _repository.SaveAsync(aggregated, cancellationToken);
        _logger.LogInformation("Fetched and stored KYC data for {Ssn}.", ssn);
        return aggregated;
    }

    private static Exception? FirstFailure(params Task[] tasks)
    {
        var errors = tasks
            .Where(task => task.Exception is not null)
            .SelectMany(task => task.Exception!.InnerExceptions)
            .ToList();

        if (errors.Count == 0)
        {
            return null;
        }

        return errors.OfType<CustomerNotFoundException>().FirstOrDefault()
            ?? errors.OfType<InvalidCustomerRequestException>().FirstOrDefault()
            ?? errors.OfType<CustomerDataApiException>().FirstOrDefault()
            ?? errors[0];
    }
}
