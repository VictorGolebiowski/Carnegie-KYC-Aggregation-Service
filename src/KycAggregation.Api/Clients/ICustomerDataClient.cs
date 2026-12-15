using KycAggregation.Api.Models.CustomerData;

namespace KycAggregation.Api.Clients;

public interface ICustomerDataClient
{
    Task<PersonalDetails> GetPersonalDetails(string ssn, CancellationToken cancellationToken = default);

    Task<ContactDetails> GetContactDetails(string ssn, CancellationToken cancellationToken = default);

    Task<KycForm> GetKycForm(string ssn, CancellationToken cancellationToken = default);
}
