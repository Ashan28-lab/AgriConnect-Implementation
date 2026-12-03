
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.Entities;

public class Recommendation
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OfficerId { get; set; }

    // Reference to the farmer in Farmer Service
    public Guid FarmerId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    public bool IsPublished { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
