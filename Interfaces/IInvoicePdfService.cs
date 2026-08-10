namespace BillingSystem.Interfaces
{
    public interface IInvoicePdfService
    {
Task<byte[]?> GenerateInvoicePdfAsync(int invoiceId);
    }
}