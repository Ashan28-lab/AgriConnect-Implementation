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

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IFarmerService, FarmerService>();
builder.Services.AddScoped<IOrderService, OrderService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

