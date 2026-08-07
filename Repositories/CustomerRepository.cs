using BillingSystem.Data;
using BillingSystem.Interfaces;
using BillingSystem.Models;
using Microsoft.EntityFrameworkCore;
namespace BillingSystem.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly BillingDbContext _context;
        public CustomerRepository(BillingDbContext context)
        {
            _context = context;
        }
        public async Task<Customer> AddCustomerAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }
        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.ToListAsync();
        }
        public async Task<Customer?> GetCustomerByWhatsappAsync(string whatsapp)
        {
            return await _context.Customers.FirstOrDefaultAsync(x => x.Whatsapp == whatsapp);
        }
        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }
    }
}
