using LibraryApp.Application.Cqrs.Commands.Fines.CreateFine;
using LibraryApp.Application.Cqrs.Commands.Fines.CreateFine.Dtos;
using LibraryApp.Application.Cqrs.Commands.Fines.DeleteFine;
using LibraryApp.Application.Cqrs.Commands.Fines.UpdateFine;
using LibraryApp.Application.Cqrs.Commands.Fines.UpdateFine.Dtos;
using LibraryApp.Application.Cqrs.Queries.Fines.GetFineById;
using LibraryApp.Application.Cqrs.Queries.Fines.GetFineById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Fines.GetFines;
using LibraryApp.Application.Cqrs.Queries.Fines.GetFines.Dtos;
using LibraryApp.Application.Cqrs.Queries.Fines.GetFinesByLoanId;
using LibraryApp.Application.Cqrs.Queries.Fines.GetFinesByLoanId.Dtos;
using LibraryApp.Application.Cqrs.Queries.Fines.GetFinesByUserId;
using LibraryApp.Application.Cqrs.Queries.Fines.GetFinesByUserId.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize( Roles = "Admin, Librarian, User" )]
    public class FineController(IMediator mediator) : ControllerBase
    {
      
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<GetFinesResDto>))]
        public async Task<IActionResult> GetFines()  
        {
            List<GetFinesResDto> fines = await mediator.Send(new GetFinesQuery());
            return Ok(fines);
        }


        [HttpGet("{fineId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(GetFineByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetFine( int fineId)
        {
            GetFineByIdResDto fine = await mediator.Send(new GetFineByIdQuery
            {
                Request = new GetFineByIdReqDto { Id = fineId }
            });

            if (fine == null) return NotFound();

            return Ok(fine);
        }

        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<GetFinesByUserIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetFinesByUserId( int userId)
        {
            List<GetFinesByUserIdResDto> fines = await mediator.Send(new GetFinesByUserIdQuery
            {
                Request = new GetFinesByUserIdReqDto { UserId = userId }
            });

            if (!fines.Any()) return NotFound(); 

            return Ok(fines);
        }

        [HttpGet("loan/{loanId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<GetFinesByLoanIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetFinesByLoanId( int loanId)
        {
            List<GetFinesByLoanIdResDto> fines = await mediator.Send(new GetFinesByLoanIdQuery
            {
                Request = new GetFinesByLoanIdReqDto { LoanId = loanId }
            });

            if (!fines.Any()) return NotFound();

            return Ok(fines);
        }

        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateFineResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateFine([FromBody] CreateFineReqDto fineCreate)
        {
            try
            {
                CreateFineResDto createdFine = await mediator.Send(new CreateFineCommand
                {
                    Request = fineCreate

                });

                return StatusCode(201, createdFine);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPut("{fineId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateFine(int fineId, [FromBody] UpdateFineReqDto fineUpdate)
        {
            UpdateFineResDto updatedFIne = await mediator.Send(new UpdateFineCommand
            {
                FineId = fineId,
                Request = fineUpdate
            });

            if (updatedFIne == null) return NotFound();

            return NoContent();
        }


        [HttpDelete("{fineId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteFine(int fineId) 
        {
            bool deletedFine = await mediator.Send(new DeleteFineCommand
            {
                Id = fineId 
            });

            if (!deletedFine) return NotFound();

            return NoContent();
        }

    }
}
