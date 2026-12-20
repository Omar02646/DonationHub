
using DonationHub.Api.Extensions;
using DonationHub.Application.Features.Admin.Staff;
using DonationHub.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController(IMediator mediator)
        : ControllerBase
    {
        [HttpPost("staff")]
        public async Task<IActionResult> CreateStaff(
            [FromBody] CreateStaffRequest request,
            CancellationToken cancellationToken)
        {
            var command = new CreateStaffCommand(
                request.Email,
                request.FullName,
                request.TemporaryPassword,
                request.Role,
                request.PreferredLanguage);

            var result = await mediator.Send(
                command,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    succeeded = true,
                    userId = result.Value
                });
        }
    }
}
