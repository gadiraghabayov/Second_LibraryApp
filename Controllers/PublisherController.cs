using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PublisherController : Controller
    {
        private readonly IPublisherRepository _publisherRepository;
        private readonly IMapper _mapper;

        public PublisherController(IPublisherRepository publisherRepository, IMapper mapper)
        {
            _publisherRepository = publisherRepository;
            _mapper = mapper;
        }
         
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<PublisherDto>))]
        public IActionResult GetPublishers()
        {
            ICollection<PublisherDto> publishers = _mapper.Map<ICollection<PublisherDto>>(_publisherRepository.GetPublishers());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(publishers);
        }


        [HttpGet("{publisherId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(PublisherDto))]
        [ProducesResponseType(404)]
        public IActionResult GetPublisher(int publisherId)
        {
            if(!_publisherRepository.PublisherExists(publisherId))
                return NotFound();

            PublisherDto publisher = _mapper.Map<PublisherDto>(_publisherRepository.GetPublisher(publisherId));

            if(!ModelState.IsValid)
                return BadRequest(ModelState);
           
            return Ok(publisher);
        }


        [HttpGet("name/{name}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(PublisherDto))]
        [ProducesResponseType(404)]
        public IActionResult GetPublisherByName(string name)
        {
            PublisherDto publisher = _mapper.Map<PublisherDto>(_publisherRepository.GetPublisherByName(name));

            if (publisher == null)
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(publisher);
        }



        [HttpPost]
        [ProducesResponseType(201, Type = typeof(PublisherDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CreatePublisher([FromBody] CreatePublisherDto publisherCreate)
        {
            if (publisherCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Publisher publisher = _mapper.Map<Publisher>(publisherCreate);

            if (!_publisherRepository.CreatePublisher(publisher))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return StatusCode(201, _mapper.Map<PublisherDto>(publisher));
        }


        [HttpPut("{publisherId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdatePublisher(int publisherId,  [FromBody] UpdatePublisherDto publisherUpdate)
        {
            if ( publisherUpdate == null)
                return BadRequest(ModelState);
             
            if(!_publisherRepository.PublisherExists(publisherId))
                return NotFound();


            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            Publisher publisher = _mapper.Map<Publisher>(publisherUpdate);
            publisher.Id = publisherId;

            if (!_publisherRepository.UpdatePublisher(publisher))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }


        [HttpDelete("{publisherId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult DeletePublisher(int publisherId)
        {
            if (!_publisherRepository.PublisherExists(publisherId))
                return NotFound();

            Publisher publisher = _publisherRepository.GetPublisher(publisherId);

            if (!_publisherRepository.DeletePublisher(publisher))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
