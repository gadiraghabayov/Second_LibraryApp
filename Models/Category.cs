namespace LibraryApp.Models
{
    public class Category // жанр книги
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigations

        // * - * relationship
        public ICollection<BookCategory> BookCategories { get; set; } = [];

    }
} 
