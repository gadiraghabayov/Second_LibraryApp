using LibraryApp.Application.Cqrs.Commands.Reservations.CreateReservation;
using LibraryApp.Application.Cqrs.Commands.Reservations.CreateReservation.Dtos;
using LibraryApp.Application.Cqrs.Commands.Reservations.DeleteReservation;
using LibraryApp.Application.Cqrs.Commands.Reservations.UpdateReservation;
using LibraryApp.Application.Cqrs.Commands.Reservations.UpdateReservation.Dtos;
using LibraryApp.Application.Cqrs.Queries.Reservations.GetReservationById;
using LibraryApp.Application.Cqrs.Queries.Reservations.GetReservationById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Reservations.GetReservations;
using LibraryApp.Application.Cqrs.Queries.Reservations.GetReservations.Dtos;
using LibraryApp.Application.Cqrs.Queries.Reservations.GetReservationsByBookId;
using LibraryApp.Application.Cqrs.Queries.Reservations.GetReservationsByBookId.Dtos;
using LibraryApp.Application.Cqrs.Queries.Reservations.GetReservationsByUserId;
using LibraryApp.Application.Cqrs.Queries.Reservations.GetReservationsByUserId.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        }
    }
}
