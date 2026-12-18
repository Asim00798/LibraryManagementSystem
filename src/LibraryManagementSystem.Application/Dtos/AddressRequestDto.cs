using LibraryManagementSystem.Domain.Shared.Enums;

namespace LibraryManagementSystem.Application.Dtos
{
    public class AddressRequestDto
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        // Optional because not every country has "states"
        public string? State { get; set; }
        public string? LocationMapUrl { get; set; } = null;
        // Strongly typed instead of string
        public AddressType Type { get; set; } = AddressType.Generic;
    }
}
