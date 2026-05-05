using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Librarian")]
    public class FineController : Controller
    {
        private readonly IFineRepository _fineRepository;
        private readonly IMapper _mapper;

        public FineController(IFineRepository fineRepository, IMapper mapper)
        {
            _fineRepository = fineRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<FineDto>))]
        public IActionResult GetFines()
        {
            ICollection<FineDto> fines = _mapper.Map<ICollection<FineDto>>(_fineRepository.GetFines());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(fines);
        }


        [HttpGet("{fineId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(FineDto))]
        [ProducesResponseType(404)]
        public IActionResult GetFine( int fineId)
        {
            if (!_fineRepository.FineExists(fineId))
                return NotFound();

            FineDto fine = _mapper.Map<FineDto>(_fineRepository.GetFine(fineId));

            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(fine);
        }

        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<FineDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetFinesByUserId( int userId)
        {
            ICollection<FineDto> fines = _mapper.Map<ICollection<FineDto>>(_fineRepository.GetFinesByUserId(userId));

            if ( fines  == null || !fines.Any() )
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(fines);
        }

        [HttpGet("loan/{loanId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<FineDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetFinesByLoanId( int loanId)
        {
            ICollection<FineDto> fines = _mapper.Map<ICollection<FineDto>>(_fineRepository.GetFinesByLoanId(loanId));

            if ( fines == null || !fines.Any() )
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(fines);
        }

        [HttpPost]
        [ProducesResponseType(201, Type = typeof(FineDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CreateFine([FromBody] CreateFineDto fineCreate)
        {
            if ( fineCreate == null )
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Fine fine = _mapper.Map<Fine>(fineCreate);

            if (!_fineRepository.CreateFine(fine))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return StatusCode(201, _mapper.Map<FineDto>(fine));
        }


        [HttpPut("{fineId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdateFine(int fineId, [FromBody] UpdateFineDto fineUpdate)
        {
            if (fineUpdate == null)
                return BadRequest(ModelState);

            if (!_fineRepository.FineExists(fineId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Fine fine = _mapper.Map<Fine>(fineUpdate);
            fine.Id = fineId;

            if (!_fineRepository.UpdateFine(fine))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }


        [HttpDelete("{fineId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult DeleteFine(int fineId)
        {
            if (!_fineRepository.FineExists(fineId))
                return NotFound();

            Fine fine = _fineRepository.GetFine(fineId);

            if (!_fineRepository.DeleteFine(fine))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

    }
}
