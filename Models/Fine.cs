namespace LibraryApp.Models
{
    public class Fine // штраф за просроченный возврат книги
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        // Navigations
        public int UserId { get; set; }
        public int LoanId { get; set; }

        // * - 1 relationships
        public User User { get; set; } = null!;
        public Loan Loan { get; set; } = null!;
    }
}
