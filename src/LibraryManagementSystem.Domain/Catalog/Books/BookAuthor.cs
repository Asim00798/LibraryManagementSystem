using LibraryManagementSystem.Domain.Catalog.Authors;
using LibraryManagementSystem.Domain.Shared.Abstractions;

namespace LibraryManagementSystem.Domain.Catalog.Books
{
    public class BookAuthor : BaseEntity
    {
        // Many <-> Many Join Table between Author and BookTitle
        public int BookTitleId { get; set; }
        public int AuthorId { get; set; }

        // Navigation
        public BookTitle BookTitle { get; set; } = null!;
        public Author Author { get; set; } = null!;

        public override void Validate()
        {
            base.Validate();
        }
    }

}
