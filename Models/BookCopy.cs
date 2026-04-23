using LibraryApp.Models.Enums;

namespace LibraryApp.Models
{
    public class BookCopy
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; } = string.Empty;
        public CopyStatus Status { get; set; } = CopyStatus.Available;

        // Navigations
        public int BookId { get; set; }

        // * - 1 relationship
        public Book Book { get; set; } = null!;

        // 1 - * relationship
        public ICollection<Loan> Loans { get; set; } = [];


    }
}
