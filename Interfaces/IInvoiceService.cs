using BillingSystem.DTOs;
using BillingSystem.Models;

namespace BillingSystem.Interfaces
{
    public interface IInvoiceService
    {
        Task<Invoice> CreateInvoiceAsync(CreateInvoiceDto dto);
        Task<List<Invoice>> GetAllInvoicesAsync();

        Task<string> GetNextInvoiceNumberAsync();
    }
}