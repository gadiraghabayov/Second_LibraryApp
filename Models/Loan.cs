using LibraryApp.Models.Enums;

namespace LibraryApp.Models
{
    public class Loan // выдача книги пользователю. Содержит дату выдачи, срок возврата, статус.
    {
        public int Id { get; set; }
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow; // Дата выдачи 
        public DateTime DueDate { get; set; } // Срок(дата) возврата
        public DateTime? ReturnedAt { get; set; }  // Дата фактического возврата. Не вернули == NULL, вернули == дата возврата

        public LoanStatus Status { get; set; } = LoanStatus.Active; 

        // Navigations
        public int UserId { get; set; }
        public int BookCopyId { get; set; }

        // * - 1 relationships
        public User User { get; set; } = null!;
        public BookCopy BookCopy { get; set; } = null!;

        // 1 -1 relationship
        public Fine? Fine { get; set; } 
    }
}
