using Microsoft.EntityFrameworkCore;
using StudentProjectApi.Entities;

namespace StudentProjectApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectAssignment> ProjectAssignments { get; set; }

    // Called by EF Core when the model is being built.
    // Use this to customize how tables, columns, and relationships are created.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Always call the base method first.
        base.OnModelCreating(modelBuilder);

        // Configure the User table
        modelBuilder.Entity<User>(entity =>
        {
            // Username must be unique across all users
            entity.HasIndex(e => e.Username).IsUnique();

            // Email must be unique across all users
            entity.HasIndex(e => e.Email).IsUnique();

            // If Role is not specified, default it to "Student"
            entity.Property(e => e.Role).HasDefaultValue("Student");
        });

        // Configure the Project table and its relationship with User (Lecturer)
        modelBuilder.Entity<Project>(entity =>
        {
            // Each Project has one Lecturer (User)
            entity.HasOne(p => p.Lecturer)
                  // A Lecturer can have many Projects
                  .WithMany(u => u.Project)
                  // The foreign key column in Project table is LecturerId
                  .HasForeignKey(p => p.LecturerId)
                  // When deleting a Lecturer, prevent deletion if they have projects
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure the ProjectAssignment table (links Projects and Students)
        modelBuilder.Entity<ProjectAssignment>(entity =>
        {
            // Each Assignment is for one Project
            entity.HasOne(pa => pa.Project)
                  // A Project can have many Assignments
                  .WithMany(p => p.Assignments)
                  // The foreign key column is ProjectId
                  .HasForeignKey(pa => pa.ProjectId)
                  // When deleting a Project, also delete its Assignments
                  .OnDelete(DeleteBehavior.Cascade);

            // Each Assignment is for one Student (User)
            entity.HasOne(pa => pa.Student)
                  // A Student can have many Assignments
                  .WithMany(u => u.Assignments)
                  // The foreign key column is StudentId
                  .HasForeignKey(pa => pa.StudentId)
                  // When deleting a Student, prevent deletion if they have assignments
                  .OnDelete(DeleteBehavior.Restrict);

            // A student can only be assigned to a specific project once
            // (ProjectId + StudentId combination must be unique)
            entity.HasIndex(pa => new { pa.ProjectId, pa.StudentId }).IsUnique();
        });
    }
}
    
        
    
