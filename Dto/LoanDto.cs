using System.ComponentModel.DataAnnotations;
using LibraryApp.Models.Enums;

namespace LibraryApp.Dto
{
    public class LoanDto
    {
        public int Id { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public LoanStatus Status { get; set; }
        public int UserId { get; set; }
        public int BookCopyId { get; set; }
    }


    public class CreateLoanDto
    {
        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookCopyId { get; set; }
    }

    public class UpdateLoanDto
    {
        public DateTime? ReturnedAt { get; set; }

        [Required]
        public LoanStatus Status { get; set; }
    }


}
