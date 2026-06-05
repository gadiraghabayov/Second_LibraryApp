using LibraryApp.Application.Cqrs.Commands.Book.CreateBook;
using LibraryApp.Application.Cqrs.Commands.Book.CreateBook.Dtos;
using LibraryApp.Application.Cqrs.Commands.Book.DeleteBook;
using LibraryApp.Application.Cqrs.Commands.Book.UpdateBook;
using LibraryApp.Application.Cqrs.Commands.Book.UpdateBook.Dtos;
using LibraryApp.Application.Cqrs.Queries.Book.GetAuthorsByBookId;
using LibraryApp.Application.Cqrs.Queries.Book.GetAuthorsByBookId.Dtos;
using LibraryApp.Application.Cqrs.Queries.Book.GetBookById;
using LibraryApp.Application.Cqrs.Queries.Book.GetBookById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Book.GetBooks;
using LibraryApp.Application.Cqrs.Queries.Book.GetBooks.Dtos;
using LibraryApp.Application.Cqrs.Queries.Book.GetCategoriesByBookId;
using LibraryApp.Application.Cqrs.Queries.Book.GetCategoriesByBookId.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers 
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class BookController(IMediator mediator) : ControllerBase
    {
        
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetBooksResDto>))]
        public async Task<IActionResult> GetBooks() 
        {
            List<GetBooksResDto> books = await mediator.Send(new GetBooksQuery());

            return Ok(books);
            //ICollection<BookDto>? cached = await _cacheService.GetAsync<ICollection<BookDto>>("books_all");

            //if(cached != null)
            //    return Ok(cached);  


            //ICollection<BookDto> books = _mapper.Map<ICollection<BookDto>>(_bookRepository.GetBooks());

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //await _cacheService.SetAsync("books_all", books,TimeSpan.FromMinutes(5));

            //return Ok(books);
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
               
            //if (!_bookRepository.Exists(bookId))
            //    return NotFound();

            //var cached = await _cacheService.GetAsync<BookDto>($"book_{bookId}");
            
            //if (cached != null) 
            //    return Ok(cached);

            //BookDto? book = _mapper.Map<BookDto>(_bookRepository.GetBook(bookId));

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //await _cacheService.SetAsync($"book_{bookId}", book, TimeSpan.FromMinutes(5));

            //return Ok(book);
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
            //if (!_bookRepository.Exists(bookId))
            //    return NotFound();

            //ICollection<AuthorDto> authors = _mapper.Map<ICollection<AuthorDto>>(_bookRepository.GetAuthorsByBookId(bookId));

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(authors);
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
            //if (!_bookRepository.Exists(bookId))
            //    return NotFound();

            //ICollection<CategoryDto> categories = _mapper.Map<ICollection<CategoryDto>>(_bookRepository.GetCategoriesByBookId(bookId));

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(categories);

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


            //if( bookCreate == null)
            //    return BadRequest(ModelState);

            //if(!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Book book = _mapper.Map<Book>(bookCreate);


            //foreach ( int authorId in bookCreate.AuthorIds)
            //{
            //    book.BookAuthors.Add(new BookAuthor
            //    {
            //        AuthorId = authorId
            //    });
            //}


            //foreach (int categoryId in bookCreate.CategoryIds)
            //{
            //    book.BookCategories.Add(new BookCategory
            //    {
            //        CategoryId = categoryId
            //    });
            //}

            //if (!_bookRepository.Create(book))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //await _cacheService.RemoveAsync("books_all"); 
            //return StatusCode(201, _mapper.Map<BookDto>(book));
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
            //if (bookUpdate == null)
            //    return BadRequest(ModelState);

            //if (!_bookRepository.Exists(bookId))
            //    return NotFound();

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Book book = _mapper.Map<Book>(bookUpdate);
            //book.Id = bookId;

            
            //book.BookAuthors.Clear();
            //book.BookCategories.Clear();

            
            //foreach (int authorId in bookUpdate.AuthorIds)
            //{
            //    book.BookAuthors.Add(new BookAuthor
            //    {
            //        BookId = bookId,
            //        AuthorId = authorId
            //    });
            //}

            
            //foreach (int categoryId in bookUpdate.CategoryIds)
            //{
            //    book.BookCategories.Add(new BookCategory
            //    {
            //        BookId = bookId,
            //        CategoryId = categoryId
            //    });
            //}

            //if (!_bookRepository.Update(book))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //await _cacheService.RemoveAsync($"book_{bookId}");
            //await _cacheService.RemoveAsync("books_all");

            //return NoContent();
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
            //if (!_bookRepository.Exists(bookId))
            //    return NotFound();

            //Book book = _bookRepository.GetBook(bookId);

            //if (!_bookRepository.Delete(book))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //await _cacheService.RemoveAsync($"book_{bookId}");
            //await _cacheService.RemoveAsync("books_all");

            //return NoContent();
        }

    }
}
