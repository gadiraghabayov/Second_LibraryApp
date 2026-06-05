 using System.Runtime.InteropServices;
using LibraryApp.Api.Hubs;
using LibraryApp.Api.Services.Interfaces;
using LibraryApp.Application.Common.Builders;
using LibraryApp.Application.Common.Handlers;
using LibraryApp.Application.Common.Interfaces.IRepository;
using LibraryApp.Domain.Entities.LoanEntity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.SignalR;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Librarian, User")]
    public class LoanController : ControllerBase 
    {
        private readonly ILoanRepository _loanRepository;
        private readonly ILoanService _loanService;
        private readonly IMapper _mapper;
        private readonly IHubContext<NotificationHub> _hubContext;      
        private readonly ICacheService _cacheService;
        private readonly ILogger<LoanController> _logger;
        private readonly IBookCopyRepository _bookCopyRepository;



        public LoanController(ILoanRepository loanRepository,ILoanService loanService, IMapper mapper, IHubContext<NotificationHub> hubContext, ICacheService cacheService, ILogger<LoanController> logger, IBookCopyRepository bookCopyRepository)
        {
            _loanRepository = loanRepository;
            _loanService = loanService;
            _mapper = mapper;
            _hubContext = hubContext;
            _cacheService = cacheService;
            _logger = logger;
            _bookCopyRepository = bookCopyRepository;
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
            if (!_loanRepository.Exists(loanId))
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
        public async Task<IActionResult> CreateLoan([FromBody] CreateLoanDto loanCreate)
        {
            if (loanCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();



            // Chain of Responsibility — валидация перед созданием
            try
            {
                _loanService.ValidateLoan(int.Parse(userId), loanCreate.BookCopyId);
              
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // конкретная причина
            }

            // Если прошли все проверки — создаём займ
            Loan loan = new LoanBuilder()
                .WithUser(int.Parse(userId))
                .WithBookCopy(loanCreate.BookCopyId)
                .Build();
          

            if (!_loanService.CreateLoan(loan)) 
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            try
            {
                await _hubContext.Clients.All
              .SendAsync("ReceiveNotification", $"New loan created for user {loan.UserId} and book copy {loan.BookCopyId}");


                string? connectionId = await NotificationHub.GetConnectionId(_cacheService, userId);
                if (connectionId != null)
                    await _hubContext.Clients.Client(connectionId)
                        .SendAsync("ReceiveNotification", $"You have created a new loan for book copy {loan.BookCopyId} with due date {loan.DueDate}");
            }
            catch (Exception ex)
            {
                // Логируем ошибку но не прерываем запрос
                _logger.LogError(ex, "Failed to send notification for Loan ID: {LoanId}", loan.Id);
            }





            return StatusCode(201, _mapper.Map<LoanDto>(loan));
        }

        [HttpPut("{loanId}/return")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult ReturnLoan(int loanId)
        {
            if (!_loanRepository.Exists(loanId))
                return NotFound();

            Loan loan = _loanRepository.GetLoan(loanId);

            if (!_loanService.ReturnLoan(loan))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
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

            if (!_loanRepository.Exists(loanId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Loan loan = _mapper.Map<Loan>(loanUpdate);
            loan.Id = loanId;

            if (!_loanRepository.Update(loan))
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
            if (!_loanRepository.Exists(loanId))
                return NotFound();

            Loan loan = _loanRepository.GetLoan(loanId);

            if (!_loanRepository.Delete(loan))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
