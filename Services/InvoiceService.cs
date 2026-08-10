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
            // =========================
            // 1. CUSTOMER VALIDATION
            // =========================

            if (string.IsNullOrWhiteSpace(dto.CustomerName))
                throw new Exception("Customer name is required.");

            if (string.IsNullOrWhiteSpace(dto.Whatsapp))
                throw new Exception("WhatsApp number is required.");

            // =========================
            // 2. DISCOUNT VALIDATION
            // =========================

            if (dto.Discount < 0 || dto.Discount > 100)
                throw new Exception(
                    "Discount must be between 0 and 100 percent.");

            // =========================
            // 3. FIND CUSTOMER BY WHATSAPP
            // =========================

            var customer = await _customerRepository
                .GetCustomerByWhatsappAsync(dto.Whatsapp);

            // =========================
            // 4. CREATE CUSTOMER IF NOT FOUND
            // =========================

            if (customer == null)
            {
                customer = new Customer
                {
                    Name = dto.CustomerName,
                    Whatsapp = dto.Whatsapp,
                    Address = dto.Address
                };

                customer = await _customerRepository
                    .AddCustomerAsync(customer);
            }
            else
            {
                // Update existing customer information
                customer.Name = dto.CustomerName;
                customer.Address = dto.Address;
            }

            // =========================
            // 5. ITEM VALIDATION
            // =========================

            if (dto.Items == null || dto.Items.Count == 0)
                throw new Exception("At least one item is required.");

            // =========================
            // 6. GENERATE INVOICE NUMBER
            // =========================

            int nextNo = await _invoiceRepository
                .GetNextInvoiceNumberAsync();

            decimal grossAmount = 0;

            var invoice = new Invoice
            {
                InvoiceNumber = $"INV{nextNo:D4}",
                InvoiceDate = dto.InvoiceDate ?? DateTime.Now,
                CustomerId = customer.Id,
                Discount = dto.Discount
            };

            // =========================
            // 7. PROCESS INVOICE ITEMS
            // =========================

            foreach (var dtoItem in dto.Items)
            {
                // Item ID validation
                if (dtoItem.ItemId <= 0)
                {
                    throw new Exception(
                        "A valid item must be selected.");
                }

                // Get item from database
                var item = await _itemRepository
                    .GetItemByIdAsync(dtoItem.ItemId);

                if (item == null)
                {
                    throw new Exception(
                        $"Item with Id {dtoItem.ItemId} not found.");
                }

                // Quantity validation
                if (dtoItem.Quantity <= 0)
                {
                    throw new Exception(
                        "Quantity must be greater than zero.");
                }

                // =========================
                // 8. UNIT PRICE
                // =========================

                // Database price by default
                decimal unitPrice = item.Price;

                // If user changed the price
                if (dtoItem.UnitPrice.HasValue)
                {
                    if (dtoItem.UnitPrice.Value < 0)
                    {
                        throw new Exception(
                            "Unit price cannot be negative.");
                    }

                    unitPrice = dtoItem.UnitPrice.Value;
                }

                // =========================
                // 9. AMOUNT CALCULATION
                // =========================

                decimal amount = dtoItem.Quantity * unitPrice;

                grossAmount += amount;

                invoice.InvoiceItems.Add(new InvoiceItem
                {
                    ItemId = item.Id,
                    Quantity = dtoItem.Quantity,
                    UnitPrice = unitPrice,
                    Amount = amount
                });
            }

            // =========================
            // 10. GROSS AMOUNT
            // =========================

            invoice.GrossAmount = grossAmount;

            // =========================
            // 11. DISCOUNT CALCULATION
            // =========================

            decimal discountAmount =
                invoice.GrossAmount * invoice.Discount / 100;

            // =========================
            // 12. NET AMOUNT
            // =========================

            invoice.NetAmount =
                invoice.GrossAmount - discountAmount;

            if (invoice.NetAmount < 0)
            {
                throw new Exception(
                    "Discount cannot make the invoice total negative.");
            }

            // =========================
            // 13. SAVE INVOICE
            // =========================

            return await _invoiceRepository
                .AddInvoiceAsync(invoice);
        }

        public async Task<List<Invoice>> GetAllInvoicesAsync()
        {
            return await _invoiceRepository
                .GetAllInvoicesAsync();
        }

        public async Task<string> GetNextInvoiceNumberAsync()
        {
            int nextNo = await _invoiceRepository.GetNextInvoiceNumberAsync();
            return $"INV{nextNo:D4}";
        }
    }
}