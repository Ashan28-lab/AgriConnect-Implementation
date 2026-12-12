
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models;

public class FarmerProfileViewModel
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your region.")]
    [StringLength(100)]
    public string Region { get; set; } = string.Empty;
}
