using AutoMapper;
using LibraryApp.Api.Dto.Auth;
using LibraryApp.Application.Common.Interfaces.IRepository;
using LibraryApp.Application.Common.Interfaces.IService.Internal;
using LibraryApp.Application.Cqrs.Commands.Users.CreateUser.Dtos;
using LibraryApp.Domain.Entities.UserEntity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
         
        public AuthController(IUserRepository userRepository, ITokenService tokenService, IMapper mapper)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        // POST /api/auth/register
        [HttpPost("register")]
        [ProducesResponseType(201, Type = typeof(AuthResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public IActionResult Register([FromBody] CreateUserReqDto registerDto)
        {
            if (registerDto == null)
                return BadRequest(ModelState);

            // проверяем не занят ли email
            if (_userRepository.UserExistsByEmail(registerDto.Email))
            {
                ModelState.AddModelError("", "User with this email already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // маппим DTO в модель
            User user = _mapper.Map<User>(registerDto);

            // хэшируем пароль — никогда не храним пароль в открытом виде
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            if (!_userRepository.Create(user))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            // генерируем оба токена
            string token = _tokenService.GenerateToken(user);
            string refreshToken = _tokenService.GenerateRefreshToken();

            // сохраняем Refresh токен в БД
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(30);
            _userRepository.Update(user);

            return StatusCode(201, new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                Email = user.Email,
                Role = user.Role.ToString()
            }); 
        }

        // POST /api/auth/login
        [HttpPost("login")]
        [ProducesResponseType(200, Type = typeof(AuthResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            if (loginDto == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // ищем пользователя по email
            User user = _userRepository.GetUserByEmail(loginDto.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            // проверяем пароль
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);

            if (!isPasswordValid) 
                return Unauthorized("Invalid email or password");

            // генерируем оба токена
            string token = _tokenService.GenerateToken(user);
            string refreshToken = _tokenService.GenerateRefreshToken();

            // сохраняем Refresh токен в БД
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(30);
            _userRepository.Update(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken, 
                Email = user.Email,
                Role = user.Role.ToString()
            });
        }



        // POST /api/auth/refresh
        [HttpPost("refresh")]
        [ProducesResponseType(200, Type = typeof(AuthResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Refresh([FromBody] RefreshTokenDto refreshDto)
        {
            if (refreshDto == null)
                return BadRequest(ModelState); 

            // ищем пользователя по Refresh токену
            User user = _userRepository.GetUserByRefreshToken(refreshDto.RefreshToken);

            if (user == null)
                return Unauthorized("Invalid refresh token");

            // проверяем не истёк ли Refresh токен
            if (user.RefreshTokenExpiry < DateTime.UtcNow)
                return Unauthorized("Refresh token expired");

            // генерируем новые токены
            string newToken = _tokenService.GenerateToken(user);
            string newRefreshToken = _tokenService.GenerateRefreshToken();

            // сохраняем новый Refresh токен в БД
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(30);
            _userRepository.Update(user);

            return Ok(new AuthResponseDto   
            {
                Token = newToken,
                RefreshToken = newRefreshToken,
                Email = user.Email,
                Role = user.Role.ToString()
            });
        }
    }
}