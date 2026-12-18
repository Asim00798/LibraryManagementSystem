using LibraryManagementSystem.Application.Dtos;

namespace LibraryManagementSystem.Application.Security.Dtos
{
    /// <summary>
    /// Represents the data needed to update a user's profile.
    /// </summary>
    public class UpdateProfileDto
    {
        public PersonRequestDto? Person { get; set; }
        public AddressRequestDto? Address { get; set; }
        public UserRequestDto? User { get; set; }
        public ContactRequestDto? Contact { get; set; }
        public ResidencyRequestDto? Residency { get; set; }
        public NationalityRequestDto? Nationality { get; set; }
    }
}
