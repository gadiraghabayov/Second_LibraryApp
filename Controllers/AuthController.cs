using static LibraryApp.Dto.AuthDto;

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
        [ProducesResponseType(500)]
        public IActionResult Register([FromBody] CreateUserDto registerDto)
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

            if (!_userRepository.CreateUser(user))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            // генерируем токен и возвращаем клиенту
            string token = _tokenService.GenerateToken(user);

            return StatusCode(201, new AuthResponseDto
            {
                Token = token,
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

            // генерируем токен и возвращаем клиенту
            string token = _tokenService.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.Role.ToString()
            });
        }
    }
}