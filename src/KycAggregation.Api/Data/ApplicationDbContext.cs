using Microsoft.EntityFrameworkCore;

namespace KycAggregation.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<AggregatedKycRecord> AggregatedKycRecords => Set<AggregatedKycRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AggregatedKycRecord>().HasKey(record => record.Ssn);
    }
}
