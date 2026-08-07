using BillingSystem.DTOs;
using BillingSystem.Interfaces;
using BillingSystem.Models;

namespace BillingSystem.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IItemRepository _itemRepository;

        public InvoiceService(
            IInvoiceRepository invoiceRepository,
            ICustomerRepository customerRepository,
            IItemRepository itemRepository)
        {
            _invoiceRepository = invoiceRepository;
            _customerRepository = customerRepository;
            _itemRepository = itemRepository;
        }

        public async Task<Invoice> CreateInvoiceAsync(CreateInvoiceDto dto)
        {
            // Customer Validation
            var customer = await _customerRepository.GetCustomerByIdAsync(dto.CustomerId);

            if (customer == null)
                throw new Exception("Customer not found.");

            // Generate Next Invoice Number
            int nextNo = await _invoiceRepository.GetNextInvoiceNumberAsync();

            decimal grossAmount = 0;

            var invoice = new Invoice
            {
                InvoiceNumber = $"INV{nextNo:D4}",
                InvoiceDate = dto.InvoiceDate == default ? DateTime.Now : dto.InvoiceDate,
                CustomerId = dto.CustomerId,
                Discount = dto.Discount
            };

            foreach (var dtoItem in dto.Items)
            {
                var item = await _itemRepository.GetItemByIdAsync(dtoItem.ItemId);

                if (item == null)
                    throw new Exception($"Item with Id {dtoItem.ItemId} not found.");

                if (dtoItem.Quantity <= 0)
                    throw new Exception("Quantity must be greater than zero.");

                // User changed price? Use that, otherwise use DB price.
                decimal unitPrice = dtoItem.UnitPrice > 0
                    ? dtoItem.UnitPrice
                    : item.Price;

                decimal amount = unitPrice * dtoItem.Quantity;

                grossAmount += amount;

                invoice.InvoiceItems.Add(new InvoiceItem
                {
                    ItemId = item.Id,
                    Quantity = dtoItem.Quantity,
                    UnitPrice = unitPrice,
                    Amount = amount
                });
            }

            invoice.GrossAmount = grossAmount;
            invoice.NetAmount = grossAmount - invoice.Discount;

            return await _invoiceRepository.AddInvoiceAsync(invoice);
        }

        public async Task<List<Invoice>> GetAllInvoicesAsync()
        {
            return await _invoiceRepository.GetAllInvoicesAsync();
        }
    }
}