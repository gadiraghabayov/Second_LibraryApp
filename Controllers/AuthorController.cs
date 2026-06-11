using LibraryApp.Application.Cqrs.Queries.Authors.GetAuthors.Dtos;
using LibraryApp.Application.Cqrs.Queries.Authors.GetAuthors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using LibraryApp.Application.Cqrs.Queries.Authors.GetAuthorById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Authors.GetAuthorById;
using LibraryApp.Application.Cqrs.Commands.Authors.CreateAuthor.Dtos;
using LibraryApp.Application.Cqrs.Commands.Authors.CreateAuthor;
using LibraryApp.Application.Cqrs.Commands.Authors.UpdateAuthor.Dtos;
using LibraryApp.Application.Cqrs.Commands.Authors.UpdateAuthor;
using LibraryApp.Application.Cqrs.Commands.Authors.DeleteAuthor;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{ 
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, User")]  
    public class AuthorController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(List<GetAuthorsResDto>))]
        public async Task<IActionResult> GetAuthors()
        {
            List<GetAuthorsResDto> authors = await mediator.Send(new GetAuthorsQuery());
            return Ok(authors);
        }


        [HttpGet("{authorId}")] 
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(GetAuthorByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetAuthor(int authorId)
        {
            GetAuthorByIdResDto author = await mediator.Send(new GetAuthorByIdQuery
            {
                Request = new GetAuthorByIdReqDto { Id = authorId }
            });

            if (author == null) return NotFound();

            return Ok(author);

        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateAuthorResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorReqDto authorCreate)
        {
            CreateAuthorResDto createdAuthor = await mediator.Send(new CreateAuthorCommand
            {
                Request = authorCreate
            });

            if (createdAuthor == null) return BadRequest();

            return StatusCode(201, createdAuthor);
        }



        [HttpPut("{authorId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateAuthor(int authorId, [FromBody] UpdateAuthorReqDto authorUpdate)
        {
            UpdateAuthorResDto updateAuthor = await mediator.Send(new UpdateAuthorCommand
            {
                Id = authorId, 
                Request = authorUpdate
            });

            if (updateAuthor == null) return NotFound();

            return NoContent();
        }


        [HttpDelete("{authorId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteAutor(int authorId)
        {
            bool deletedAuthor = await mediator.Send(new DeleteAuthorCommand
            {
                Id = authorId
            });

            if (!deletedAuthor) return NotFound();

            return NoContent();
        }
    } 
}
