namespace LibraryApp.Repositories.Interfaces
{
    public interface IBookCopyRepository
    {
        ICollection<BookCopy> GetBookCopies();
        ICollection<BookCopy> GetBookCopiesByBookId(int bookId);
        BookCopy GetBookCopy(int bookCopyId);
        bool BookCopyExists(int bookCopyId); 
        bool CreateBookCopy(BookCopy bookCopy);
        bool UpdateBookCopy(BookCopy bookCopy);
        bool DeleteBookCopy(BookCopy bookCopy);
        bool UpdateBookCopyStatus(int bookCopyId, CopyStatus status);
        bool Save();
    } 
}
