using BillingSystem.DTOs;
using BillingSystem.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BillingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly IItemService _service;

        public ItemController(IItemService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ItemDto dto)
        {
            var item = await _service.CreateItemAsync(dto);
            return Ok(item);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllItemsAsync();
            return Ok(items);
        }
    }
}