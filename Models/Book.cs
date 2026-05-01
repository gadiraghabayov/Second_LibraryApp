namespace LibraryApp.Models
{
    public class Book // Книга в библиотеке
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ISBN { get; set; }
        public int? PublishedYear { get; set; }

        // Navigation 

        // Foreign keys
        public int PublisherId { get; set; }


        // * - 1 relationships
        public Publisher Publisher { get; set; } = null!;

        // 1 - * relationships
        public ICollection<BookCopy> BookCopies { get; set; } = [];
        public ICollection<Reservation> Reservations { get; set; } = [];
        public ICollection<Review> Reviews { get; set; } = [];

        // * - * relationship
        public ICollection<BookAuthor> BookAuthors { get; set; } = [];
        public ICollection<BookCategory> BookCategories  { get; set; } = [];

    }
}