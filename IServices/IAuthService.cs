
using StudentProjectApi.DTOs;

namespace StudentProjectApi.IServices;

public interface IAuthService
{
    Task<AuthResponseDTo> RegisterAsync(RegisterDto dto);

    Task<AuthResponseDTo> LoginAsync(LoginDto dto);

    Task<UserResponseDTo> GetUserByIdAsync(int Id);

    
}
    



    
