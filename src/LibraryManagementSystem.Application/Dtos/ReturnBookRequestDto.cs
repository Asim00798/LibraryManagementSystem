
namespace LibraryManagementSystem.Application.Dtos
{
    public class ReturnBookRequestDto
    {
        public string Barcode { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}
