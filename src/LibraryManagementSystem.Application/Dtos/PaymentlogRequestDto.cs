using LibraryManagementSystem.Domain.Payment;
using LibraryManagementSystem.Domain.Shared.Enums;

namespace LibraryManagementSystem.Application.Dtos
{
    public class PaymentlogRequestDto
    {
        // -----------------
        // Payment details
        // -----------------
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public PaymentType PaymentType { get; set; } = PaymentType.None;
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.None;
        public Currency Currency { get; set; } = Currency.AED; // Default ISO currency code
        public string? TransactionReference { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? Notes { get; set; } // Optional reason for fine
        public FineReason? FineReason { get; set; }
    }
}
