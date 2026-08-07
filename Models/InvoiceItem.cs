using System.ComponentModel.DataAnnotations;

namespace BillingSystem.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }

        [Required]
        public int InvoiceId { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        public decimal Amount { get; set; }

        public Invoice Invoice { get; set; } = null!;

        public Item Item { get; set; } = null!;


    }
}