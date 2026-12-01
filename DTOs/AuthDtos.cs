namespace StudentProjectApi.DTOs;

public class RegisterDto
{
    public string Username{get;set;}=string.Empty;
    public string Email{get;set;}=string.Empty;
    public string Password{get;set;}=string.Empty;
    public string Role {get;set;}="Student";
}

public class LoginDto
{
    public string Email{get;set;}=string.Empty;
    public string Password{get;set;}=string.Empty;
}

public class AuthResponseDTo
{
    public string Token{get;set;}=string.Empty;
    public string ExpiresIn{get;set;}=string.Empty;
    public string Username{get;set;}=string.Empty;

    public string Email{get;set;}=string.Empty;
    public string Role{get;set;}=string.Empty;

}

public class UserResponseDTo
{
    public int Id{get;set;}
    public string Username{get;set;}=string.Empty;
    
    public string Email{get;set;}=string.Empty;
    
    public string Role{get;set;}=string.Empty;
    public DateTime CreateAt{get;set;}
}


