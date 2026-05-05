using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Librarian")]
    public class LoanController : Controller
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IMapper _mapper;

        public LoanController(ILoanRepository loanRepository, IMapper mapper)
        {
            _loanRepository = loanRepository;
            _mapper = mapper;
        }


        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<LoanDto>))]
        public IActionResult GetLoans()
        {
            ICollection<LoanDto> loans = _mapper.Map<ICollection<LoanDto>>(_loanRepository.GetLoans());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(loans);
        }

        [HttpGet("{loanId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(LoanDto))]
        [ProducesResponseType(404)]
        public IActionResult GetLoan(int loanId)
        {
            if (!_loanRepository.LoanExists(loanId))
                return NotFound();

            LoanDto loan = _mapper.Map<LoanDto>(_loanRepository.GetLoan(loanId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(loan);
        }

        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<LoanDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetLoansByUserId(int userId)
        {
            ICollection<LoanDto> loans = _mapper.Map<ICollection<LoanDto>>(_loanRepository.GetLoansByUserId(userId));

            if (loans == null || !loans.Any())
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(loans);

        }

        [HttpGet("bookcopy/{bookcopyId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<LoanDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetLoansByBookCopyId(int bookcopyId)
        {
            ICollection<LoanDto> loans = _mapper.Map<ICollection<LoanDto>>(_loanRepository.GetLoansByBookCopyId(bookcopyId));

            if (loans == null || !loans.Any())
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(loans);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(LoanDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CreateLoan([FromBody] CreateLoanDto loanCreate)
        {
            if (loanCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Loan loan = _mapper.Map<Loan>(loanCreate);

            if (!_loanRepository.CreateLoan(loan))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return StatusCode(201, _mapper.Map<LoanDto>(loan));
        }

        [HttpPut("{loanId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdateLoan(int loanId, [FromBody] UpdateLoanDto loanUpdate)
        {
            if (loanUpdate == null)
                return BadRequest(ModelState);

            if (!_loanRepository.LoanExists(loanId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Loan loan = _mapper.Map<Loan>(loanUpdate);
            loan.Id = loanId;

            if (!_loanRepository.UpdateLoan(loan))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }


        [HttpDelete("{loanId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult DeleteLoan(int loanId)
        {
            if (!_loanRepository.LoanExists(loanId))
                return NotFound();

            Loan loan = _loanRepository.GetLoan(loanId);

            if (!_loanRepository.DeleteLoan(loan))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
