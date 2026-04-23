 using LibraryApp.Models;
using LibraryApp.Models.Enums;
namespace LibraryApp.Services
{
    public class LoanService
    {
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



    };
}