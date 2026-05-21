namespace LibraryApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _appDbContext;
        public UserRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
            
        public ICollection<User> GetUsers()
        {
            return _appDbContext.Users.OrderBy(u => u.Id).ToList();
        }

        public User GetUser(int userId)
        {
            return _appDbContext.Users.FirstOrDefault(u => u.Id == userId)!;
        }
         
        public User GetUserByEmail(string email)
        {
            return _appDbContext.Users.FirstOrDefault(u => u.Email == email)!;
        }
        public User GetUserByRefreshToken(string refreshToken)
        {
            return _appDbContext.Users.FirstOrDefault(u => u.RefreshToken == refreshToken)!;
        }
        public bool UserExists( int userId)
        {
            return _appDbContext.Users.Any( u => u.Id == userId);
        }
         
        public bool UserExistsByEmail( string email)
        {
            return _appDbContext.Users.Any(u => u.Email == email);
        }

        public bool CreateUser(User user)
        {
            _appDbContext.Users.Add(user);
            return Save();
        }

        public bool UpdateUser(User user)
        {
            _appDbContext.Users.Update(user);
            return Save();
        }

        public bool DeleteUser(User user) 
        {
            _appDbContext.Users.Remove(user);
            return Save();
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }
    }
}
