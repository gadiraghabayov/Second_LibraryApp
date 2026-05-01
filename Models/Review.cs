namespace LibraryApp.Models
{
    public class Review // отзыв пользователя на книгу
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigations
        public int UserId { get; set; }
        public int BookId { get; set; }

        // * - 1 relationships
        public User User { get; set; } = null!;
        public Book Book { get; set; } = null!;


    }
}
