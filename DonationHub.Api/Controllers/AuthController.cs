using DonationHub.Api.Extensions;
using DonationHub.Application.Features.Auth.Login;
using DonationHub.Application.Features.Auth.Logout;
using DonationHub.Application.Features.Auth.Me;
using DonationHub.Application.Features.Auth.Refresh;
using DonationHub.Application.Features.Auth.Register;
using DonationHub.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController(IMediator mediator)
        : ControllerBase
    {

       


        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
    [FromBody] RegisterRequest request,
    CancellationToken cancellationToken)
        {
            var command = new RegisterCommand(
                request.Email,
                request.FullName,
                request.Password,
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
                new { succeeded = true });
        }




        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request,
            CancellationToken cancellationToken)
        {
            var command = new LoginCommand(
                request.Email,
                request.Password);

            var result = await mediator.Send(
                command,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }





        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me(
            CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out Guid userId)
                        || userId == Guid.Empty)
            {
                return Unauthorized();
            }

            var query = new GetCurrentUserQuery(userId);

            var result = await mediator.Send(
                query,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }




        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(
            [FromBody] RefreshRequest request,
            CancellationToken cancellationToken)
        {
            var command = new RefreshTokenCommand(
                request.RefreshToken);

            var result = await mediator.Send(
                command,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(result.Value);
        }




        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout(
            [FromBody] LogoutRequest request,
            CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out Guid userId)
                    || userId == Guid.Empty)
            {
                return Unauthorized();
            }

            var command = new LogoutCommand(
                userId,
                request.RefreshToken);

            var result = await mediator.Send(
                command,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.Error!.ToProblemDetailsResult(HttpContext);
            }

            return Ok(new { succeeded = true });
        }




    }
}
