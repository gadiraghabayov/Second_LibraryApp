namespace LibraryApp.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext _appDbContext;
        public AuthorRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public ICollection<Author> GetAuthors()
        {
            return _appDbContext.Authors.OrderBy(i => i.Id).ToList();
        }

        public Author GetAuthor(int authorId)
        {
            return _appDbContext.Authors.FirstOrDefault(a => a.Id == authorId)!;
        }

        public bool AuthorExists(int authorId)
        {
            return _appDbContext.Authors.Any(a => a.Id == authorId);
        }

        public bool CreateAuthor(Author author)
        {
            _appDbContext.Authors.Add(author);
            return Save();
        }

        public bool UpdateAuthor(Author author)
        {
            _appDbContext.Authors.Update(author);
            return Save();
        }

        public bool DeleteAuthor(Author author)
        {
            _appDbContext.Authors.Remove(author);
            return Save();
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }
    }
}
