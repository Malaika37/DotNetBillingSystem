using System.ComponentModel.DataAnnotations;

namespace BillingSystem.Models
{
    public class Invoice
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string InvoiceNumber { get; set; } = string.Empty;
        [Required]
        public DateTime InvoiceDate { get; set; }
        [Required]
        public int CustomerId { get; set; }
        
        public decimal GrossAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        public Customer Customer { get; set; } = null!;

        public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    }
}
