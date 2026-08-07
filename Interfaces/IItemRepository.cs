using BillingSystem.Models;
namespace BillingSystem.Interfaces
{
    public interface IItemRepository
    {
        Task<Item> AddItemAsync(Item item);
        Task<List<Item>> GetAllItemsAsync();
        Task<Item?> GetItemByNameAsync(string name);

        Task<Item?> GetItemByIdAsync(int id);
    }
}
