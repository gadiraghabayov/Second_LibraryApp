namespace LibraryApp.Services.Interfaces
{
    public interface ILoanService
    {
        int GetOverdueDays(Loan loan);
        decimal CalculateFine(Loan loan);
        bool IsOverdue(Loan loan);
        bool CreateLoan(Loan loan); 
        bool ReturnLoan(Loan loan);
        


    }
}
