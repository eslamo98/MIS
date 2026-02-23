using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.Application.DTOs.Auth;
using MIS.Application.Features.Auth.Commands;
using MIS.Application.Features.Auth.Queries.GetCurrentUser;
using MIS.Application.Interfaces.Services;
using MIS.Common.Interfaces;
using MIS.Common.Models;
using System.Threading.Tasks;

namespace MIS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;

        public AuthController(IMediator mediator, ICurrentUserService currentUserService)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AuthenticationResponseDto>>> Register([FromBody] RegisterRequestDto request)
        {
            var command = new RegisterCommand
            {
                Username = request.Username,
                Email = request.Email,
                Password = request.Password,
                ConfirmPassword = request.ConfirmPassword,
                PhoneNumber = request.PhoneNumber,
                NationalId = request.NationalId,
                Nickname = request.Nickname,
                IpAddress = _currentUserService.IpAddress
            };

            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                SetRefreshTokenCookie(result.Data.RefreshToken, result.Data.RefreshTokenExpiration);
            }
            return Ok(result);
        }

        /// <summary>
        /// Login endpoint
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AuthenticationResponseDto>>> Login([FromBody] LoginRequestDto request)
        {
            var command = new LoginCommand
            {
                Username = request.Username,
                Password = request.Password,
                IpAddress = _currentUserService.IpAddress
            };

            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                SetRefreshTokenCookie(result.Data.RefreshToken, result.Data.RefreshTokenExpiration);
            }
            return Ok(result);
        }

        /// <summary>
        /// Refresh token endpoint
        /// </summary>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AuthenticationResponseDto>>> RefreshToken([FromBody] RefreshTokenRequestDto? request)
        {
            var refreshToken = request?.RefreshToken ?? Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
            {
                return BadRequest(new ApiResponse<AuthenticationResponseDto>
                {
                    IsSuccess = false,
                    Message = "Refresh token is required"
                });
            }

            var command = new RefreshTokenCommand
            {
                RefreshToken = refreshToken,
                IpAddress = _currentUserService.IpAddress
            };

            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                SetRefreshTokenCookie(result.Data.RefreshToken, result.Data.RefreshTokenExpiration);
            }
            return Ok(result);
        }

        /// <summary>
        /// Logout endpoint
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult<ApiResponse>> Logout([FromBody] LogoutRequestDto? request)
        {
            var refreshToken = request?.RefreshToken ?? Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
            {
                // If no token found anywhere, just clear cookie anyway and return success
                Response.Cookies.Delete("refreshToken");
                return Ok(new ApiResponse { IsSuccess = true, Message = "Logout successful" });
            }

            var command = new LogoutCommand
            {
                RefreshToken = refreshToken,
                IpAddress = _currentUserService.IpAddress
            };

            var result = await _mediator.Send(command);
            Response.Cookies.Delete("refreshToken");
            return Ok(result);
        }

        private void SetRefreshTokenCookie(string refreshToken, DateTime expires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // Set to true if using HTTPS
                SameSite = SameSiteMode.None, // Adjust based on cross-domain requirements
                Expires = expires
            };
            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }

        /// <summary>
        /// Get current user info
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<UserInfoDto>>> GetCurrentUser()
        {
            var query = new GetCurrentUserQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Check if user is authenticated (simple health check)
        /// </summary>
        [HttpGet("check")]
        [Authorize]
        public IActionResult Check()
        {
            return Ok(new
            {
                isAuthenticated = _currentUserService.IsAuthenticated,
                userId = _currentUserService.UserId,
                username = _currentUserService.Username,
                roles = _currentUserService.Roles
            });
        }
    }
}