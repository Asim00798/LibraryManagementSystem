using LibraryManagementSystem.Domain.Circulation.Borrowings;
using LibraryManagementSystem.Domain.Circulation.Subscriptions;
using LibraryManagementSystem.Domain.Payment;
using LibraryManagementSystem.Domain.People;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Domain.Entities.Security
{
    public class User : IdentityUser<Guid>
    {
        // Required 1–1 link: User must originate from Registration
        public Guid RegistrationId { get; set; }
        public Registration Registration { get; set; } = null!;

        // Subscriptions etc.
        public ICollection<Subscription>? Subscriptions { get; set; }
        public ICollection<PaymentLog>? PaymentLogs { get; set; }
        public ICollection<Borrowing>? Borrowings { get; set; }
        public ICollection<Review>? Reviews { get; set; }
    }

}
