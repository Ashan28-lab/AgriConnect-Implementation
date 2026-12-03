using Microsoft.EntityFrameworkCore;
using AgriConnect.AdminService.Data;

var builder = WebApplication.CreateBuilder(args);

var adminConnection =
    builder.Configuration.GetConnectionString("AdminConnection")
    ?? throw new InvalidOperationException(
        "AdminConnection string was not found.");

builder.Services.AddDbContext<AdminDbContext>(options =>
    options.UseSqlServer(adminConnection));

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
