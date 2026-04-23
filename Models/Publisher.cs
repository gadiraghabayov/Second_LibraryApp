namespace LibraryApp.Models
{
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigations

        // 1 - * relationship
        public ICollection<Book> Books { get; set; } = [];
    }
}
