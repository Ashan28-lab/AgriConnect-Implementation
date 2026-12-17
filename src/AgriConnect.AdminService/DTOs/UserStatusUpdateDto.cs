using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdminService.DTOs;

public class UserStatusUpdateDto
{
    [Required]
    [StringLength(30)]
    public string NewStatus { get; set; } = string.Empty;

    public Guid ChangedByAdminId { get; set; }

    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string SourceService { get; set; } = string.Empty;
}