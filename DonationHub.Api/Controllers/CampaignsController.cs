using DonationHub.Api.Extensions;
using DonationHub.Application.Features.Campaigns;
using DonationHub.Application.Features.Campaigns.Create;
using DonationHub.Application.Features.Campaigns.Delete;
using DonationHub.Application.Features.Campaigns.GetActive;
using DonationHub.Application.Features.Campaigns.GetById;
using DonationHub.Application.Features.Campaigns.GetSuccessStories;
using DonationHub.Application.Features.Campaigns.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/campaigns")]
    public sealed class CampaignsController(
        IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateCampaignRequest request,
            CancellationToken cancellationToken)
        {
            // 1. Extract current user ID

            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId)
                || userId == Guid.Empty)
            {
                return Unauthorized();
            }

            // 2. Map request to command

            var command = new CreateCampaignCommand(
                request.TitleAr,
                request.TitleEn,
                request.DescriptionAr,
                request.DescriptionEn,
                request.GoalAmount,
                request.EndDate,
                request.CategoryId,
                userId);

            // 3. Dispatch command

            var result = await mediator.Send(
                command,
                cancellationToken);

            // 4. Handle failure

            if (result.IsFailure)
            {
                return result.Error!
                    .ToProblemDetailsResult(HttpContext);
            }

            // 5. Return 201 Created with Location

            var campaignId = result.Value;

            return CreatedAtAction(
                nameof(GetById),
                new { id = campaignId },
                new
                {
                    campaignId,
                    request.TitleAr,
                    request.TitleEn,
                    request.DescriptionAr,
                    request.DescriptionEn
                });
        }




        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
                [FromRoute] Guid id,
                [FromBody] UpdateCampaignRequest request,
                CancellationToken cancellationToken)
        {
            var command = new UpdateCampaignCommand(
                id,
                request.TitleAr,
                request.TitleEn,
                request.DescriptionAr,
                request.DescriptionEn,
                request.GoalAmount,
                request.EndDate,
                request.CategoryId,
                request.RowVersion);

            var result = await mediator.Send(
                command,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!
                    .ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteCampaignCommand(id), cancellationToken);
            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return NoContent();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyList<CampaignListItemResponse>>> GetActive(
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetActiveCampaignsQuery(ResolveLanguage()), cancellationToken);
            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }

        [HttpGet("success-stories")]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyList<CampaignListItemResponse>>> GetSuccessStories(
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetSuccessStoriesQuery(ResolveLanguage()), cancellationToken);
            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<CampaignDetailsResponse>> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetCampaignByIdQuery(id, ResolveLanguage()), cancellationToken);
            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }

        private CampaignLanguage ResolveLanguage() =>
            string.Equals(Request.Headers.AcceptLanguage.ToString().Trim(), "ar", StringComparison.OrdinalIgnoreCase)
                ? CampaignLanguage.Arabic
                : CampaignLanguage.English;
    }






}
