using System.ComponentModel.DataAnnotations;
using LibraryApp.Models.Enums;

namespace LibraryApp.Dto
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpirationDate { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Active;
        public int UserId { get; set; }
        public int BookId { get; set; }
    }

    public class CreateReservationDto
    {
        [Required]
        public DateTime ExpirationDate { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookId { get; set; }
    }

    public class UpdateReservationDto
    {
        [Required]
        public ReservationStatus Status { get; set; }
    }


}
