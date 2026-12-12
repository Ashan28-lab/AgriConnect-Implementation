
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using Scalar.AspNetCore;
using AgriConnect.FarmerService.Interfaces;
using AgriConnect.FarmerService.Services;

var builder = WebApplication.CreateBuilder(args);

var farmerConnection =
    builder.Configuration.GetConnectionString("FarmerConnection")
    ?? throw new InvalidOperationException(
        "FarmerConnection string was not found.");

builder.Services.AddDbContext<FarmerDbContext>(options =>
    options.UseSqlServer(farmerConnection));

// Register application services
builder.Services.AddScoped<IFarmerService, FarmerService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Register Supplier Service HTTP client
builder.Services.AddHttpClient<SupplierQuotationApiClient>(client =>
{
    var supplierUrl =
        builder.Configuration["ServiceUrls:SupplierService"]
        ?? "http://localhost:5091/";

    client.BaseAddress = new Uri(supplierUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Register Supplier request notification client
builder.Services.AddHttpClient<SupplierApiClient>(client =>
{
    var supplierUrl =
        builder.Configuration["ServiceUrls:SupplierService"]
        ?? "http://localhost:5091/";

    client.BaseAddress = new Uri(supplierUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Add controllers and OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
