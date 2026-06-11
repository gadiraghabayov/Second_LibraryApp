using LibraryApp.Application.Cqrs.Commands.Categories.CreateCategory;
using LibraryApp.Application.Cqrs.Commands.Categories.CreateCategory.Dtos;
using LibraryApp.Application.Cqrs.Commands.Categories.DeleteCategory;
using LibraryApp.Application.Cqrs.Commands.Categories.UpdateCategory;
using LibraryApp.Application.Cqrs.Commands.Categories.UpdateCategory.Dtos;
using LibraryApp.Application.Cqrs.Queries.Categories.GetCategories;
using LibraryApp.Application.Cqrs.Queries.Categories.GetCategories.Dtos;
using LibraryApp.Application.Cqrs.Queries.Categories.GetCategoryById;
using LibraryApp.Application.Cqrs.Queries.Categories.GetCategoryById.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, User")] 
    public class CategoryController(IMediator mediator) : ControllerBase
    {
  
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GetCategoriesResDto>))]
        public async Task<IActionResult> GetCategories()
        {
            List<GetCategoriesResDto> categories = await mediator.Send(new GetCategoriesQuery());
            return Ok(categories);
        }
          
        [HttpGet("{categoryId}")]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(GetCategoryByIdResDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetCategory(int categoryId)
        {
            GetCategoryByIdResDto category = await mediator.Send(new GetCategoryByIdQuery
            {
                Request = new GetCategoryByIdReqDto { Id = categoryId }
            });

            if (category == null)
                return NotFound();  

            return Ok(category);
        }



        [HttpPost]
        [ProducesResponseType(201, Type = typeof(CreateCategoryResDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryReqDto categoryCreate)
        {
            CreateCategoryResDto createCategory = await mediator.Send(new CreateCategoryCommand
            {
                Request = categoryCreate
            });

            if (createCategory == null) return BadRequest();

            return StatusCode(201, createCategory);
        }


        [HttpPut("{categoryId}")]
        [ProducesResponseType(204)] 
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateCategory(int categoryId, [FromBody] UpdateCategoryReqDto categoryUpdate)
        {
            UpdateCategoryResDto updateCategory = await mediator.Send(new UpdateCategoryCommand
            {
                Id = categoryId,
                Request = categoryUpdate
            });

            if (updateCategory == null) return NotFound();

            return NoContent(); 
        }


        [HttpDelete("{categoryId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteCategory(int categoryId)
        {

            bool deleteCategory = await mediator.Send(new DeleteCategoryCommand
            {
                Id = categoryId
            });

            if (!deleteCategory) return NotFound();

            return NoContent();
        }
    }
}
