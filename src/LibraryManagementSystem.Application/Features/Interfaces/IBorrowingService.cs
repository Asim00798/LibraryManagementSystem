using LibraryManagementSystem.Domain.Circulation.Borrowings;

namespace LibraryManagementSystem.Application.Features.Interfaces
{
    public interface IBorrowingService
    {
        Task<string> BorrowBook(string bookTitle, string branchName, string username);
        Task<IEnumerable<Borrowing>> GetUserBorrowings(string username);
        Task<IEnumerable<Borrowing>> GetOverdueBorrowings();
        Task<string> ReturnBook(string bookCopyBarCode, string username);
    }
}
