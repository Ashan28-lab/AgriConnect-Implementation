using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.Entities;
using AgriConnect.AdminService.Interfaces;
using AgriConnect.AdminService.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. DATABASE CONNECTION
var adminConnection =
    builder.Configuration.GetConnectionString("AdminConnection")
    ?? throw new InvalidOperationException(
        "AdminConnection connection string was not found.");

builder.Services.AddDbContext<AdminDbContext>(options =>
    options.UseSqlServer(adminConnection));

// 2. IDENTITY CONFIGURATION
builder.Services
    .AddIdentity<AdminIdentityUser, IdentityRole<Guid>>(options =>
    {
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.User.RequireUniqueEmail = true;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<AdminDbContext>()
    .AddDefaultTokenProviders();

// 3. JWT CONFIGURATION
var jwtSecret =
    builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException(
        "JWT Secret Key is missing from User Secrets.");

if (Encoding.UTF8.GetByteCount(jwtSecret) < 32)
{
    throw new InvalidOperationException(
        "JWT Secret Key must contain at least 32 bytes.");
}

var jwtKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtSecret));

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = true;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "AgriConnect.AdminService",

                ValidateAudience = true,
                ValidAudience = "AgriConnect.AdminClient",

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = jwtKey,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
    });

// 4. AUTHORIZATION
builder.Services.AddAuthorization();

// 5. ADMIN SERVICE DEPENDENCY INJECTION
builder.Services.AddScoped<IAdminService, AdminService>();

// 6. HTTP CLIENT - FARMER SERVICE
var farmerUrl =
    builder.Configuration["ServiceUrls:Farmer"]
    ?? throw new InvalidOperationException(
        "Farmer Service URL is missing.");

builder.Services.AddHttpClient("FarmerService", client =>
{
    client.BaseAddress = new Uri(farmerUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 7. HTTP CLIENT - SUPPLIER SERVICE
var supplierUrl =
    builder.Configuration["ServiceUrls:Supplier"]
    ?? throw new InvalidOperationException(
        "Supplier Service URL is missing.");

builder.Services.AddHttpClient("SupplierService", client =>
{
    client.BaseAddress = new Uri(supplierUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 8. HTTP CLIENT - OFFICER SERVICE
var officerUrl =
    builder.Configuration["ServiceUrls:Officer"]
    ?? throw new InvalidOperationException(
        "Officer Service URL is missing.");

builder.Services.AddHttpClient("OfficerService", client =>
{
    client.BaseAddress = new Uri(officerUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 9. CORS CONFIGURATION
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAgriConnectClient", policy =>
    {
        policy
            .WithOrigins("https://localhost:7023")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// 10. CONTROLLERS AND OPENAPI
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// 11. BUILD APPLICATION
var app = builder.Build();


// 12. DEVELOPMENT CONFIGURATION
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
// 12. CREATE INITIAL ADMIN ACCOUNT
await AdminIdentitySeeder.SeedAsync(
    app.Services,
    app.Configuration);

// 13. MIDDLEWARE
app.UseHttpsRedirection();

app.UseCors("AllowAgriConnectClient");

app.UseAuthentication();
app.UseAuthorization();

// 14. MAP CONTROLLERS
app.MapControllers();

app.Run();