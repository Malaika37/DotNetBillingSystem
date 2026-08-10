using BillingSystem.DTOs;
using BillingSystem.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BillingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _service;
        private readonly IInvoicePdfService _pdfService;

        public InvoiceController(IInvoiceService service, IInvoicePdfService pdfService )
        {
            _service = service;
            _pdfService = pdfService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateInvoiceDto dto)
        {
            var invoice = await _service.CreateInvoiceAsync(dto);
            return Ok(invoice);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var invoices = await _service.GetAllInvoicesAsync();
            return Ok(invoices);
        }

        [HttpGet("next-number")]
        public async Task<IActionResult> GetNextInvoiceNumber()
        {
            var nextNumber = await _service.GetNextInvoiceNumberAsync();
            return Ok(nextNumber);
           
        }

        [HttpGet("{id}/pdf")]
        public async Task<IActionResult> GeneratePdf(int id)
        {
            var pdf = await _pdfService.GenerateInvoicePdfAsync(id);
            if(pdf == null)
            {
                return NotFound("Invoice not found.");
            }
            return File(
                pdf,
                "application/pdf",
                $"Invoice_{id}.pdf"
            );
        }
    }
}