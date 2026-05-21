namespace LibraryApp.Repositories
{
    public class BookCopyRepository : IBookCopyRepository
    {
        private readonly AppDbContext _appDbContext;

        public BookCopyRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public ICollection<BookCopy> GetBookCopies()
        {
            return _appDbContext.BookCopies.OrderBy(i => i.Id).ToList();
        }

        public ICollection<BookCopy> GetBookCopiesByBookId(int bookId)
        {
            return _appDbContext.BookCopies
                .Where(bc => bc.BookId == bookId)
                .OrderBy(bc => bc.Id)
                .ToList();
        }

        public BookCopy GetBookCopy(int bookCopyId)
        {
            return _appDbContext.BookCopies.FirstOrDefault(i => i.Id == bookCopyId)!;
        }
        
        public bool BookCopyExists(int bookCopyId)
        {
            return _appDbContext.BookCopies.Any(i => i.Id == bookCopyId);
        }

        public bool CreateBookCopy(BookCopy bookCopy)
        {
            _appDbContext.BookCopies.Add(bookCopy);
            return Save();
        }

        public bool UpdateBookCopy(BookCopy bookCopy)
        {
            _appDbContext.BookCopies.Update(bookCopy);
            return Save();
        }

        public bool DeleteBookCopy(BookCopy bookCopy)
        {
            _appDbContext.BookCopies.Remove(bookCopy);
            return Save();
        }
         
        public bool UpdateBookCopyStatus(int bookCopyId, CopyStatus status)
        {
            var bookCopy = _appDbContext.BookCopies.Find(bookCopyId);
            bookCopy.Status = status;
            return Save(); 
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }

    }   
}
