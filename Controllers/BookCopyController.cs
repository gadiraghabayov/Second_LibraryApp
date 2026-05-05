using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Librarian")]
    public class BookCopyController : Controller
    {
        private readonly IBookCopyRepository _bookCopyRepository;
        private readonly IMapper _mapper;

        public BookCopyController(IBookCopyRepository bookCopyRepository, IMapper mapper        )
        {
            _bookCopyRepository = bookCopyRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<BookCopyDto>))]
        public IActionResult GetBookCopies()
        {
            ICollection<BookCopyDto> bookCopies = _mapper.Map<ICollection<BookCopyDto>>(_bookCopyRepository.GetBookCopies());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(bookCopies);
        }


        [HttpGet("book/{bookId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<BookCopyDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetBookCopiesByBookId(int bookId)
        {
            ICollection<BookCopyDto> bookCopies = _mapper.Map<ICollection<BookCopyDto>>(_bookCopyRepository.GetBookCopiesByBookId(bookId));

            if (bookCopies == null || !bookCopies.Any())
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(bookCopies);
        }

        [HttpGet("{bookCopyId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(BookCopyDto))]
        [ProducesResponseType(404)]
        public IActionResult GetBookCopy(int bookCopyId)
        {
            if (!_bookCopyRepository.BookCopyExists(bookCopyId))
                return NotFound();

            BookCopyDto bookCopy = _mapper.Map<BookCopyDto>(_bookCopyRepository.GetBookCopy(bookCopyId));
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(bookCopy); 
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(BookCopyDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CreateBookCopy([FromBody] CreateBookCopyDto bookCopyCreate)
        {
            if (bookCopyCreate == null)
                return BadRequest(ModelState);
             
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            BookCopy bookCopy = _mapper.Map<BookCopy>(bookCopyCreate);

            if (!_bookCopyRepository.CreateBookCopy(bookCopy))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return StatusCode(201, _mapper.Map<BookCopyDto>(bookCopy));
        }


        [HttpPut("{bookCopyId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdateBookCopy(int bookCopyId, [FromBody] UpdateBookCopyDto bookCopyUpdate)
        {
            if (bookCopyUpdate == null)
                return BadRequest(ModelState);

            if (!_bookCopyRepository.BookCopyExists(bookCopyId))
                return NotFound();


            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            BookCopy bookCopy = _mapper.Map<BookCopy>(bookCopyUpdate);
            bookCopy.Id = bookCopyId;

            if (!_bookCopyRepository.UpdateBookCopy(bookCopy))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }


        [HttpDelete("{bookCopyId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult DeleteBookCopy(int bookCopyId)
        {
            if (!_bookCopyRepository.BookCopyExists(bookCopyId))
                return NotFound();

            BookCopy bookCopy = _bookCopyRepository.GetBookCopy(bookCopyId);

            if (!_bookCopyRepository.DeleteBookCopy(bookCopy))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

    }
}
