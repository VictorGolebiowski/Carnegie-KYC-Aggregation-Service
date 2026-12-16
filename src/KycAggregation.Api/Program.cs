using KycAggregation.Api.Clients;
using KycAggregation.Api.Data;
using KycAggregation.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var customerDataBaseAddress = builder.Configuration["CustomerDataApi:BaseAddress"]
    ?? throw new InvalidOperationException("CustomerDataApi:BaseAddress is not configured.");

builder.Services.AddHttpClient<ICustomerDataClient, CustomerDataClient>(client =>
{
    client.BaseAddress = new Uri(customerDataBaseAddress.TrimEnd('/') + "/");
})
.AddPolicyHandler((serviceProvider, _) =>
{
    var logger = serviceProvider.GetRequiredService<ILogger<CustomerDataClient>>();
    return CustomerDataRetryPolicy.Create(logger);
});

builder.Services.AddOpenApi();

var databasePath = Path.Combine(builder.Environment.ContentRootPath, "kyc.db");
var connectionString = new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddScoped<IKycRepository, KycRepository>();
builder.Services.AddScoped<IKycAggregationService, KycAggregationService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
