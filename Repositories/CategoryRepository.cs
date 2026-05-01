namespace LibraryApp.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _appDbContext;

        public CategoryRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public ICollection<Category> GetCategories()
        {
            return _appDbContext.Categories.OrderBy(i => i.Id).ToList();
        }

        public Category GetCategory(int categoryId)
        {
            return _appDbContext.Categories.FirstOrDefault(i => i.Id == categoryId)!;
        }

        public bool CategoryExists(int categoryId) 
        {
            return _appDbContext.Categories.Any(i => i.Id == categoryId);
        }

        public bool CreateCategory(Category category)
        {
            _appDbContext.Categories.Add(category);
            return Save();
        }

        public bool UpdateCategory(Category category)
        {
            _appDbContext.Categories.Update(category);
            return Save();
        }

        public bool DeleteCategory(Category category)
        {
            _appDbContext.Categories.Remove(category);
            return Save();
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }
    }
}
