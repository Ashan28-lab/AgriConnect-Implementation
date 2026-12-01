
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentProjectApi.Entities;

public class ProjectAssignment
{
    [Key]
    public int Id{get;set;}
    [Required]

    public int ProjectId{get;set;}
    [ForeignKey(nameof(ProjectId))]

    public Project? Project{get;set;}
    [Required]

    public int StudentId{get;set;}
    [ForeignKey(nameof(StudentId))]
    public User? Student{get; set;}

    public string Status{get;set;}="Assigned";

    public DateTime AssignedAt{get;set;}=DateTime.UtcNow;

    public ICollection<ProjectAssignment>? ProjectAssignments{get;set;}
}