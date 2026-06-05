using LibraryApp.Application.Cqrs.Commands.Reservation.CreateReservation;
using LibraryApp.Application.Cqrs.Commands.Reservation.CreateReservation.Dtos;
using LibraryApp.Application.Cqrs.Commands.Reservation.DeleteReservation;
using LibraryApp.Application.Cqrs.Commands.Reservation.UpdateReservation;
using LibraryApp.Application.Cqrs.Commands.Reservation.UpdateReservation.Dtos;
using LibraryApp.Application.Cqrs.Queries.Reservation.GetReservationById;
using LibraryApp.Application.Cqrs.Queries.Reservation.GetReservationById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Reservation.GetReservations;
using LibraryApp.Application.Cqrs.Queries.Reservation.GetReservations.Dtos;
using LibraryApp.Application.Cqrs.Queries.Reservation.GetReservationsByBookId;
using LibraryApp.Application.Cqrs.Queries.Reservation.GetReservationsByBookId.Dtos;
using LibraryApp.Application.Cqrs.Queries.Reservation.GetReservationsByUserId;
using LibraryApp.Application.Cqrs.Queries.Reservation.GetReservationsByUserId.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservationController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ICollection<GetReservationsResDto>))]
        public async Task<IActionResult> GetReservations()
        {
            List<GetReservationsResDto> reservations = await mediator.Send(new GetReservationsQuery());
            return Ok(reservations);

            //ICollection<ReservationDto> reservations = _mapper.Map<ICollection<ReservationDto>>(_reservationRepository.GetReservations());

            //if(!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(reservations);
        }

        [HttpGet("{reservationId}")]
        [ProducesResponseType(200, Type = typeof(GetReservationByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetReservation(int reservationId)
        {
            GetReservationByIdResDto reservation = await mediator.Send(new GetReservationByIdQuery
            {
                Request = new GetReservationByIdReqDto { Id = reservationId }
            });

            if (reservation == null) return NotFound();

            return Ok(reservation); 
            //if (!_reservationRepository.Exists(reservationId))
            //    return NotFound();

            //ReservationDto reservation = _mapper.Map<ReservationDto>(_reservationRepository.GetReservation(reservationId));

            //if(!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(reservation);
        }


        [HttpGet("user/{userId}")]
        [ProducesResponseType(200, Type = typeof(ICollection<GetReservationsByUserIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetReservationsByUserId(int userId)
        {
            List<GetReservationsByUserIdResDto> reservationsByUserId = await mediator.Send(new GetReservationsByUserIdQuery
            {
                Request = new GetReservationsByUserIdReqDto { UserId = userId }
            });

            if (reservationsByUserId == null) return NotFound();

            return Ok(reservationsByUserId);

            //    ICollection<ReservationDto> reservations = _mapper.Map<ICollection<ReservationDto>>(_reservationRepository.GetReservationsByUserId(userId));

            //    if ( reservations == null || !reservations.Any()) 
            //        return NotFound();

            //    if(!ModelState.IsValid)
            //        return BadRequest(ModelState); 

            //    return Ok(reservations); 
        }


        [HttpGet("book/{bookId}")]
        [ProducesResponseType(200, Type = typeof(ICollection<GetReservationsByBookIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetReservationsByBookId(int bookId)
        {
            List<GetReservationsByBookIdResDto> reservationsByBookId = await mediator.Send(new GetReservationsByBookIdQuery
            {
                Request = new GetReservationsByBookIdReqDto { BookId = bookId }
            });

            if (reservationsByBookId == null) return NotFound();

            return Ok(reservationsByBookId);

            //ICollection<ReservationDto> reservations = _mapper.Map<ICollection<ReservationDto>>(_reservationRepository.GetReservationsByBookId(bookId));

            //if (reservations == null || !reservations.Any())
            //    return NotFound();

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(reservations);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateReservationResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateReservation([FromBody] CreateReservationReqDto reservationCreate)
        {
            CreateReservationResDto createdReservation = await mediator.Send(new CreateReservationCommand
            {
                Request = reservationCreate
            });

            if (createdReservation == null) return BadRequest();

            return StatusCode(201, createdReservation);
            //if (reservationCreate == null)
            //    return BadRequest(ModelState); 

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Reservation reservation = _mapper.Map<Reservation>(reservationCreate);

            //if (!_reservationRepository.Create(reservation))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return StatusCode(201, _mapper.Map<ReservationDto>(reservation));
        }

        [HttpPut("{reservationId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateReservation(int reservationId, [FromBody] UpdateReservationReqDto reservationUpdate)
        {
            UpdateReservationResDto updatedReservation = await mediator.Send(new UpdateReservationCommand
            {
                Request = reservationUpdate,
                Id = reservationId
            });

            if (updatedReservation == null) return NotFound();

            return NoContent();
            //if (reservationUpdate == null)
            //    return BadRequest(ModelState);

            //if (!_reservationRepository.Exists(reservationId))
            //    return NotFound();

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Reservation reservation = _mapper.Map<Reservation>(reservationUpdate);
            //reservation.Id = reservationId;

            //if (!_reservationRepository.Update(reservation))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}
            //return NoContent();
        }



        [HttpDelete("{reservationId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteReservation(int reservationId)
        {
            var deleteReservation = await mediator.Send(new DeleteReservationCommand
            { 
                Id = reservationId 
            });

            if (!deleteReservation) return NotFound();

            return NoContent();
            //if (!_reservationRepository.Exists(reservationId))
            //    return NotFound();

            //Reservation reservation = _reservationRepository.GetReservation(reservationId);

            //if (!_reservationRepository.Delete(reservation))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
        }
    }
}
