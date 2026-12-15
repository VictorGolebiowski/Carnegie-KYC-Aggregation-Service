namespace KycAggregation.Api.Data;

public class AggregatedKycRecord
{
    public required string Ssn { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Address { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? TaxCountry { get; set; }

    public int? Income { get; set; }
}
