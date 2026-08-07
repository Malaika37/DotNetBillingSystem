using BillingSystem.Models;
namespace BillingSystem.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer> AddCustomerAsync(Customer customer);
        Task<List<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByWhatsappAsync(string whatsapp);
        Task<Customer?> GetCustomerByIdAsync(int id);

    }
}
