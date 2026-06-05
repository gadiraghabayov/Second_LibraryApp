using LibraryApp.Application.Cqrs.Queries.Author.GetAuthors.Dtos;
using LibraryApp.Application.Cqrs.Queries.Author.GetAuthors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using LibraryApp.Application.Cqrs.Queries.Author.GetAuthorById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Author.GetAuthorById;
using LibraryApp.Application.Cqrs.Commands.Author.CreateAuthor.Dtos;
using LibraryApp.Application.Cqrs.Commands.Author.CreateAuthor;
using LibraryApp.Application.Cqrs.Commands.Author.UpdateAuthor.Dtos;
using LibraryApp.Application.Cqrs.Commands.Author.UpdateAuthor;
using LibraryApp.Application.Cqrs.Commands.Author.DeleteAuthor;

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
        
        //public IActionResult GetAuthors()
        //{
        //    ICollection<AuthorDto> authors = _mapper.Map<ICollection<AuthorDto>>(_authorRepository.GetAuthors());

        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    return Ok(authors);
        //}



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

            //if (!_authorRepository.Exists(authorId))
            //    return NotFound();

            //AuthorDto author = _mapper.Map<AuthorDto>(_authorRepository.GetAuthor(authorId));

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(author);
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
            //if (authorCreate == null)
            //    return BadRequest(ModelState);

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Author author = _mapper.Map<Author>(authorCreate);

            //if (!_authorRepository.Create(author))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}
            //return StatusCode(201, _mapper.Map<AuthorDto>(author));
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

            //if( authorUptade == null)
            //    return BadRequest(ModelState);

            //if(!_authorRepository.Exists(authorId))
            //    return NotFound();

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);
              
            //Author author = _mapper.Map<Author>(authorUptade);
            //author.Id = authorId;

            //if (!_authorRepository.Update(author))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving ");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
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

            //if(!_authorRepository.Exists(authorId))
            //    return NotFound();

            //Author author = _authorRepository.GetAuthor(authorId);

            //if (!_authorRepository.Delete(author))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
        }
    } 
}
