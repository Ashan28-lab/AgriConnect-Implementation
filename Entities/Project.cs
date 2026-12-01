using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentProjectApi.Entities;

public class Project
{
    [Key]
    public int Id{get;set;}
    [Required]
    [EmailAddress]
    [MaxLength(200)]

    public string Title{get;set;}=string.Empty;
    [Required]
    [MaxLength]


    public string Description{get;set;}=string.Empty;
    [Required]

    public int LecturerId{get;set;}
    [ForeignKey(nameof(LecturerId))]

    public User? Lecturer{get;set;}

    public DateTime CreateAt{get;set;}=DateTime.UtcNow;

    public ICollection<ProjectAssignment>?Assignments{get;set;}

}