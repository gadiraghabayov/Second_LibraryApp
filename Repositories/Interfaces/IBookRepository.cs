using LibraryApp.Api.Dto;

namespace LibraryApp.Repositories.Interfaces
{
    public interface IBookRepository
    {
        ICollection<Book> GetBooks();
        Book GetBook(int bookId);


        // Dapper
        BookStatsDto GetBookStats(int bookId);

        // * - * 
        ICollection<Author> GetAuthorsByBookId(int bookId);
        ICollection<Category> GetCategoriesByBookId(int bookId);
        // // * - *

        bool BookExists(int bookId);
        bool CreateBook(Book book);
        bool UpdateBook(Book book);
        bool DeleteBook(Book book);
        bool Save();
    }
} 
