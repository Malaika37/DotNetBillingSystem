using BillingSystem.Data;
using BillingSystem.Interfaces;
using BillingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly BillingDbContext _context;

        public ItemRepository(BillingDbContext context)
        {
            _context = context;
        }

        public async Task<Item> AddItemAsync(Item item)
        {
            _context.Items.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<List<Item>> GetAllItemsAsync()
        {
            return await _context.Items.ToListAsync();
        }

        public async Task<Item?> GetItemByNameAsync(string name)
        {
            return await _context.Items.FirstOrDefaultAsync(x => x.Name == name);
        }
        public async Task<Item?> GetItemByIdAsync(int id)
        {
            return await _context.Items.FindAsync(id);
        }
    }
}

