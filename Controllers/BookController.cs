using LibraryApp.Application.Cqrs.Commands.Books.CreateBook;
using LibraryApp.Application.Cqrs.Commands.Books.CreateBook.Dtos;
using LibraryApp.Application.Cqrs.Commands.Books.DeleteBook;
using LibraryApp.Application.Cqrs.Commands.Books.UpdateBook;
using LibraryApp.Application.Cqrs.Commands.Books.UpdateBook.Dtos;
using LibraryApp.Application.Cqrs.Queries.Books.GetAuthorsByBookId;
using LibraryApp.Application.Cqrs.Queries.Books.GetAuthorsByBookId.Dtos;
using LibraryApp.Application.Cqrs.Queries.Books.GetBookById;
using LibraryApp.Application.Cqrs.Queries.Books.GetBookById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Books.GetBooks;
using LibraryApp.Application.Cqrs.Queries.Books.GetBooks.Dtos;
using LibraryApp.Application.Cqrs.Queries.Books.GetCategoriesByBookId;
using LibraryApp.Application.Cqrs.Queries.Books.GetCategoriesByBookId.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers 
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, User")]
    public class BookController(IMediator mediator) : ControllerBase
    {
        
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetBooksResDto>))]
        public async Task<IActionResult> GetBooks() 
        {
            List<GetBooksResDto> books = await mediator.Send(new GetBooksQuery());

            return Ok(books);
        }


        [HttpGet("{bookId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(GetBookByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetBook(int bookId)
        {
            GetBookByIdResDto book = await mediator.Send(new GetBookByIdQuery
            {
                Request = new GetBookByIdReqDto { Id = bookId }
            });  

            if (book == null) return NotFound();

            return Ok(book);
        }


        //[HttpGet("{bookId}/stats")]
        //[AllowAnonymous]
        //[ProducesResponseType(200, Type = typeof(BookStatsDto))]
        //[ProducesResponseType(404)]
        //public IActionResult GetBookStats(int bookId)
        //{
        //    if (!_bookRepository.BookExists(bookId))
        //        return NotFound();

        //    BookStatsDto stats = _bookRepository.GetBookStats(bookId);

        //    return Ok(stats);
        //}




        [HttpGet("{bookId}/authors")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetAuthorsByBookIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetAuthorsByBookId(int bookId)
        {
            List<GetAuthorsByBookIdResDto> authors = await mediator.Send(new GetAuthorsByBookIdQuery
            {
                Request = new GetAuthorsByBookIdReqDto { BookId  = bookId }
            });

            if (authors == null) return NotFound();

            return Ok(authors);
        }

        [HttpGet("{bookId}/categories")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetCategoriesByBookIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetCategoriesByBookId(int bookId)
        {
            List<GetCategoriesByBookIdResDto> categories = await mediator.Send(new GetCategoriesByBookIdQuery
            {
                Request = new GetCategoriesByBookIdReqDto { BookId = bookId }
            });

            if (categories == null) return NotFound();

            return Ok(categories);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateBookResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateBook([FromBody] CreateBookReqDto bookCreate)
        {
            CreateBookResDto createdBook = await mediator.Send(new CreateBookCommand
            {
                Request = bookCreate
            });

            if (createdBook == null) return BadRequest();  

            return StatusCode(201, createdBook);
        }

        [HttpPut("{bookId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateBook(int bookId, [FromBody] UpdateBookReqDto bookUpdate)
        {
            UpdateBookResDto updatedBook = await mediator.Send(new UpdateBookCommand 
            { 
                Id = bookId,
                Request = bookUpdate
            });

            if (updatedBook == null) return NotFound();

            return NoContent();
        }

        [HttpDelete("{bookId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async  Task<IActionResult> DeleteBook(int bookId)
        {
            bool deletedBook = await mediator.Send(new DeleteBookCommand
            {
                Id = bookId
            });

            if (!deletedBook) return NotFound();

            return NoContent();
        }

    }
}
