using Microsoft.EntityFrameworkCore.Storage;

namespace LibraryApp.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookCopyRepository _bookCopyRepository;
        private readonly AppDbContext _appDbContext;

        public LoanService(ILoanRepository loanRepository, IBookCopyRepository bookCopyRepository, AppDbContext appDbContext)
        {
            _loanRepository = loanRepository;
            _bookCopyRepository = bookCopyRepository;
            _appDbContext = appDbContext;
        }
        private const decimal FinePerDay = 20.50m;

        public int GetOverdueDays(Loan loan) // Кол-во просроченных дней 
        {
            if (loan.Status == LoanStatus.Returned)
                return 0;

            return (int)Math.Max(0, (DateTime.UtcNow - loan.DueDate).TotalDays);
        }

        public decimal CalculateFine(Loan loan)
        {
            return GetOverdueDays(loan) * FinePerDay;
        }

        public bool IsOverdue(Loan loan) // Просрочена ли выдача 
        {
            return loan.Status != LoanStatus.Returned && DateTime.UtcNow > loan.DueDate;
        }

        public bool CreateLoan(Loan loan)
        {
            using var transaction = _appDbContext.Database.BeginTransaction();

            try 
            {
                _loanRepository.CreateLoan(loan);

                _bookCopyRepository.UpdateBookCopyStatus(loan.BookCopyId, CopyStatus.Issued);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }


        public bool ReturnLoan(Loan loan)
        {
            using IDbContextTransaction transaction = _appDbContext.Database.BeginTransaction();

            try
            {
                bool overdue = DateTime.UtcNow > loan.DueDate;

                // 1. Обновляем статус выдачи на Returned
                loan.ReturnedAt = DateTime.UtcNow;
                loan.Status = LoanStatus.Returned;
                _loanRepository.UpdateLoan(loan);

                // 2. Меняем статус копии книги на Available
                _bookCopyRepository.UpdateBookCopyStatus(loan.BookCopyId, CopyStatus.Available);

                // 3. Если была просрочка — создаём штраф
                if (IsOverdue(loan))
                {
                    var fine = new Fine
                    {
                        UserId = loan.UserId,
                        LoanId = loan.Id,
                        Amount = CalculateFine(loan),
                        IsPaid = false,
                        CreatedAt = DateTime.UtcNow
                    };
                    _appDbContext.Fines.Add(fine);
                    _appDbContext.SaveChanges();
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }



    };
}