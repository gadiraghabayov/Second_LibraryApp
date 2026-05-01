namespace LibraryApp.Repositories.Interfaces
{
    public interface IFineRepository
    {
        ICollection<Fine> GetFines();
        ICollection<Fine> GetFinesByUserId(int userId);
        ICollection<Fine> GetFinesByLoanId(int loanId);
        Fine GetFine(int fineId);
        bool FineExists(int fineId);
        bool CreateFine(Fine fine);
        bool UpdateFine(Fine fine);
        bool DeleteFine(Fine fine);
        bool Save();
    }
}
