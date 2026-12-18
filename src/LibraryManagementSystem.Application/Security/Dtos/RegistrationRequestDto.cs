using LibraryManagementSystem.Domain.People;

namespace LibraryManagementSystem.Application.Security.Dtos
{
    public class RegistrationRequestDto
    {
        public RegistrationStatus Status { get; set; } = RegistrationStatus.Pending;
    }
}
