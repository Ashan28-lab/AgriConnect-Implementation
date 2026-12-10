using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using AgriConnect.SupplierService.Data;
using AgriConnect.SupplierService.Interfaces;
using AgriConnect.SupplierService.Services;

var builder = WebApplication.CreateBuilder(args);

var supplierConnection =
    builder.Configuration.GetConnectionString("SupplierConnection")
    ?? throw new InvalidOperationException(
        "SupplierConnection string was not found.");

builder.Services.AddDbContext<SupplierDbContext>(options =>
    options.UseSqlServer(supplierConnection));

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<ISupplierService, SupplierService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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
