using Microsoft.EntityFrameworkCore;
using AgriConnect.OfficerService.Data;

var builder = WebApplication.CreateBuilder(args);

var officerConnection =
    builder.Configuration.GetConnectionString("OfficerConnection")
    ?? throw new InvalidOperationException(
        "OfficerConnection string was not found.");

builder.Services.AddDbContext<OfficerDbContext>(options =>
    options.UseSqlServer(officerConnection));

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
