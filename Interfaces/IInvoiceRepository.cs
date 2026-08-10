using BillingSystem.Models;
namespace BillingSystem.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<Invoice> AddInvoiceAsync(Invoice invoice);
        Task<List<Invoice>> GetAllInvoicesAsync();

        Task<int> GetNextInvoiceNumberAsync();

        Task<Invoice?> GetInvoiceByIdAsync(int id);
    }
}