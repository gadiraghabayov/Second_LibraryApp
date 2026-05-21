namespace LibraryApp.Repositories.Interfaces
{
    public interface IUserRepository
    {
        ICollection<User> GetUsers();
        User GetUser(int userId);
        User GetUserByEmail(string email);
        User GetUserByRefreshToken(string refreshToken);
        bool UserExists(int userId);
        bool UserExistsByEmail(string email);
        bool CreateUser(User user);
        bool UpdateUser(User user);
        bool DeleteUser( User user);
        bool Save();


    }
}
