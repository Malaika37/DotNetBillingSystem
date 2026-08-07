using BillingSystem.DTOs;
using BillingSystem.Models;
namespace BillingSystem.Interfaces
{
    public interface ICustomerService
    {
        Task<Customer> CreateCustomerAsync(CreateCustomerDto dto);
        Task<List<Customer>> GetAllCustomersAsync();
    }
}
