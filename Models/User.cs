namespace LibraryApp.Models
{
    public class User // пользователь библиотеки. Может быть обычным читателем, библиотекарем или администратором.
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role  { get; set; } = UserRole.User;
        public decimal Balance { get; set; } = 0m;

        // Refresh Token
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        // Navigations

        // 1 - * relationship
        public ICollection<Loan> Loans { get; set; } = [];
        public ICollection<Fine> Fines { get; set; } = [];
        public ICollection<Reservation> Reservations { get; set; } = [];
        public ICollection<Review> Reviews { get; set; } = [];



    }
}
