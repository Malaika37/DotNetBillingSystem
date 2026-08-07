using BillingSystem.DTOs;
using BillingSystem.Interfaces;
using BillingSystem.Models;

namespace BillingSystem.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _repository;

        public ItemService(IItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<Item> CreateItemAsync(ItemDto dto)
        {
            var existing = await _repository.GetItemByNameAsync(dto.Name);

            if (existing != null)
                return existing;

            var item = new Item
            {
                Name = dto.Name,
                Price = dto.Price
            };

            return await _repository.AddItemAsync(item);
        }

        public async Task<List<Item>> GetAllItemsAsync()
        {
            return await _repository.GetAllItemsAsync();
        }
    }
}