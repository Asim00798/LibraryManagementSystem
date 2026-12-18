using LibraryManagementSystem.Domain.People;

namespace LibraryManagementSystem.Application.Dtos
{
    public class PersonRequestDto
    {
        // Personal Info
        public string FirstName { get; set; } = string.Empty;
        public string? SecondName { get; set; }
        public string? ThirdName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public GenderType Gender { get; set; } = GenderType.Unknown;

        // Optional personal image
        public string? ProfileImageUrl { get; set; }
    }
}
