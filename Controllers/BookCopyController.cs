using LibraryApp.Application.Cqrs.Commands.BookCopies.CreateBookCopy;
using LibraryApp.Application.Cqrs.Commands.BookCopies.CreateBookCopy.Dtos;
using LibraryApp.Application.Cqrs.Commands.BookCopies.DeleteBookCopy;
using LibraryApp.Application.Cqrs.Commands.BookCopies.UpdateBookCopy;
using LibraryApp.Application.Cqrs.Commands.BookCopies.UpdateBookCopy.Dtos;
using LibraryApp.Application.Cqrs.Queries.BookCopies.GetBookCopies;
using LibraryApp.Application.Cqrs.Queries.BookCopies.GetBookCopies.Dtos;
using LibraryApp.Application.Cqrs.Queries.BookCopies.GetBookCopiesByBookId;
using LibraryApp.Application.Cqrs.Queries.BookCopies.GetBookCopiesByBookId.Dtos;
using LibraryApp.Application.Cqrs.Queries.BookCopies.GetBookCopyById;
using LibraryApp.Application.Cqrs.Queries.BookCopies.GetBookCopyById.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Librarian, User")]
    public class BookCopyController(IMediator mediator) : ControllerBase 
    {

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetBookCopiesResDto>))]
        public async Task<IActionResult> GetBookCopies()
        {
            List<GetBookCopiesResDto> bookCopies = await mediator.Send(new GetBookCopiesQuery());
            return Ok(bookCopies);
        }


        [HttpGet("book/{bookId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetBookCopiesByBookIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetBookCopiesByBookId(int bookId)
        {
            List<GetBookCopiesByBookIdResDto> bookCopiesByBookId = await mediator.Send(new GetBookCopiesByBookIdQuery
            {
                Request = new GetBookCopiesByBookIdReqDto { BookId = bookId }
            });

            if (bookCopiesByBookId == null)
                return NotFound();

            return Ok(bookCopiesByBookId); 
        }

        [HttpGet("{bookCopyId}")]
        [AllowAnonymous] 
        [ProducesResponseType(200, Type = typeof(GetBookCopyByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetBookCopy(int bookCopyId)
        {
            GetBookCopyByIdResDto bookCopy = await mediator.Send(new GetBookCopyByIdQuery
            {
                Request = new GetBookCopyByIdReqDto { Id = bookCopyId }
            });

            if (bookCopy == null) return NotFound();

            return Ok(bookCopy);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateBookCopyResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateBookCopy([FromBody] CreateBookCopyReqDto bookCopyCreate)
        {
            CreateBookCopyResDto createBookCopy = await mediator.Send(new CreateBookCopyCommand
            {
                Request = bookCopyCreate
            });
             
            if (createBookCopy == null) return BadRequest();

            return StatusCode(201, createBookCopy);
        }


        [HttpPut("{bookCopyId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateBookCopy(int bookCopyId, [FromBody] UpdateBookCopyReqDto bookCopyUpdate)
        {
            UpdateBookCopyResDto updateBookCopy = await mediator.Send(new UpdateBookCopyCommand
            {
                Id = bookCopyId,
                Request = bookCopyUpdate
            });

            if (updateBookCopy == null) return NotFound();

            return NoContent();
            }

         
        [HttpDelete("{bookCopyId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteBookCopy(int bookCopyId)
        {
            bool deleteBookCopy = await mediator.Send(new DeleteBookCopyCommand
            {
                Id = bookCopyId
            });

            if (!deleteBookCopy) return NotFound();

            return NoContent();
        }

    }
}
