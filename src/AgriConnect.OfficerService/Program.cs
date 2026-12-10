
using Microsoft.EntityFrameworkCore;
using AgriConnect.OfficerService.Data;
using AgriConnect.OfficerService.Interfaces;
using AgriConnect.OfficerService.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Read Officer Database Connection
var officerConnection =
    builder.Configuration.GetConnectionString("OfficerConnection")
    ?? throw new InvalidOperationException(
        "OfficerConnection string was not found.");

// Register Officer Database
builder.Services.AddDbContext<OfficerDbContext>(options =>
    options.UseSqlServer(officerConnection));

// Register Farmer Service HTTP Client
builder.Services.AddHttpClient("FarmerService", client =>
{
    client.BaseAddress = new Uri("http://localhost:5021/");
});

// Register Controllers and Officer Service
builder.Services.AddControllers();

builder.Services.AddScoped<IOfficerService, OfficerService>();

// Register OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure API Documentation
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Configure HTTP pipeline
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
