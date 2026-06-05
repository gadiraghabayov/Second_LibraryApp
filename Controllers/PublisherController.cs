using LibraryApp.Application.Cqrs.Commands.Publisher.CreatePublisher;
using LibraryApp.Application.Cqrs.Commands.Publisher.CreatePublisher.Dtos;
using LibraryApp.Application.Cqrs.Commands.Publisher.DeletePublisher;
using LibraryApp.Application.Cqrs.Commands.Publisher.UpdatePublisher;
using LibraryApp.Application.Cqrs.Commands.Publisher.UpdatePublisher.Dtos;
using LibraryApp.Application.Cqrs.Queries.Publisher.GetPublisherById;
using LibraryApp.Application.Cqrs.Queries.Publisher.GetPublisherById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Publisher.GetPublisherByName;
using LibraryApp.Application.Cqrs.Queries.Publisher.GetPublisherByName.Dtos;
using LibraryApp.Application.Cqrs.Queries.Publisher.GetPublishers;
using LibraryApp.Application.Cqrs.Queries.Publisher.GetPublishers.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;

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
            //ICollection<PublisherDto> publishers = _mapper.Map<ICollection<PublisherDto>>(_publisherRepository.GetPublishers());

            //if (!ModelState.IsValid)    
            //{
            //    return BadRequest(ModelState);
            //}
            //return Ok(publishers);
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
            //if(!_publisherRepository.Exists(publisherId))
            //    return NotFound();

            //PublisherDto publisher = _mapper.Map<PublisherDto>(_publisherRepository.GetPublisher(publisherId));

            //if(!ModelState.IsValid)
            //    return BadRequest(ModelState);
           
            //return Ok(publisher);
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

            //PublisherDto publisher = _mapper.Map<PublisherDto>(_publisherRepository.GetPublisherByName(name));

            //if (publisher == null)
            //    return NotFound();

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(publisher);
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
            //if (publisherCreate == null)
            //    return BadRequest(ModelState);   

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Publisher publisher = _mapper.Map<Publisher>(publisherCreate);

            //if (!_publisherRepository.Create(publisher))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return StatusCode(201, _mapper.Map<PublisherDto>(publisher));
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
            //if ( publisherUpdate == null)
            //    return BadRequest(ModelState);

            //if(!_publisherRepository.Exists(publisherId))
            //    return NotFound();


            //if(!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Publisher publisher = _mapper.Map<Publisher>(publisherUpdate);
            //publisher.Id = publisherId;

            //if (!_publisherRepository.Update(publisher))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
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
            //if (!_publisherRepository.Exists(publisherId))
            //    return NotFound();

            //Publisher publisher = _publisherRepository.GetPublisher(publisherId);

            //if (!_publisherRepository.Delete(publisher))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
        }
    }
}
