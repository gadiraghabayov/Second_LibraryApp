using LibraryApp.Application.Cqrs.Commands.Users.CreateUser;
using LibraryApp.Application.Cqrs.Commands.Users.CreateUser.Dtos;
using LibraryApp.Application.Cqrs.Commands.Users.DeleteUser;
using LibraryApp.Application.Cqrs.Commands.Users.UpdateUser;
using LibraryApp.Application.Cqrs.Commands.Users.UpdateUser.Dtos;
using LibraryApp.Application.Cqrs.Queries.Users.GetUserByEmail;
using LibraryApp.Application.Cqrs.Queries.Users.GetUserByEmail.Dtos;
using LibraryApp.Application.Cqrs.Queries.Users.GetUserById;
using LibraryApp.Application.Cqrs.Queries.Users.GetUserById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Users.GetUsers;
using LibraryApp.Application.Cqrs.Queries.Users.GetUsers.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, User")]
    public class UserController(IMediator mediator) : ControllerBase 
    {

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetUsersResDto>))]
        public async Task<IActionResult> GetUsers()
        {
            var users = await mediator.Send(new GetUsersQuery());
            return Ok(users);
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
        }
    }
}
