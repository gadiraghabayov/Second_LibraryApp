namespace LibraryApp.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _appDbContext;
        public ReviewRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public ICollection<Review> GetReviews()
        {
            return _appDbContext.Reviews.OrderBy(r => r.Id).ToList();
        }

        public Review GetReview(int reviewId)
        {
            return _appDbContext.Reviews.FirstOrDefault(r => r.Id == reviewId)!;
        }

        public ICollection<Review> GetReviewsByUserId( int userId)
        {
            return _appDbContext.Reviews
                .Where(r => r.UserId == userId)
                .OrderBy(r => r.Id)
                .ToList();
        }

        public ICollection<Review> GetReviewsByBookId( int bookId)
        {
            return _appDbContext.Reviews
                .Where(r => r.BookId == bookId)
                .OrderBy(r => r.Id)
                .ToList();
        }

        public bool ReviewExists(int reviewId)
        {
            return _appDbContext.Reviews.Any(r => r.Id == reviewId);
        }

        public bool CreateReview(Review review)
        {
            _appDbContext.Reviews.Add(review);
            return Save();
        }

        public bool UpdateReview(Review review)
        {
            _appDbContext.Reviews.Update(review);
            return Save();
        }

        public bool DeleteReview(Review review)
        {
            _appDbContext.Reviews.Remove(review);
            return Save();
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }
    }
}
