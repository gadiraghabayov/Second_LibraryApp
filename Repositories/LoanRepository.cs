namespace LibraryApp.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly AppDbContext _appDbContext;

        public LoanRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public ICollection<Loan> GetLoans()
        {
            return _appDbContext.Loans.OrderBy(l => l.Id).ToList();
        }

        public Loan GetLoan(int loanId)
        {
            return _appDbContext.Loans.FirstOrDefault(l => l.Id == loanId)!;
        }

        public ICollection<Loan> GetLoansByUserId(int userId)
        {
            return _appDbContext.Loans
                .Where(l => l.UserId == userId)
                .OrderBy(l => l.Id)
                .ToList();
        }

        public ICollection<Loan> GetLoansByBookCopyId(int bookcopyId)
        {
            return _appDbContext.Loans
                .Where(l => l.BookCopyId == bookcopyId)
                .OrderBy(l => l.Id)
                .ToList();
        }

       

        public bool LoanExists(int loanId)
        {
            return _appDbContext.Loans.Any(l => l.Id == loanId);
        }

        public bool CreateLoan(Loan loan)
        {

            _appDbContext.Loans.Add(loan);
            return Save();
        }

        public bool UpdateLoan(Loan loan)
        {
            _appDbContext.Loans.Update(loan);
            return Save();
        }

        public bool DeleteLoan(Loan loan)
        {
            _appDbContext.Loans.Remove(loan);
            return Save();
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }



    }
}
