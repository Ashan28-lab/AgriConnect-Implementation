using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.Interfaces;
using AgriConnect.AdminService.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. DATABASE CONNECTION
var adminConnection =
    builder.Configuration.GetConnectionString("AdminConnection")
    ?? throw new InvalidOperationException(
        "AdminConnection connection string was not found.");

builder.Services.AddDbContext<AdminDbContext>(options =>
    options.UseSqlServer(adminConnection));

// 2. ADMIN SERVICE DEPENDENCY INJECTION
builder.Services.AddScoped<IAdminService, AdminService>();

// 3. HTTP CLIENT - FARMER SERVICE
var farmerUrl =
    builder.Configuration["ServiceUrls:Farmer"]
    ?? throw new InvalidOperationException(
        "Farmer Service URL is missing.");

builder.Services.AddHttpClient("FarmerService", client =>
{
    client.BaseAddress = new Uri(farmerUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 4. HTTP CLIENT - SUPPLIER SERVICE
var supplierUrl =
    builder.Configuration["ServiceUrls:Supplier"]
    ?? throw new InvalidOperationException(
        "Supplier Service URL is missing.");

builder.Services.AddHttpClient("SupplierService", client =>
{
    client.BaseAddress = new Uri(supplierUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 5. HTTP CLIENT - OFFICER SERVICE
var officerUrl =
    builder.Configuration["ServiceUrls:Officer"]
    ?? throw new InvalidOperationException(
        "Officer Service URL is missing.");

builder.Services.AddHttpClient("OfficerService", client =>
{
    client.BaseAddress = new Uri(officerUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 6. CORS CONFIGURATION
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAgriConnectClient", policy =>
    {
        policy
            .WithOrigins("http://localhost:5085")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// 7. CONTROLLERS AND OPENAPI
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// 8. BUILD APPLICATION
var app = builder.Build();

// 9. DEVELOPMENT CONFIGURATION
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 10. MIDDLEWARE
app.UseHttpsRedirection();

app.UseCors("AllowAgriConnectClient");

app.UseAuthorization();

// 11. MAP CONTROLLERS
app.MapControllers();

// 12. RUN APPLICATION
app.Run();