using Microsoft.AspNetCore.Identity;

namespace AgriConnect.AdminService.Entities;

public class AdminIdentityUser : IdentityUser<Guid>
{
    public AdminIdentityUser()
    {
        Id = Guid.NewGuid();
    }
}