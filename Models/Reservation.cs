using LibraryApp.Models.Enums;
namespace LibraryApp.Models
{
    public class Reservation // ронирование книги пользователем
    {
        public int Id { get; set; }
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpirationDate { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Active;

        // Navigations
        public int UserId { get; set; }
        public int BookId { get; set; }

        // * - 1 relationships
        public User User { get; set; } = null!;
        public Book Book { get; set; } = null!;
    }
}
