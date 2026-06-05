using LibraryApp.Domain.Entities.UserEntity;

namespace LibraryApp.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
        string GenerateRefreshToken();
    }
}
