using LibraryApp.Application.Common.Factories;
using LibraryApp.Application.Common.Handlers;
using LibraryApp.Application.Common.Interfaces.IRepository;
using LibraryApp.Domain.Common.Contexts;
using LibraryApp.Domain.Common.Singleton;
using LibraryApp.Domain.Entities.FineEntity;
using LibraryApp.Domain.Entities.LoanEntity;
using LibraryApp.Domain.Enums;
using Microsoft.EntityFrameworkCore.Storage;

namespace LibraryApp.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookCopyRepository _bookCopyRepository;
        private readonly IUserRepository _userRepository;
        private readonly AppDbContext _appDbContext;

        public LoanService(ILoanRepository loanRepository, IBookCopyRepository bookCopyRepository, IUserRepository userRepository, AppDbContext appDbContext)
        {
            _loanRepository = loanRepository;
            _bookCopyRepository = bookCopyRepository;
            _userRepository = userRepository;
            _appDbContext = appDbContext;
        }


        public void ValidateLoan(int userId, int bookCopyId)
        {
            LoanHandler handler = new BookCopyAvailableHandler(_bookCopyRepository);
            handler.SetNext(new UserOverdueHandler(_loanRepository))
                   .SetNext(new BookAlreadyBorrowedHandler(_loanRepository))
                   .SetNext(new UserBalanceHandler(_userRepository));

            handler.Handle(userId, bookCopyId);
        }


        public int GetOverdueDays(Loan loan) // Кол-во просроченных дней 
        {
            if (loan.Status == LoanStatus.Returned)
                return 0;

            return (int)Math.Max(0, (DateTime.UtcNow - loan.DueDate).TotalDays);
        }

        public decimal CalculateFine(Loan loan)  
        {
            LibrarySettings settings = LibrarySettings.Instance;
            return GetOverdueDays(loan) * settings.DailyFineAmount;
        }

        public bool IsOverdue(Loan loan) // Просрочена ли выдача 
        {
            return loan.Status != LoanStatus.Returned && DateTime.UtcNow > loan.DueDate;
        }

        public bool CreateLoan(Loan loan)
        {
            LibrarySettings settings = LibrarySettings.Instance;
            loan.DueDate = DateTime.UtcNow.AddDays(settings.DefaultLoanDays);


            using var transaction = _appDbContext.Database.BeginTransaction();

            try 
            {
                _loanRepository.Create(loan);
                 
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
                _loanRepository.Update(loan);

                // 2. Меняем статус копии книги на Available
                _bookCopyRepository.UpdateBookCopyStatus(loan.BookCopyId, CopyStatus.Available);

                // 3. Если была просрочка — создаём штраф
                if (IsOverdue(loan))
                {
                    Fine fine = FineFactory.CreateFine(loan, CalculateFine(loan));
          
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