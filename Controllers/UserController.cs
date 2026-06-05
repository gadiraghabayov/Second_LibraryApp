using LibraryApp.Application.Cqrs.Commands.User.CreateUser;
using LibraryApp.Application.Cqrs.Commands.User.CreateUser.Dtos;
using LibraryApp.Application.Cqrs.Commands.User.DeleteUser;
using LibraryApp.Application.Cqrs.Commands.User.UpdateUser;
using LibraryApp.Application.Cqrs.Commands.User.UpdateUser.Dtos;
using LibraryApp.Application.Cqrs.Queries.User.GetUserByEmail;
using LibraryApp.Application.Cqrs.Queries.User.GetUserByEmail.Dtos;
using LibraryApp.Application.Cqrs.Queries.User.GetUserById;
using LibraryApp.Application.Cqrs.Queries.User.GetUserById.Dtos;
using LibraryApp.Application.Cqrs.Queries.User.GetUsers;
using LibraryApp.Application.Cqrs.Queries.User.GetUsers.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController(IMediator mediator) : ControllerBase 
    {

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetUsersResDto>))]
        public async Task<IActionResult> GetUsers()
        {
            var users = await mediator.Send(new GetUsersQuery());
            return Ok(users);
            //ICollection<UserDto> users = _mapper.Map<ICollection<UserDto>>(_userRepository.GetUsers());

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(users);
        }

        [HttpGet("{userId}")]
        [ProducesResponseType(200, Type = typeof(GetUserByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetUser(int userId)
        {
            GetUserByIdResDto user = await mediator.Send(new GetUserByIdQuery
            {
                Request = new GetUserByIdReqDto { Id = userId }
            });

            if (user == null) return NotFound();

            return Ok(user);
            //if (!_userRepository.Exists(userId))
            //    return NotFound();

            //UserDto user = _mapper.Map<UserDto>(_userRepository.GetUser(userId));

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(user);
        }

        [HttpGet("email/{email}")]
        [ProducesResponseType(200, Type = typeof(GetUserByEmailResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            GetUserByEmailResDto user = await mediator.Send(new GetUserByEmailQuery
            {
                Request = new GetUserByEmailReqDto { Email = email }
            });

            if (user == null) return NotFound();

            return Ok(user); 
            //if (!_userRepository.UserExistsByEmail(email))
            //    return NotFound();

            //UserDto user = _mapper.Map<UserDto>(_userRepository.GetUserByEmail(email));

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(user);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateUserResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserReqDto userCreate)
        {
            CreateUserResDto createdUser = await mediator.Send(new CreateUserCommand
            {
                Request = userCreate
            });

            if (createdUser == null) return BadRequest();

            return StatusCode(201, createdUser);

            //if (userCreate == null) 
            //    return BadRequest(ModelState);

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //User user = _mapper.Map<User>(userCreate);

            //if (!_userRepository.Create(user))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return StatusCode(201, _mapper.Map<UserDto>(user));
        }


        [HttpPut("{userId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateUser(int userId, [FromBody] UpdateUserReqDto userUpdate)
        {
            UpdateUserResDto updatedUser = await mediator.Send(new UpdateUserCommand
            {
                Id = userId,
                Request = userUpdate
            });

            if (updatedUser == null) return NotFound();

            return NoContent();
            //if ( userUpdate == null)
            //    return BadRequest(ModelState);

            //if(!_userRepository.Exists(userId))
            //    return NotFound();
             
            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //User user = _mapper.Map<User>(userUpdate);
            //user.Id = userId;

            //if (!_userRepository.Update(user))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}
            //return NoContent();
        }



        [HttpDelete("{userId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            bool deletedUser = await mediator.Send(new DeleteUserCommand
            {
                Id = userId
            });

            if (!deletedUser) return NotFound();

            return NoContent();


            //if (!_userRepository.Exists(userId))
            //    return NotFound();

            //User user = _userRepository.GetUser(userId);

            //if (!_userRepository.Delete(user))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
        }
    }
}
