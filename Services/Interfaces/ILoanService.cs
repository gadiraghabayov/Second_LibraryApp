using LibraryApp.Domain.Entities.LoanEntity;

namespace LibraryApp.Services.Interfaces
{
    public interface ILoanService 
    {
        void ValidateLoan(int userId, int bookCopyId);
        int GetOverdueDays(Loan loan);
        decimal CalculateFine(Loan loan);
        bool IsOverdue(Loan loan);
        bool CreateLoan(Loan loan); 
        bool ReturnLoan(Loan loan);
        


    }
}
