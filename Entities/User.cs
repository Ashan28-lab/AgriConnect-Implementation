using System.ComponentModel.DataAnnotations;

namespace StudentProjectApi.Entities;

public class User
{
    [Key]
    
    public int Id{get;set;}
    [Required]

    public string Username{get;set;}=string.Empty;
    [Required]
    [EmailAddress]
    [MaxLength(100)]

    public string Email{get;set;}=string.Empty;
    [Required]

    public string Passwordhash{get;set;}=string.Empty;

    public string Role{get;set;}=string.Empty;

    public DateTime CreateAt{get;set;}=DateTime.UtcNow;

    public ICollection<Project>? Project{get;set;}
    public ICollection<ProjectAssignment>? Assignments{get;set;}
}