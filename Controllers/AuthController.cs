using AutoMapper;
using LibraryApp.Api.Dto.Auth;
using LibraryApp.Application.Common.Interfaces.IRepository;
using LibraryApp.Application.Common.Interfaces.IService.Internal;
using LibraryApp.Application.Cqrs.Commands.Users.CreateUser.Dtos;
using LibraryApp.Domain.Common.ValueObjects;
using LibraryApp.Domain.Entities.UserEntity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IUserRepository userRepository, ITokenService tokenService, IMapper mapper) : ControllerBase
    {

        [HttpPost("register")]
        [ProducesResponseType(201, Type = typeof(AuthResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Register([FromBody] CreateUserReqDto registerDto)
        {
            if (registerDto == null)
                return BadRequest(ModelState);


            if (await userRepository.UserExistsByEmail(registerDto.Email))
            {
                ModelState.AddModelError("", "User with this email already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            User user = mapper.Map<User>(registerDto);
            //user.Email = new Email(registerDto.Email);


            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            if (!await userRepository.Create(user))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

          
            string token = tokenService.GenerateToken(user);
            string refreshToken = tokenService.GenerateRefreshToken();

           
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(30);
            await userRepository.Update(user);

            return StatusCode(201, new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                Email = user.Email.Value,
                Role = user.Role.ToString()
            }); 
        }

        
        [HttpPost("login")]
        [ProducesResponseType(200, Type = typeof(AuthResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (loginDto == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

           
            User user = await userRepository.GetUserByEmail(loginDto.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);

            if (!isPasswordValid) 
                return Unauthorized("Invalid email or password");

            
            string token = tokenService.GenerateToken(user);
            string refreshToken = tokenService.GenerateRefreshToken();

           
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(30);
            await userRepository.Update(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken, 
                Email = user.Email.Value,
                Role = user.Role.ToString()
            });
        }



       
        [HttpPost("refresh")]
        [ProducesResponseType(200, Type = typeof(AuthResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto refreshDto)
        {
            if (refreshDto == null)
                return BadRequest(ModelState); 

           
            User user = await userRepository.GetUserByRefreshToken(refreshDto.RefreshToken);

            if (user == null)
                return Unauthorized("Invalid refresh token");

            
            if (user.RefreshTokenExpiry < DateTime.UtcNow)
                return Unauthorized("Refresh token expired");

          
            string newToken = tokenService.GenerateToken(user);
            string newRefreshToken = tokenService.GenerateRefreshToken();

           
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(30);
            await userRepository.Update(user);

            return Ok(new AuthResponseDto   
            {
                Token = newToken,
                RefreshToken = newRefreshToken,
                Email = user.Email.Value,
                Role = user.Role.ToString()
            });
        }
    }
}