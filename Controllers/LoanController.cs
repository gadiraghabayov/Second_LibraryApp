
using System.Security.Claims;
using LibraryApp.Application.Cqrs.Commands.Loans.CreateLoan;
using LibraryApp.Application.Cqrs.Commands.Loans.CreateLoan.Dtos;
using LibraryApp.Application.Cqrs.Commands.Loans.DeleteLoan;
using LibraryApp.Application.Cqrs.Commands.Loans.ReturnLoan;
using LibraryApp.Application.Cqrs.Commands.Loans.ReturnLoan.Dtos;
using LibraryApp.Application.Cqrs.Commands.Loans.UpdateLoan;
using LibraryApp.Application.Cqrs.Commands.Loans.UpdateLoan.Dtos;
using LibraryApp.Application.Cqrs.Queries.Loans.GetLoanById;
using LibraryApp.Application.Cqrs.Queries.Loans.GetLoanById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Loans.GetLoans;
using LibraryApp.Application.Cqrs.Queries.Loans.GetLoans.Dtos;
using LibraryApp.Application.Cqrs.Queries.Loans.GetLoansByBookCopyId;
using LibraryApp.Application.Cqrs.Queries.Loans.GetLoansByBookCopyId.Dtos;
using LibraryApp.Application.Cqrs.Queries.Loans.GetLoansByUserId;
using LibraryApp.Application.Cqrs.Queries.Loans.GetLoansByUserId.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sLibraryApp.Application.Cqrs.Commands.Loans.UpdateLoan.Dtos;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Librarian, User")]
    public class LoanController(IMediator mediator) : ControllerBase 
    {
       
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetLoansResDto>))]
        public async Task<IActionResult> GetLoans()
        {
            List<GetLoansResDto> loans = await mediator.Send(new GetLoansQuery());

            return Ok(loans);
        }

        [HttpGet("{loanId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(GetLoanByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetLoan(int loanId)
        {
            GetLoanByIdResDto loan = await mediator.Send(new GetLoanByIdQuery
            {
                Request = new GetLoanByIdReqDto { LoanId = loanId }
            });

            if (loan == null) { return NotFound(); }

            return Ok(loan);
        }

        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetLoansByUserIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetLoansByUserId(int userId)
        {
            List<GetLoansByUserIdResDto> loans = await mediator.Send(new GetLoansByUserIdQuery
            {
                Request = new GetLoansByUserIdReqDto { UserId = userId }
            });

            if (loans == null) { return NotFound(); }

            return Ok(loans);
        }
      

        [HttpGet("bookcopy/{bookcopyId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetLoansByBookCopyIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetLoansByBookCopyId(int bookcopyId) 
        {
            List<GetLoansByBookCopyIdResDto> loans = await mediator.Send(new GetLoansByBookCopyIdQuery
            {
                Request = new GetLoansByBookCopyIdReqDto { BookCopyId = bookcopyId }
            });

            if (loans == null) { return NotFound(); };

            return Ok(loans);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateLoanResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateLoan([FromBody] CreateLoanReqDto loanCreate)
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            try
            {
                CreateLoanResDto createdLoan = await mediator.Send(new CreateLoanCommand
                {
                    UserId = userId,
                    Request = loanCreate
                });

                return StatusCode(201, createdLoan);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPut("{loanId}/return")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ReturnLoan(int loanId)
        {
            ReturnLoanResDto loan = await mediator.Send(new ReturnLoanCommand { LoanId = loanId });

            if (loan == null) return NotFound();

            return NoContent();
        }


        [HttpPut("{loanId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateLoan(int loanId, [FromBody] UpdateLoanReqDto loanUpdate)
        {
            UpdateLoanResDto loan = await mediator.Send(new UpdateLoanCommand
            {
                LoanId = loanId,
                Request = loanUpdate
            });

            if (loan == null) return NotFound();

            return NoContent();
        }  


        [HttpDelete("{loanId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteLoan(int loanId) 
        {
            bool loan = await mediator.Send(new DeleteLoanCommand
            {
                LoanId = loanId
            });

            if (!loan) return NotFound();

            return NoContent();
        }
    }
}
