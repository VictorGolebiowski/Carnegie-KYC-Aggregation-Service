using KycAggregation.Api.Clients;
using KycAggregation.Api.Data;
using KycAggregation.Api.Models;
using KycAggregation.Api.Models.CustomerData;
using KycAggregation.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace KycAggregation.Api.Tests;

public class KycAggregationServiceTests
{
    [Fact]
    public async Task GetBySsnAsync_returns_stored_data_without_calling_the_external_api()
    {
        var stored = new AggregatedKycData
        {
            Ssn = "19800115-1234",
            FirstName = "Erik",
            LastName = "Johansson",
            Address = "Storgatan 1, 111 22 Stockholm",
            PhoneNumber = "070-123 45 67",
            Email = "erik@example.se",
            TaxCountry = "SE",
            Income = 550000
        };
        var repository = new FakeKycRepository { Stored = stored };
        var client = new FakeCustomerDataClient();
        var service = new KycAggregationService(repository, client, NullLogger<KycAggregationService>.Instance);

        var result = await service.GetBySsnAsync(" 19800115-1234 ");

        Assert.Same(stored, result);
        Assert.Equal(0, client.CallCount);
        Assert.Equal(0, repository.SaveCount);
    }

    private sealed class FakeKycRepository : IKycRepository
    {
        public AggregatedKycData? Stored { get; set; }

        public int SaveCount { get; private set; }

        public Task<AggregatedKycData?> GetBySsnAsync(string ssn, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Stored);
        }

        public Task SaveAsync(AggregatedKycData data, CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeCustomerDataClient : ICustomerDataClient
    {
        public int CallCount { get; private set; }

        public Task<PersonalDetails> GetPersonalDetails(string ssn, CancellationToken cancellationToken = default)
        {
            CallCount++;
            throw new InvalidOperationException("The external API should not be called when data is already stored.");
        }

        public Task<ContactDetails> GetContactDetails(string ssn, CancellationToken cancellationToken = default)
        {
            CallCount++;
            throw new InvalidOperationException("The external API should not be called when data is already stored.");
        }

        public Task<KycForm> GetKycForm(string ssn, CancellationToken cancellationToken = default)
        {
            CallCount++;
            throw new InvalidOperationException("The external API should not be called when data is already stored.");
        }
    }
}
