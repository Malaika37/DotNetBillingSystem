using System.ComponentModel.DataAnnotations;

namespace BillingSystem.DTOs
{
    public class CreateInvoiceDto
    {
        public DateTime? InvoiceDate { get; set; }

        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Whatsapp { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;


        public decimal Discount { get; set; } = 0;

        public List<CreateInvoiceItemDto> Items { get; set; } = new();
    }
}