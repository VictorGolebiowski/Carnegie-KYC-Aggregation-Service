using KycAggregation.Api.Models;

namespace KycAggregation.Api.Services;

public interface IKycAggregationService
{
    Task<AggregatedKycData> GetBySsnAsync(string ssn, CancellationToken cancellationToken = default);
}
