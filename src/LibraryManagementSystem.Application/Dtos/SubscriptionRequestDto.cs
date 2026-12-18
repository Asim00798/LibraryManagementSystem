using LibraryManagementSystem.Application.Security.Dtos;
using LibraryManagementSystem.Domain.Circulation.Memberships;

namespace LibraryManagementSystem.Application.Dtos
{
    public class SubscriptionRequestDto
    {
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; }
        public UserRequestDto User { get; set; } = null!;
        public MembershipType MembershipType { get; set; } = MembershipType.Basic;
        public string BranchName { get; set; } = string.Empty;
        public PaymentlogRequestDto PaymentlogRequest { get; set; } = null!;

    }
}
