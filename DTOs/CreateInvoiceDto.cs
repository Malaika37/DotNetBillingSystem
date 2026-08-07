using System.ComponentModel.DataAnnotations;

namespace BillingSystem.DTOs
{
    public class CreateInvoiceDto
    {
        [Required]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        public DateTime InvoiceDate { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public decimal GrossAmount { get; set; }

        public decimal Discount { get; set; }

        [Required]
        public decimal NetAmount { get; set; }

        public List<CreateInvoiceItemDto> Items { get; set; } = new();
    }
}