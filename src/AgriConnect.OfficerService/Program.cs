
using Microsoft.EntityFrameworkCore;
using AgriConnect.OfficerService.Data;
using AgriConnect.OfficerService.Interfaces;
using AgriConnect.OfficerService.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var officerConnection =
    builder.Configuration.GetConnectionString("OfficerConnection")
    ?? throw new InvalidOperationException(
        "OfficerConnection string was not found.");

builder.Services.AddDbContext<OfficerDbContext>(options =>
    options.UseSqlServer(officerConnection));

// Farmer Service HTTP Client
builder.Services.AddHttpClient("FarmerService", client =>
{
    var farmerUrl =
        builder.Configuration["ServiceUrls:FarmerService"]
        ?? "http://localhost:5021/";

    client.BaseAddress = new Uri(farmerUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Supplier Service HTTP Client
builder.Services.AddHttpClient("SupplierService", client =>
{
    var supplierUrl =
        builder.Configuration["ServiceUrls:SupplierService"]
        ?? "http://localhost:5091/";

    client.BaseAddress = new Uri(supplierUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddControllers();
builder.Services.AddScoped<IOfficerService, OfficerService>();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
