
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.DTOs;

public class RecommendationCreateDto
{
    public Guid OfficerId { get; set; }

    public Guid FarmerId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    [StringLength(100)]
    public string Category { get; set; } = string.Empty;
}
