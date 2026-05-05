using AutoMapper;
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
        public BookController(IBookRepository bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }


        
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<BookDto>))]
        public IActionResult GetBooks()
        {
            ICollection<BookDto> books = _mapper.Map<ICollection<BookDto>>(_bookRepository.GetBooks());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(books);
        }


        [HttpGet("{bookId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(BookDto))]
        [ProducesResponseType(404)]
        public IActionResult GetBook(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            BookDto? book = _mapper.Map<BookDto>(_bookRepository.GetBook(bookId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(book);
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
        public IActionResult CreateBook([FromBody] CreateBookDto bookCreate)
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

            return StatusCode(201, _mapper.Map<BookDto>(book));
        }

        [HttpPut("{bookId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdateBook(int bookId, [FromBody] UpdateBookDto bookUpdate)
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
            return NoContent();
        }

        [HttpDelete("{bookId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult DeleteBook(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            Book book = _bookRepository.GetBook(bookId);

            if (!_bookRepository.DeleteBook(book))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

    }
}
