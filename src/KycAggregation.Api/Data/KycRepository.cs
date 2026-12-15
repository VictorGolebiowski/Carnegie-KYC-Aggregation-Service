using KycAggregation.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KycAggregation.Api.Data;

public class KycRepository : IKycRepository
{
    private readonly ApplicationDbContext _dbContext;

    public KycRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AggregatedKycData?> GetBySsnAsync(string ssn, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ssn))
        {
            throw new ArgumentException("SSN is required.", nameof(ssn));
        }

        var record = await _dbContext.AggregatedKycRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(stored => stored.Ssn == ssn, cancellationToken);

        return record is null ? null : ToData(record);
    }

    public async Task SaveAsync(AggregatedKycData data, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(data.Ssn))
        {
            throw new ArgumentException("SSN is required.", nameof(data));
        }

        _dbContext.AggregatedKycRecords.Add(ToRecord(data));
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static AggregatedKycData ToData(AggregatedKycRecord record) => new()
    {
        Ssn = record.Ssn,
        FirstName = record.FirstName,
        LastName = record.LastName,
        Address = record.Address,
        PhoneNumber = record.PhoneNumber,
        Email = record.Email,
        TaxCountry = record.TaxCountry,
        Income = record.Income
    };

    private static AggregatedKycRecord ToRecord(AggregatedKycData data) => new()
    {
        Ssn = data.Ssn,
        FirstName = data.FirstName,
        LastName = data.LastName,
        Address = data.Address,
        PhoneNumber = data.PhoneNumber,
        Email = data.Email,
        TaxCountry = data.TaxCountry,
        Income = data.Income
    };
}
