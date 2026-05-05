using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IMapper _mapper;
        public ReservationController(IReservationRepository reservationRepository, IMapper mapper)
        {
            _reservationRepository = reservationRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ICollection<ReservationDto>))]
        public IActionResult GetReservations()
        {
            ICollection<ReservationDto> reservations = _mapper.Map<ICollection<ReservationDto>>(_reservationRepository.GetReservations());

            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(reservations);
        }

        [HttpGet("{reservationId}")]
        [ProducesResponseType(200, Type = typeof(ReservationDto))]
        [ProducesResponseType(404)]
        public IActionResult GetReservation(int reservationId)
        {
            if (!_reservationRepository.ReservationExists(reservationId))
                return NotFound();

            ReservationDto reservation = _mapper.Map<ReservationDto>(_reservationRepository.GetReservation(reservationId));

            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(reservation);
        }


        [HttpGet("user/{userId}")]
        [ProducesResponseType(200, Type = typeof(ICollection<ReservationDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetReservationsByUserId(int userId)
        {
            ICollection<ReservationDto> reservations = _mapper.Map<ICollection<ReservationDto>>(_reservationRepository.GetReservationsByUserId(userId));

            if ( reservations == null || !reservations.Any()) 
                return NotFound();
             
            if(!ModelState.IsValid)
                return BadRequest(ModelState); 

            return Ok(reservations);
        }


        [HttpGet("book/{bookId}")]
        [ProducesResponseType(200, Type = typeof(ICollection<ReservationDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetReservationsByBookId(int bookId)
        {
            ICollection<ReservationDto> reservations = _mapper.Map<ICollection<ReservationDto>>(_reservationRepository.GetReservationsByBookId(bookId));

            if (reservations == null || !reservations.Any())
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(reservations);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(ReservationDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CreateReservation([FromBody] CreateReservationDto reservationCreate)
        {
            if (reservationCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Reservation reservation = _mapper.Map<Reservation>(reservationCreate);

            if (!_reservationRepository.CreateReservation(reservation))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return StatusCode(201, _mapper.Map<ReservationDto>(reservation));
        }

        [HttpPut("{reservationId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdateReservation(int reservationId, [FromBody] UpdateReservationDto reservationUpdate)
        {
            if (reservationUpdate == null)
                return BadRequest(ModelState);

            if (!_reservationRepository.ReservationExists(reservationId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Reservation reservation = _mapper.Map<Reservation>(reservationUpdate);
            reservation.Id = reservationId;

            if (!_reservationRepository.UpdateReservation(reservation))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }



        [HttpDelete("{reservationId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult DeleteReservation(int reservationId)
        {
            if (!_reservationRepository.ReservationExists(reservationId))
                return NotFound();

            Reservation reservation = _reservationRepository.GetReservation(reservationId);

            if (!_reservationRepository.DeleteReservation(reservation))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
