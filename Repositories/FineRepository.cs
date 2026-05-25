namespace LibraryApp.Repositories
{
    public class FineRepository : IFineRepository
    {
        private readonly AppDbContext _appDbContext;

        public FineRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public ICollection<Fine> GetFines()
        {
            return _appDbContext.Fines.OrderBy(f => f.Id).ToList();
        }

        public Fine GetFine( int fineId)
        {
            return _appDbContext.Fines.FirstOrDefault(f => f.Id == fineId)!;
        }

        public ICollection<Fine> GetFinesByUserId(int userId)
        {
            return _appDbContext.Fines
                .Where(f => f.UserId == userId)
                .OrderBy(f => f.Id)
                .ToList(); 
        }

        public ICollection<Fine> GetFinesByLoanId( int loanId)
        {
            return _appDbContext.Fines
                .Where( f => f.LoanId == loanId)
                .OrderBy(f => f.Id)
                .ToList();
        }

        public bool FineExists( int fineId)
        {
            return _appDbContext.Fines.Any(f => f.Id == fineId);
        }

        public bool CreateFine( Fine fine)
        {
            _appDbContext.Fines.Add(fine);
            return Save();

        }

        public bool UpdateFine( Fine fine)
        {
            _appDbContext.Fines.Update(fine);
            return Save();
        }

        public bool DeleteFine(Fine fine)
        {
            _appDbContext.Fines.Remove(fine);
            return Save();
        }

        public bool Save() 
        {
            return _appDbContext.SaveChanges() > 0;
        }



    }
}
