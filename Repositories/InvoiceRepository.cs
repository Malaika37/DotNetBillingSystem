using BillingSystem.Data;
using BillingSystem.Interfaces;
using BillingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly BillingDbContext _context;

        public InvoiceRepository(BillingDbContext context)
        {
            _context = context;
        }

        public async Task<Invoice> AddInvoiceAsync(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task<List<Invoice>> GetAllInvoicesAsync()
        {
            return await _context.Invoices
                .Include(x => x.Customer)
                .Include(x => x.InvoiceItems)
                .ThenInclude(x => x.Item)
                .ToListAsync();
        }
        public async Task<int> GetNextInvoiceNumberAsync()
        {
            if(!await _context.Invoices.AnyAsync())
            {
                return 1;
               
            }
            return await _context.Invoices.MaxAsync(x => x.Id) + 1;
        }

        public async Task<Invoice?> GetInvoiceByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(x => x.Customer)
                .Include(x => x.InvoiceItems)
                .ThenInclude(x => x.Item)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

    }
}