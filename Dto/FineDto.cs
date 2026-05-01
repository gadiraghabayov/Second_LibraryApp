using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Dto
{
    public class FineDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int UserId { get; set; }
        public int LoanId { get; set; }
    }

    public class  CreateFineDto
    {
        [Required]
        [Range(0.01, 10000)]
        public decimal Amount { get; set; }


        [Required]
        public int UserId { get; set; }


        [Required]
        public int LoanId { get; set; }
    }

    public class UpdateFineDto
    {
        [Required]
        public bool IsPaid { get; set; }
    }   
}
