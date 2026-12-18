
namespace LibraryManagementSystem.Application.Dtos
{
    public class ReservationRequestDto
    {
        public DateTime ReservationDate { get; set; } = DateTime.UtcNow;
    }
}
