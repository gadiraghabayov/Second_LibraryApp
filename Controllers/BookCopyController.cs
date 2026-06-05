using LibraryApp.Application.Cqrs.Commands.BookCopy.CreateBookCopy;
using LibraryApp.Application.Cqrs.Commands.BookCopy.CreateBookCopy.Dtos;
using LibraryApp.Application.Cqrs.Commands.BookCopy.DeleteBookCopy;
using LibraryApp.Application.Cqrs.Commands.BookCopy.UpdateBookCopy;
using LibraryApp.Application.Cqrs.Commands.BookCopy.UpdateBookCopy.Dtos;
using LibraryApp.Application.Cqrs.Queries.BookCopy.GetBookCopies;
using LibraryApp.Application.Cqrs.Queries.BookCopy.GetBookCopies.Dtos;
using LibraryApp.Application.Cqrs.Queries.BookCopy.GetBookCopiesByBookId;
using LibraryApp.Application.Cqrs.Queries.BookCopy.GetBookCopiesByBookId.Dtos;
using LibraryApp.Application.Cqrs.Queries.BookCopy.GetBookCopyById;
using LibraryApp.Application.Cqrs.Queries.BookCopy.GetBookCopyById.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;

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
            //ICollection<BookCopyDto> bookCopies = _mapper.Map<ICollection<BookCopyDto>>(_bookCopyRepository.GetBookCopies());

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(bookCopies);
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
            //ICollection<BookCopyDto> bookCopies = _mapper.Map<ICollection<BookCopyDto>>(_bookCopyRepository.GetBookCopiesByBookId(bookId));

            //if (bookCopies == null || !bookCopies.Any())
            //    return NotFound();

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(bookCopies);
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

            if (bookCopy == null)
                return NotFound();

            return Ok(bookCopy);
            //if (!_bookCopyRepository.Exists(bookCopyId))
            //    return NotFound(); 

            //BookCopyDto bookCopy = _mapper.Map<BookCopyDto>(_bookCopyRepository.GetBookCopy(bookCopyId));

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);
            //return Ok(bookCopy); 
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

            //if (bookCopyCreate == null)   
            //    return BadRequest(ModelState);
             
            //if (!ModelState.IsValid) 
            //    return BadRequest(ModelState);

            //BookCopy bookCopy = _mapper.Map<BookCopy>(bookCopyCreate);

            //if (!_bookCopyRepository.Create(bookCopy))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return StatusCode(201, _mapper.Map<BookCopyDto>(bookCopy));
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


                //if (bookCopyUpdate == null)
                //    return BadRequest(ModelState); 

                //if (!_bookCopyRepository.Exists(bookCopyId))
                //    return NotFound();


                //if (!ModelState.IsValid)
                //    return BadRequest(ModelState);

                //BookCopy bookCopy = _mapper.Map<BookCopy>(bookCopyUpdate);
                //bookCopy.Id = bookCopyId;

                //if (!_bookCopyRepository.Update(bookCopy))
                //{
                //    ModelState.AddModelError("", "Something went wrong while saving");
                //    return StatusCode(500, ModelState);
                //}

                //return NoContent();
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


            //if (!_bookCopyRepository.Exists(bookCopyId))
            //    return NotFound();

            //BookCopy bookCopy = _bookCopyRepository.GetBookCopy(bookCopyId);

            //if (!_bookCopyRepository.Delete(bookCopy))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
        }

    }
}
