using AutoMapper;
using LibraryApp.Api.Dto;
using LibraryApp.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class BookController : Controller

    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        public BookController(IBookRepository bookRepository, IMapper mapper, ICacheService cacheService)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
            _cacheService = cacheService;
        }


        
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<BookDto>))]
        public async Task<IActionResult> GetBooks()
        {
            ICollection<BookDto>? cached = await _cacheService.GetAsync<ICollection<BookDto>>("books_all");

            if(cached != null)
                return Ok(cached); 


            ICollection<BookDto> books = _mapper.Map<ICollection<BookDto>>(_bookRepository.GetBooks());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _cacheService.SetAsync("books_all", books,TimeSpan.FromMinutes(5));

            return Ok(books);
        }


        [HttpGet("{bookId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(BookDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetBook(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            var cached = await _cacheService.GetAsync<BookDto>($"book_{bookId}");
            
            if (cached != null)
                return Ok(cached);

            BookDto? book = _mapper.Map<BookDto>(_bookRepository.GetBook(bookId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _cacheService.SetAsync($"book_{bookId}", book, TimeSpan.FromMinutes(5));

            return Ok(book);
        }


        [HttpGet("{bookId}/stats")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(BookStatsDto))]
        [ProducesResponseType(404)]
        public IActionResult GetBookStats(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            BookStatsDto stats = _bookRepository.GetBookStats(bookId);

            return Ok(stats);
        }




        [HttpGet("{bookId}/authors")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<AuthorDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetAuthorsByBookId(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            ICollection<AuthorDto> authors = _mapper.Map<ICollection<AuthorDto>>(_bookRepository.GetAuthorsByBookId(bookId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(authors);
        }

        [HttpGet("{bookId}/categories")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<CategoryDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetCategoriesByBookId(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            ICollection<CategoryDto> categories = _mapper.Map<ICollection<CategoryDto>>(_bookRepository.GetCategoriesByBookId(bookId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(categories);

        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(BookDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateBook([FromBody] CreateBookDto bookCreate)
        {
            if( bookCreate == null)
                return BadRequest(ModelState);

            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            Book book = _mapper.Map<Book>(bookCreate);


            foreach ( int authorId in bookCreate.AuthorIds)
            {
                book.BookAuthors.Add(new BookAuthor
                {
                    AuthorId = authorId
                });
            }

       
            foreach (int categoryId in bookCreate.CategoryIds)
            {
                book.BookCategories.Add(new BookCategory
                {
                    CategoryId = categoryId
                });
            }

            if (!_bookRepository.CreateBook(book))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            await _cacheService.RemoveAsync("books_all"); 
            return StatusCode(201, _mapper.Map<BookDto>(book));
        }

        [HttpPut("{bookId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateBook(int bookId, [FromBody] UpdateBookDto bookUpdate)
        {
            if (bookUpdate == null)
                return BadRequest(ModelState);

            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Book book = _mapper.Map<Book>(bookUpdate);
            book.Id = bookId;

            
            book.BookAuthors.Clear();
            book.BookCategories.Clear();

            
            foreach (int authorId in bookUpdate.AuthorIds)
            {
                book.BookAuthors.Add(new BookAuthor
                {
                    BookId = bookId,
                    AuthorId = authorId
                });
            }

            
            foreach (int categoryId in bookUpdate.CategoryIds)
            {
                book.BookCategories.Add(new BookCategory
                {
                    BookId = bookId,
                    CategoryId = categoryId
                });
            }

            if (!_bookRepository.UpdateBook(book))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            await _cacheService.RemoveAsync($"book_{bookId}");
            await _cacheService.RemoveAsync("books_all");

            return NoContent();
        }

        [HttpDelete("{bookId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async  Task<IActionResult> DeleteBook(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            Book book = _bookRepository.GetBook(bookId);

            if (!_bookRepository.DeleteBook(book))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            await _cacheService.RemoveAsync($"book_{bookId}");
            await _cacheService.RemoveAsync("books_all");

            return NoContent();
        }

    }
}
