using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Auth.Login;
using DonationHub.Application.Features.Auth.Logout;
using DonationHub.Application.Features.Auth.Refresh;
using DonationHub.Application.Features.Auth.Register;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController(IAuthService authService)
        : ControllerBase
    {

        [HttpPost("register")]
        
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequest request) 
        { 
            
         var registerOutcome = await authService.RegisterAsync(request);


            if (registerOutcome.ErrorCode == "Auth.EmailAlreadyExists")
            {
                return Conflict(registerOutcome);

            }
            else if (!registerOutcome.Succeeded)
            {

                return BadRequest(registerOutcome);
            
            }

            return StatusCode(StatusCodes.Status201Created, registerOutcome);
            
            
        
        
        
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            var result = await authService.LoginAsync(request);

      
            if (result.ErrorCode == "Auth.InvalidCredentials") return Unauthorized(result);


            if (result.ErrorCode == "Auth.AccountDeactivated")
                return StatusCode(StatusCodes.Status403Forbidden, result);


            if (string.IsNullOrWhiteSpace(result.AccessToken) ||
                 string.IsNullOrWhiteSpace(result.RefreshToken))
            {

                return StatusCode(
                StatusCodes.Status500InternalServerError);
            }

            return Ok(result);

            
        }





        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out Guid userId))
            {
                return Unauthorized();
            }

            var userDetails = await authService.GetMeAsync(userId);

            if (userDetails is null)
            {
                return Unauthorized();
            }

            return Ok(userDetails);
        }


        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(
            [FromBody] RefreshRequest request)
        {
            var result = await authService.RefreshAsync(request);

            if (result.ErrorCode == "Auth.RefreshTokenInvalid")
            {
                return Unauthorized(result);
            }

            if (result.ErrorCode == "Auth.AccountDeactivated")
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    result);
            }

            if (!result.Succeeded ||
                string.IsNullOrWhiteSpace(result.AccessToken) ||
                string.IsNullOrWhiteSpace(result.RefreshToken))
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError);
            }

            return Ok(result);
        }




        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout(
            [FromBody] LogoutRequest request)
        {
            
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

         
            if (!Guid.TryParse(userIdValue, out Guid userId))
            {
                return Unauthorized();
            }

            
            var result = await authService.LogoutAsync(
                userId,
                request);

        
            if (result.ErrorCode == "Auth.RefreshTokenInvalid")
            {
                return Unauthorized(result);
            }

           
            if (!result.Succeeded)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError);
            }

            
            return Ok(result);
        }




    }
}
