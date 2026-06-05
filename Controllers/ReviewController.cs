using LibraryApp.Application.Cqrs.Commands.Review.CreateReview;
using LibraryApp.Application.Cqrs.Commands.Review.CreateReview.Dtos;
using LibraryApp.Application.Cqrs.Commands.Review.DeleteReview;
using LibraryApp.Application.Cqrs.Commands.Review.UpdateReview;
using LibraryApp.Application.Cqrs.Commands.Review.UpdateReview.Dtos;
using LibraryApp.Application.Cqrs.Queries.Review.GetReviewById;
using LibraryApp.Application.Cqrs.Queries.Review.GetReviewById.Dtos;
using LibraryApp.Application.Cqrs.Queries.Review.GetReviews;
using LibraryApp.Application.Cqrs.Queries.Review.GetReviews.Dtos;
using LibraryApp.Application.Cqrs.Queries.Review.GetReviewsByBookId;
using LibraryApp.Application.Cqrs.Queries.Review.GetReviewsByBookId.Dtos;
using LibraryApp.Application.Cqrs.Queries.Review.GetReviewsByUserId;
using LibraryApp.Application.Cqrs.Queries.Review.GetReviewsByUserId.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewController(IMediator mediator) : ControllerBase
    {
  
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<GetReviewsResDto>))]
        public async Task<IActionResult> GetReviews()
        {
            List<GetReviewsResDto> reviews = await mediator.Send(new GetReviewsQuery());
            return Ok(reviews);
            //ICollection<GetReviewsResDto> reviews = _mapper.Map<ICollection<GetReviewsResDto>>(_reviewRepository.GetReviews());

            //if(!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(reviews); 
        }
          
        [HttpGet("{reviewId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(GetReviewByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetReview(int reviewId) 
        {
            GetReviewByIdResDto review = await mediator.Send(new GetReviewByIdQuery
            {
                Request = new GetReviewByIdReqDto { Id = reviewId }
            });

            if (review == null) return NotFound();

            return Ok(review);
            //if(!_reviewRepository.Exists(reviewId))
            //    return NotFound();

            //ReviewDto review = _mapper.Map<ReviewDto>(_reviewRepository.GetReview(reviewId)); 

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(review);

        }


        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<GetReviewsByUserIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetReviewsByUserId(int userId)
        {
            var reviews = await mediator.Send(new GetReviewsByUserIdQuery
            {
                Request = new GetReviewsByUserIdReqDto { UserId = userId }
            }); 

            if (reviews == null) return NotFound();

            return Ok(reviews);

            //ICollection<ReviewDto> reviews = _mapper.Map<ICollection<ReviewDto>>(_reviewRepository.GetReviewsByUserId(userId));

            //if ( reviews == null || !reviews.Any())
            //    return NotFound();

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState); 

            //return Ok(reviews);
        }


        [HttpGet("book/{bookId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ICollection<GetReviewsByBookIdResDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetReviewsByBookId(int bookId)
        {
            List<GetReviewsByBookIdResDto> reviews = await mediator.Send(new GetReviewsByBookIdQuery
            {
                Request = new GetReviewsByBookIdReqDto { BookId = bookId }
            });

            if (reviews == null) return NotFound();

            return Ok(reviews);

            //ICollection<ReviewDto> reviews = _mapper.Map<ICollection<ReviewDto>>(_reviewRepository.GetReviewsByBookId(bookId));

            //if (reviews == null || !reviews.Any())
            //    return NotFound();

            //if(!ModelState.IsValid)
            //    return BadRequest(ModelState); 

            //return Ok(reviews);
        }


        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateReviewResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewReqDto reviewCreate)
        {
            CreateReviewResDto createdReview = await mediator.Send(new CreateReviewCommand
            {
                Request = reviewCreate
            });

            if (createdReview == null) return BadRequest();

            return StatusCode(201, createdReview);


            //if (reviewCreate == null)
            //    return BadRequest(ModelState);

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Review review = _mapper.Map<Review>(reviewCreate); 

            //if (!_reviewRepository.Create(review))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return StatusCode(201, _mapper.Map<ReviewDto>(review));
        }


        [HttpPut("{reviewId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateReview(int reviewId, [FromBody] UpdateReviewReqDto reviewUpdate)
        {
            var updatedReview = await mediator.Send(new UpdateReviewCommand
            {
                Id = reviewId,
                Request = reviewUpdate
            });

            if (updatedReview == null) return NotFound();

            return NoContent();
            //if (reviewUpdate == null) 
            //    return BadRequest(ModelState);

            //if (!_reviewRepository.Exists(reviewId))
            //    return NotFound();


            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Review review = _mapper.Map<Review>(reviewUpdate);
            //review.Id = reviewId;

            //if (!_reviewRepository.Update(review))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
        }


        [HttpDelete("{reviewId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            bool deletedReview = await mediator.Send(new DeleteReviewCommand
            {
                Id = reviewId
            });

            if (!deletedReview) return NotFound();

            return NoContent();

            //if (!_reviewRepository.Exists(reviewId))
            //    return NotFound();

            //Review review = _reviewRepository.GetReview(reviewId);

            //if (!_reviewRepository.Delete(review))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
        }
    }

}

