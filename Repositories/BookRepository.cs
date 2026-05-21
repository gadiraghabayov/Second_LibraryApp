using System.Data.Common;
using LibraryApp.Api.Dto;
using Dapper;

namespace LibraryApp.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _appDbContext;
        public BookRepository(AppDbContext appDbContext)
        {
                _appDbContext = appDbContext;
        }

        public ICollection<Book> GetBooks()
        {
            return _appDbContext.Books.OrderBy(i => i.Id).ToList();
        }

        public Book GetBook(int bookId)
        {
            return _appDbContext.Books.FirstOrDefault(b => b.Id == bookId)!;
        }


        public BookStatsDto GetBookStats(int bookId)
        {
            DbConnection connection = _appDbContext.Database.GetDbConnection();

            string sql = @"
        SELECT 
            b.Title,
            COUNT(l.Id) AS TotalLoans,
            AVG(CAST(r.Rating AS FLOAT)) AS AverageRating
        FROM Books b
        LEFT JOIN BookCopies bc ON bc.BookId = b.Id
        LEFT JOIN Loans l ON l.BookCopyId = bc.Id
        LEFT JOIN Reviews r ON r.BookId = b.Id
        WHERE b.Id = @BookId
        GROUP BY b.Title";

            return connection.QueryFirstOrDefault<BookStatsDto>(
                sql, new { BookId = bookId }) ?? new BookStatsDto();
        }

        public ICollection<Author> GetAuthorsByBookId(int bookId)
        {
            return _appDbContext.BookAuthors
                .Where(ba => ba.BookId == bookId)
                .Select(ba => ba.Author)
                .ToList(); 
        }

        public ICollection<Category> GetCategoriesByBookId(int bookId)
        {
            return _appDbContext.BookCategories
                .Where(bc => bc.BookId == bookId)
                .Select(bc => bc.Category)
                .ToList();
        }

        public bool BookExists(int bookId)
        {
            return _appDbContext.Books.Any(b => b.Id == bookId);
        }

        public bool CreateBook(Book book)
        {
            _appDbContext.Books.Add(book);
            return Save();
        }

        public bool UpdateBook(Book book)
        {
            _appDbContext.Books.Update(book);
            return Save();
        }

        public bool DeleteBook(Book book)
        {
            _appDbContext.Books.Remove(book);
            return Save();
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }

    }
}
