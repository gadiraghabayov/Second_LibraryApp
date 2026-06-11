using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Dto.Auth
{
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}