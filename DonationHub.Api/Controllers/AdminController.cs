
using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Admin.Staff;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController(IAuthService authService)
        : ControllerBase
    {



        [HttpPost("staff")]
        public async Task<IActionResult> CreateStaff(
            [FromBody] CreateStaffRequest request)
        {
            var result = await authService.CreateStaffAsync(request);

            if (result.ErrorCode == "Auth.EmailAlreadyExists")
            {
                return Conflict(result);
            }

            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return StatusCode(StatusCodes.Status201Created, result);
        }



    }
}
