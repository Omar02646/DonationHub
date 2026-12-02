
using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Categories.Create;
using DonationHub.Application.Features.Categories.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    public class CategoriesController(
        ICategoryService categoryService) : ControllerBase
    {


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateCategoryRequest request)
        {
            var result = await categoryService.CreateAsync(request);

            if (result.ErrorCode == "Category.NameAlreadyExists")
            {
                return Conflict(result);
            }

            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.CategoryId },
                result);
        }



        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var categories = await categoryService.GetAllAsync();

            return Ok(categories);
        }





        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await categoryService.GetByIdAsync(id);

            if (category is null)
            {
                return NotFound(new
                {
                    ErrorCode = "Category.NotFound"
                });
            }

            return Ok(category);
        }




        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateCategoryRequest request)
        {
            var result = await categoryService.UpdateAsync(id, request);

            if (result.ErrorCode == "Category.NotFound")
            {
                return NotFound(result);
            }

            if (result.ErrorCode == "Category.NameAlreadyExists")
            {
                return Conflict(result);
            }

            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }




        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await categoryService.DeleteAsync(id);

            if (result.ErrorCode == "Category.NotFound")
            {
                return NotFound(result);
            }

            if (result.ErrorCode == "Category.HasCampaigns")
            {
                return Conflict(result);
            }

            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return NoContent();
        }


    }
}
