using LibraryApp.Application.Cqrs.Commands.Category.CreateCategory;
using LibraryApp.Application.Cqrs.Commands.Category.CreateCategory.Dtos;
using LibraryApp.Application.Cqrs.Commands.Category.DeleteCategory;
using LibraryApp.Application.Cqrs.Commands.Category.UpdateCategory;
using LibraryApp.Application.Cqrs.Commands.Category.UpdateCategory.Dtos;
using LibraryApp.Application.Cqrs.Queries.Category.GetCategories;
using LibraryApp.Application.Cqrs.Queries.Category.GetCategories.Dtos;
using LibraryApp.Application.Cqrs.Queries.Category.GetCategoryById;
using LibraryApp.Application.Cqrs.Queries.Category.GetCategoryById.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;       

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
            //ICollection<CategoryDto> categories = _mapper.Map<ICollection<CategoryDto>>(_categoriesRepository.GetCategories());

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);


            //return Ok(categories);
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
            //if (!_categoriesRepository.Exists(categoryId))   
            //    return NotFound();

            //CategoryDto category = _mapper.Map<CategoryDto>(_categoriesRepository.GetCategory(categoryId));

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //return Ok(category);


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
            //if (categoryCreate == null)
            //    return BadRequest(ModelState);

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState);

            //Category category = _mapper.Map<Category>(categoryCreate);

            //if (!_categoriesRepository.Create(category))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return StatusCode(201, _mapper.Map<CategoryDto>(category));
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

            //if (categoryUpdate == null) 
            //    return BadRequest(ModelState);

            //if (!_categoriesRepository.Exists(categoryId))
            //    return NotFound();

            //if (!ModelState.IsValid)
            //    return BadRequest(ModelState); 

            //Category category = _mapper.Map<Category>(categoryUpdate);
            //category.Id = categoryId;

            //if (!_categoriesRepository.Update(category))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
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
            //if (!_categoriesRepository.Exists(categoryId))
            //    return NotFound();

            //Category category = _categoriesRepository.GetCategory(categoryId);

            //if (!_categoriesRepository.Delete(category))
            //{
            //    ModelState.AddModelError("", "Something went wrong while saving");
            //    return StatusCode(500, ModelState);
            //}

            //return NoContent();
        }

    }
}
