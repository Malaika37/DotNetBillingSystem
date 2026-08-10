using BillingSystem.Interfaces;
using BillingSystem.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BillingSystem.Services
{
    public class InvoicePdfService : IInvoicePdfService
    {
        private readonly IInvoiceRepository _invoiceRepository;

        public InvoicePdfService(IInvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        public async Task<byte[]?> GenerateInvoicePdfAsync(int invoiceId)
        {
            // =========================
            // GET INVOICE FROM DATABASE
            // =========================

            var invoice = await _invoiceRepository
                .GetInvoiceByIdAsync(invoiceId);

            if (invoice == null)
            {
                return null;
            }

            // =========================
            // GENERATE PDF
            // =========================

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);

                    page.DefaultTextStyle(x => x.FontSize(10));

                    // =========================
                    // HEADER
                    // =========================

                    page.Header()
                        .Column(column =>
                        {
                            column.Item()
                                .Text("Billing System")
                                .FontSize(24)
                                .Bold();

                            column.Item()
                                .Text("Invoice")
                                .FontSize(14);

                            column.Item()
                                .PaddingTop(10)
                                .LineHorizontal(1);
                        });


                    // =========================
                    // CONTENT
                    // =========================

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            // =========================
                            // INVOICE + CUSTOMER INFO
                            // =========================

                            column.Item()
                                .Row(row =>
                                {
                                    // LEFT SIDE
                                    row.RelativeItem()
                                        .Column(left =>
                                        {
                                            left.Item()
                                                .Text(
                                                    $"Invoice Number: {invoice.InvoiceNumber}"
                                                )
                                                .Bold();

                                            left.Item()
                                                .Text(
                                                    $"Invoice Date: {invoice.InvoiceDate:dd/MM/yyyy}"
                                                );
                                        });


                                    // RIGHT SIDE
                                    row.RelativeItem()
                                        .Column(right =>
                                        {
                                            right.Item()
                                                .Text("Customer")
                                                .Bold();

                                            right.Item()
                                                .Text(invoice.Customer.Name);

                                            right.Item()
                                                .Text(
                                                    $"WhatsApp: {invoice.Customer.Whatsapp}"
                                                );

                                            if (!string.IsNullOrWhiteSpace(
                                                invoice.Customer.Address))
                                            {
                                                right.Item()
                                                    .Text(
                                                        invoice.Customer.Address
                                                    );
                                            }
                                        });
                                });


                            // =========================
                            // SPACE
                            // =========================

                            column.Item()
                                .PaddingVertical(20);


                            // =========================
                            // ITEMS TABLE
                            // =========================

                            column.Item()
                                .Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(35);
                                        columns.RelativeColumn(3);
                                        columns.ConstantColumn(60);
                                        columns.ConstantColumn(80);
                                        columns.ConstantColumn(80);
                                    });


                                    // =========================
                                    // TABLE HEADER
                                    // =========================

                                    table.Header(header =>
                                    {
                                        header.Cell()
                                            .Element(CellStyle)
                                            .Text("#")
                                            .Bold();

                                        header.Cell()
                                            .Element(CellStyle)
                                            .Text("Item")
                                            .Bold();

                                        header.Cell()
                                            .Element(CellStyle)
                                            .Text("Qty")
                                            .Bold();

                                        header.Cell()
                                            .Element(CellStyle)
                                            .Text("Unit Price")
                                            .Bold();

                                        header.Cell()
                                            .Element(CellStyle)
                                            .Text("Amount")
                                            .Bold();
                                    });


                                    // =========================
                                    // TABLE ITEMS
                                    // =========================

                                    int number = 1;

                                    foreach (var invoiceItem in invoice.InvoiceItems)
                                    {
                                        table.Cell()
                                            .Element(CellStyle)
                                            .Text(number.ToString());

                                        table.Cell()
                                            .Element(CellStyle)
                                            .Text(invoiceItem.Item.Name);

                                        table.Cell()
                                            .Element(CellStyle)
                                            .Text(
                                                invoiceItem.Quantity.ToString()
                                            );

                                        table.Cell()
                                            .Element(CellStyle)
                                            .Text(
                                                $"Rs. {invoiceItem.UnitPrice:N2}"
                                            );

                                        table.Cell()
                                            .Element(CellStyle)
                                            .Text(
                                                $"Rs. {invoiceItem.Amount:N2}"
                                            );

                                        number++;
                                    }
                                });


                            // =========================
                            // TOTALS
                            // =========================

                            column.Item()
                                .PaddingTop(20)
                                .AlignRight()
                                .Column(total =>
                                {
                                    total.Item()
                                        .Text(
                                            $"Gross Amount: Rs. {invoice.GrossAmount:N2}"
                                        );

                                    total.Item()
                                        .Text(
                                            $"Discount: {invoice.Discount:N2}%"
                                        );

                                    total.Item()
                                        .PaddingTop(5)
                                        .Text(
                                            $"Net Amount: Rs. {invoice.NetAmount:N2}"
                                        )
                                        .Bold()
                                        .FontSize(14);
                                });
                        });


                    // =========================
                    // FOOTER
                    // =========================

                    page.Footer()
                        .AlignCenter()
                        .Text("Thank you for your business.");
                });

            }).GeneratePdf();
        }


        // =========================
        // TABLE CELL STYLE
        // =========================

        private static IContainer CellStyle(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(5);
        }
    }
}