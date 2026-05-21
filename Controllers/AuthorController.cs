using AutoMapper;
using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AuthorController : Controller
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IMapper _mapper;
        public AuthorController(IAuthorRepository authorRepository, IMapper mapper)
        {
            _authorRepository = authorRepository;
            _mapper = mapper;
        }


        
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<AuthorDto>))]
        public IActionResult GetAuthors()
        {
            ICollection<AuthorDto> authors = _mapper.Map<ICollection<AuthorDto>>(_authorRepository.GetAuthors());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(authors);
        }


        
        [HttpGet("{authorId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(AuthorDto))]
        [ProducesResponseType(404)]
        public IActionResult GetAuthor(int authorId)
        {
            if (!_authorRepository.AuthorExists(authorId))
                return NotFound();

            AuthorDto author = _mapper.Map<AuthorDto>(_authorRepository.GetAuthor(authorId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(author);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(AuthorDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CreateAuthor([FromBody] CreateAuthorDto authorCreate)
        {
            if (authorCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Author author = _mapper.Map<Author>(authorCreate);

            if (!_authorRepository.CreateAuthor(author))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return StatusCode(201, _mapper.Map<AuthorDto>(author));
        }



        [HttpPut("{authorId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UptadeAuthor(int authorId, [FromBody] UpdateAuthorDto authorUptade)
        {
            if( authorUptade == null)
                return BadRequest(ModelState);

            if(!_authorRepository.AuthorExists(authorId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
              
            Author author = _mapper.Map<Author>(authorUptade);
            author.Id = authorId;

            if (!_authorRepository.UpdateAuthor(author))
            {
                ModelState.AddModelError("", "Something went wrong while saving ");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }


        [HttpDelete("{authorId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult DeleteAutor(int authorId)
        {
            if(!_authorRepository.AuthorExists(authorId))
                return NotFound();

            Author author = _authorRepository.GetAuthor(authorId);

            if (!_authorRepository.DeleteAuthor(author))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    } 
}
