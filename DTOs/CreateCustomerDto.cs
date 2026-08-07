using System.ComponentModel.DataAnnotations;

namespace BillingSystem.DTOs
{
    public class CreateCustomerDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Whatsapp { get; set; } = string.Empty;

        public string? Address { get; set; }
    }
}