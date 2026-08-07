using BillingSystem.DTOs;
using BillingSystem.Models;

namespace BillingSystem.Interfaces
{
    public interface IItemService
    {
        Task<Item> CreateItemAsync(ItemDto dto);
        Task<List<Item>> GetAllItemsAsync();
    }
}
