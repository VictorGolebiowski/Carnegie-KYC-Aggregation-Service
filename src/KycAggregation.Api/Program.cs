using KycAggregation.Api.Clients;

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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
