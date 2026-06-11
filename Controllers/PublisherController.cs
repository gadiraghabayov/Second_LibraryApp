using LibraryApp.Application.Cqrs.Commands.Publishers.CreatePublisher;
using LibraryApp.Application.Cqrs.Commands.Publishers.CreatePublisher.Dtos;
using LibraryApp.Application.Cqrs.Commands.Publishers.DeletePublisher;
using LibraryApp.Application.Cqrs.Commands.Publishers.UpdatePublisher;
using LibraryApp.Application.Cqrs.Commands.Publishers.UpdatePublisher.Dtos;
using LibraryApp.Application.Cqrs.Queries.Publishers.GetPublisherById;
using LibraryApp.Application.Cqrs.Queries.Publishers.GetPublisherById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Publishers.GetPublisherByName;
using LibraryApp.Application.Cqrs.Queries.Publishers.GetPublisherByName.Dtos;
using LibraryApp.Application.Cqrs.Queries.Publishers.GetPublishers;
using LibraryApp.Application.Cqrs.Queries.Publishers.GetPublishers.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, User")]
    public class PublisherController(IMediator mediator) : ControllerBase
    {
         
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetPublishersResDto>))]
        public async Task<IActionResult> GetPublishers()
        {
            List<GetPublishersResDto> publishers = await mediator.Send(new GetPublishersQuery());
            return Ok(publishers);
        }

          
        [HttpGet("{publisherId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(GetPublisherByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetPublisher(int publisherId)
        {
            GetPublisherByIdResDto publisher = await mediator.Send(new GetPublisherByIdQuery
            {
                Request = new GetPublisherByIdReqDto { Id = publisherId }
            });   

            if (publisher == null) return NotFound();

            return Ok(publisher);
        }


        [HttpGet("name/{name}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(GetPublisherByNameResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetPublisherByName(string name)
        {
            GetPublisherByNameResDto publisher = await mediator.Send(new GetPublisherByNameQuery
            {
                Request = new GetPublisherByNameReqDto { Name = name }
            });

            if (publisher == null) return NotFound();

            return Ok(publisher);
        }



        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreatePublisherResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreatePublisher([FromBody] CreatePublisherReqDto publisherCreate)
        {
            CreatePublisherResDto createdPublisher = await mediator.Send(new CreatePublisherCommand
            {
                Request = publisherCreate
            });
              
            if (createdPublisher == null) return NotFound();

            return StatusCode(201, createdPublisher);
        }


        [HttpPut("{publisherId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdatePublisher(int publisherId,  [FromBody] UpdatePublisherReqDto  publisherUpdate)
        {
            UpdatePublisherResDto updatedPublisher = await mediator.Send(new UpdatePublisherCommand
            {
                Id = publisherId,
                Request = publisherUpdate
            });

            if (updatedPublisher == null) return NotFound();

            return NoContent();
        }


        [HttpDelete("{publisherId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeletePublisher(int publisherId)
        {
            bool deletePublisher = await mediator.Send(new DeletePublisherCommand
            {
                Id = publisherId
            });

            if (!deletePublisher) return NotFound();

            return NoContent();  
        }
    }
}
