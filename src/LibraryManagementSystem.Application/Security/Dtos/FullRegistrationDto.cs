using LibraryManagementSystem.Application.Dtos;

namespace LibraryManagementSystem.Application.Security.Dtos
{
    public class FullRegistrationDto
    {
        public AddressRequestDto Address { get; set; } = null!;
        public PersonRequestDto Person { get; set; } = null!;
        public UserRequestDto User { get; set; } = null!;

        //Optional
        public ContactRequestDto? ContactRequestDto { get; set; }
        public ResidencyRequestDto? Residency { get; set; }
        public NationalityRequestDto? Nationality { get; set; }
    }
}
