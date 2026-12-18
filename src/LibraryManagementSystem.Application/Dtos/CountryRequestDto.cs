
namespace LibraryManagementSystem.Application.Dtos
{
    public class CountryRequestDto
    {
        public string Name { get; set; } = string.Empty;

        // ISO code (required, 2 or 3 letters)
        public string ISOCode { get; set; } = string.Empty;
    }
}
