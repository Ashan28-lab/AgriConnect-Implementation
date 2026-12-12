using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models
{
    public class SupplierProfileViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(120)]
        public string BusinessName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ContactPerson { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [StringLength(100)]
        public string Region { get; set; } = string.Empty;
    }
}