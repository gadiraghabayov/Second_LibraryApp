namespace LibraryApp.Repositories.Interfaces
{
    public interface ILoanRepository
    {
        ICollection<Loan> GetLoans();
        ICollection<Loan> GetLoansByUserId(int userId);
        ICollection<Loan> GetLoansByBookCopyId(int bookcopyId);
        Loan GetLoan (int loanid);
        bool LoanExists(int loanid); 
        bool CreateLoan(Loan loan);
        bool UpdateLoan(Loan loan);
        bool DeleteLoan(Loan loan);
        bool Save();

    }
}
