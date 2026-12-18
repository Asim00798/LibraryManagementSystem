using LibraryManagementSystem.Domain.Shared.Abstractions;
using LibraryManagementSystem.Domain.Shared.Entities;

namespace LibraryManagementSystem.Domain.Catalog.Books
{
    public class Publisher : BaseEntity
    {
        public Guid Id { get; set; } //Primary Key
        public string Name { get; set; } = string.Empty;
        public Guid? AddressId { get; set; }

        // Navigation
        public Address? Address { get; set; }
        public ICollection<BookTitle>? BookTitles { get; set; }
        public ICollection<BookCopy>? BookCopies { get; set; }

        // Business rules
        public override void Validate()
        {
            base.Validate();

            if (string.IsNullOrWhiteSpace(Name))
                throw new InvalidOperationException("Publisher Name is required.");
        }
    }

}
