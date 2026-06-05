using LibraryApp.Api.Hubs;
using LibraryApp.Api.Services.Interfaces;
using LibraryApp.Application.Common.Interfaces.IRepository;
using LibraryApp.Domain.Entities.FineEntity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize( Roles = "Admin, Librarian, User" )]
    public class FineController : ControllerBase
    {
        private readonly IFineRepository _fineRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ICacheService _cacheService;
        private readonly ILogger<FineController> _logger;

        public FineController(IFineRepository fineRepository, IMapper mapper, IHubContext<NotificationHub> hubContext, ICacheService cacheService, ILogger<FineController> logger   )
        {
            _fineRepository = fineRepository;
            _mapper = mapper;
            _hubContext = hubContext;
            _cacheService = cacheService;
            _logger = logger;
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
            if (!_fineRepository.Exists(fineId))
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
        public async Task<IActionResult> CreateFine([FromBody] CreateFineDto fineCreate)
        {
            if ( fineCreate == null )
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            Fine fine = _mapper.Map<Fine>(fineCreate);
            fine.UserId = int.Parse(userId);

            if (!_fineRepository.Create(fine))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }


            try
            {
                await _hubContext.Clients.All
               .SendAsync("ReceiveNotification", $"New fine created for User ID: {fine.UserId}, Amount: {fine.Amount:C}");


                string? connectionId = await NotificationHub.GetConnectionId(_cacheService, userId);
                if (connectionId != null)
                    await _hubContext.Clients.Client(connectionId)
                        .SendAsync("ReceiveNotification", $"You have a new fine of {fine.Amount:C} for Loan ID: {fine.LoanId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send fine notification for Fine ID: {FineId}", fine.Id);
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

            if (!_fineRepository.Exists(fineId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Fine fine = _mapper.Map<Fine>(fineUpdate);
            fine.Id = fineId;

            if (!_fineRepository.Update(fine))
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
            if (!_fineRepository.Exists(fineId))
                return NotFound();

            Fine fine = _fineRepository.GetFine(fineId);

            if (!_fineRepository.Delete(fine))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

    }
}
