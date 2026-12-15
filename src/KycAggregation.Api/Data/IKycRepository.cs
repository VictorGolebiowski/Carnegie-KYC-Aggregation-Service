using KycAggregation.Api.Models;

namespace KycAggregation.Api.Data;

public interface IKycRepository
{
    Task<AggregatedKycData?> GetBySsnAsync(string ssn, CancellationToken cancellationToken = default);

    Task SaveAsync(AggregatedKycData data, CancellationToken cancellationToken = default);
}
