namespace AgriConnect.AdminService.DTOs;

public class AdminLoginResponseDto
{
    public string Token { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }
}