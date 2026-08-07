using BillingSystem.DTOs;
using BillingSystem.Interfaces;
using BillingSystem.Models;

namespace BillingSystem.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<Customer> CreateCustomerAsync(CreateCustomerDto dto)
        {
            var existing = await _repository.GetCustomerByWhatsappAsync(dto.Whatsapp);

            if (existing != null)
                return existing;

            var customer = new Customer
            {
                Name = dto.Name,
                Whatsapp = dto.Whatsapp,
                Address = dto.Address
            };

            return await _repository.AddCustomerAsync(customer);
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _repository.GetAllCustomersAsync();
        }
    }
}