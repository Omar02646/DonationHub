
using DonationHub.Api.Extensions;
using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Categories.Create;
using DonationHub.Application.Features.Categories.Delete;
using DonationHub.Application.Features.Categories.GetAll;
using DonationHub.Application.Features.Categories.GetById;
using DonationHub.Application.Features.Categories.Update;
using DonationHub.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    public class CategoriesController(
        IMediator mediator) : ControllerBase
    {



        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var command = new CreateCategoryCommand(
                request.NameAr,
                request.NameEn,
                request.DescriptionAr,
                request.DescriptionEn);

            var result = await mediator.Send(
                command,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value },
                new { categoryId = result.Value });
        }




        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
             CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetCategoriesQuery(),
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }






        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetCategoryByIdQuery(id),
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }






        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateCategoryCommand(
                id,
                request.NameAr,
                request.NameEn,
                request.DescriptionAr,
                request.DescriptionEn);

            var result = await mediator.Send(
                command,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok();
        }






        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new DeleteCategoryCommand(id),
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return NoContent();
        }



    }
}
