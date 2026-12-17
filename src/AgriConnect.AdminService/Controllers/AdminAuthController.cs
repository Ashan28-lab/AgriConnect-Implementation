using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using AgriConnect.AdminService.DTOs;
using AgriConnect.AdminService.Entities;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AgriConnect.AdminService.Controllers;

[ApiController]
[Route("api/admin-auth")]
public class AdminAuthController : ControllerBase
{
    private readonly UserManager<AdminIdentityUser> _userManager;
    private readonly SignInManager<AdminIdentityUser> _signInManager;
    private readonly IConfiguration _configuration;

    public AdminAuthController(
        UserManager<AdminIdentityUser> userManager,
        SignInManager<AdminIdentityUser> signInManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] AdminLoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user == null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            dto.Password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        if (!await _userManager.IsInRoleAsync(user, "Admin"))
        {
            return Forbid();
        }

        if (!user.EmailConfirmed)
        {
            return Unauthorized(new
            {
                message = "Admin email has not been confirmed."
            });
        }

        var secret = _configuration["Jwt:SecretKey"];

        if (string.IsNullOrWhiteSpace(secret))
        {
            return StatusCode(500, new
            {
                message = "Authentication configuration error."
            });
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secret));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(30);

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new Claim(
                ClaimTypes.Email,
                user.Email ?? string.Empty),

            new Claim(
                ClaimTypes.Role,
                "Admin")
        };

        var token = new JwtSecurityToken(
            issuer: "AgriConnect.AdminService",
            audience: "AgriConnect.AdminClient",
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return Ok(new AdminLoginResponseDto
        {
            Token = tokenString,
            Email = user.Email ?? string.Empty,
            Role = "Admin",
            ExpiresAtUtc = expiresAt
        });
    }
}