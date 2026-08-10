using System.ComponentModel.DataAnnotations;

namespace BillingSystem.DTOs
{
    public class CreateInvoiceItemDto
    {
      
        public int ItemId { get; set; }

    
        public int Quantity { get; set; } = 1;

       
        public decimal? UnitPrice { get; set; }
    }
}