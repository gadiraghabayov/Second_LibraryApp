using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;

        public ReviewController(IReviewRepository reviewRepository, IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<ReviewDto>))]
        public IActionResult GetReviews()
        {
            ICollection<ReviewDto> reviews = _mapper.Map<ICollection<ReviewDto>>(_reviewRepository.GetReviews());

            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(reviews);
        }
          
        [HttpGet("{reviewId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ReviewDto))]
        [ProducesResponseType(404)]
        public IActionResult GetReview(int reviewId) 
        {
            if(!_reviewRepository.ReviewExists(reviewId))
                return NotFound();

            ReviewDto review = _mapper.Map<ReviewDto>(_reviewRepository.GetReview(reviewId)); 

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(review);

        }


        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<ReviewDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetReviewByUserId(int userId)
        {
            ICollection<ReviewDto> reviews = _mapper.Map<ICollection<ReviewDto>>(_reviewRepository.GetReviewsByUserId(userId));

            if ( reviews == null || !reviews.Any())
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState); 

            return Ok(reviews);
        }


        [HttpGet("book/{bookId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<ReviewDto>))]
        [ProducesResponseType(404)]
        public IActionResult GetReviewsByBookId(int bookId)
        {
            ICollection<ReviewDto> reviews = _mapper.Map<ICollection<ReviewDto>>(_reviewRepository.GetReviewsByBookId(bookId));

            if (reviews == null || !reviews.Any())
                return NotFound();

            if(!ModelState.IsValid)
                return BadRequest(ModelState); 
            
            return Ok(reviews);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(ReviewDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CreateReview([FromBody] CreateReviewDto reviewCreate)
        {
            if (reviewCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Review review = _mapper.Map<Review>(reviewCreate); 

            if (!_reviewRepository.CreateReview(review))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return StatusCode(201, _mapper.Map<ReviewDto>(review));
        }


        [HttpPut("{reviewId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdateReview(int reviewId, [FromBody] UpdateReviewDto reviewUpdate)
        {
            if (reviewUpdate == null)
                return BadRequest(ModelState);

            if (!_reviewRepository.ReviewExists(reviewId))
                return NotFound();


            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Review review = _mapper.Map<Review>(reviewUpdate);
            review.Id = reviewId;

            if (!_reviewRepository.UpdateReview(review))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }


        [HttpDelete("{reviewId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult DeleteReview(int reviewId)
        {
            if (!_reviewRepository.ReviewExists(reviewId))
                return NotFound();

            Review review = _reviewRepository.GetReview(reviewId);

            if (!_reviewRepository.DeleteReview(review))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }

}

