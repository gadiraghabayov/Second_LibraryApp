using System.ComponentModel.DataAnnotations;
using LibraryApp.Domain.Enums;

namespace LibraryApp.Dto
{
    public class BookCopyDto 
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; } = string.Empty;
        public CopyStatus Status { get; set; }
        public int BookId { get; set; }
    }

    public class CreateBookCopyDto
    {
        [Required]
        [MaxLength(50)]
        public string InventoryNumber { get; set; } = string.Empty;

        [Required]
        public int BookId { get; set; }
    }

    public class UpdateBookCopyDto
    {
        [Required]
        [MaxLength(100)]
        public string InventoryNumber { get; set; } = string.Empty;

        [Required]
        public CopyStatus Status { get; set; }
    }
}
