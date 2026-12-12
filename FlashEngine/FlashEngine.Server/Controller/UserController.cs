using FlashEngine.DomainService.Interface;
using FlashEngine.Server.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace FlashEngine.Server.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> RegisterUser([FromBody] RegisterRequest registerRequest, CancellationToken ct)
        {
            try
            {
                var token = await userService.RegisterAsync(
                registerRequest.UserName,
                registerRequest.Email,
                registerRequest.Password,
                registerRequest.Role,
                ct);

                return Ok(new AuthResponse(token));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> LoginUser([FromBody] LoginRequest loginRequest, CancellationToken ct)
        {
            try
            {
                var token = await userService.LoginAsync(
                loginRequest.Email,
                loginRequest.Password,
                ct);

                return Ok(new AuthResponse(token));
            }
            catch (UnauthorizedAccessException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserProfileResponse>> GetSelfProfile(CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();
            var user = await userService.GetUserAsync(userId, ct);
            if (user is null)
                return NotFound();

            return Ok(new UserProfileResponse(user.UserId, user.UserName, user.Email, user.Role));
        }
    }

}
