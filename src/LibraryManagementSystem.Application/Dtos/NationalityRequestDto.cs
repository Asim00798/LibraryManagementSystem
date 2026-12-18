using LibraryManagementSystem.Domain.People;

namespace LibraryManagementSystem.Application.Dtos
{
    public class NationalityRequestDto
    {
        public string? NationalIdNumber { get; set; }
        public string? PassportNumber { get; set; }

        // Derived property
        public CitizenshipType CitizenshipType => !string.IsNullOrWhiteSpace(NationalIdNumber)
            ? CitizenshipType.Citizen
            : CitizenshipType.Foreigner;
    }
}
