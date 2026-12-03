using Microsoft.EntityFrameworkCore;
using AgriConnect.SupplierService.Data;

var builder = WebApplication.CreateBuilder(args);

var supplierConnection =
    builder.Configuration.GetConnectionString("SupplierConnection")
    ?? throw new InvalidOperationException(
        "SupplierConnection string was not found.");

builder.Services.AddDbContext<SupplierDbContext>(options =>
    options.UseSqlServer(supplierConnection));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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
