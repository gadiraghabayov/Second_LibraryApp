namespace LibraryApp.Models
{
    public class Author // Автор книги
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Bio { get; set; }

        // Navigations

        // * - * relationship
        public ICollection<BookAuthor> BookAuthors { get; set; } = [];

    } 
}
