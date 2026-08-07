using System.ComponentModel.DataAnnotations;

namespace BillingSystem.DTOs
{
    public class CreateInvoiceItemDto
    {
        [Required]
        public int ItemId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        public decimal Amount { get; set; }
    }
}