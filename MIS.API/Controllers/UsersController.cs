using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.API.Attributes;
using MIS.Application.DTOs.Users;
using MIS.Application.Features.Users.Commands;
using MIS.Application.Features.Users.Queries;
using MIS.Common.Models;
using MIS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all users
        /// </summary>
        /// <remarks>
        /// Retrieves a list of all users in the system.
        /// </remarks>
        /// <returns>List of all users</returns>
        /// <response code="200">Successfully retrieved all users</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read users</response>
        [HttpGet]
        [RequirePermission(Permissions.Users.Read)]
        public async Task<ActionResult<ApiResponse<List<UserListItemDto>>>> GetAllUsers()
        {
            var query = new GetAllUsersQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        [RequirePermission(Permissions.Users.Create)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> CreateUser([FromBody] CreateUserRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateUserCommand
            {
                UserName = request.UserName,
                Email = request.Email,
                Password = request.Password,
                Nickname = request.Nickname,
                PhoneNumber = request.PhoneNumber,
                NationalId = request.NationalId,
                Description = request.Description,
                ImagePayload = request.ImagePayload
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetUserById), new { id = result.Data.Id }, result);
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        /// <remarks>
        /// Retrieves detailed information about a specific user including their roles.
        /// </remarks>
        /// <param name="id">The user ID</param>
        /// <returns>User details</returns>
        /// <response code="200">Successfully retrieved the user</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read users</response>
        /// <response code="404">User not found</response>
        [HttpGet("{id}")]
        [RequirePermission(Permissions.Users.Read)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetUserById(int id)
        {
            var query = new GetUserByIdQuery(id);
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get paged users
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of users with advanced filtering, search, and sorting capabilities.
        /// Search: Username, Email, Nickname, Phone Number, National ID
        /// Filter: Active status, User Status, Creation Date, Last Login, Role
        /// Sort: UserName, Email, Nickname, LastLogin, Status, IsActive, CreatedAt
        /// </remarks>
        /// <param name="parameters">User search and pagination parameters</param>
        /// <returns>Paginated list of users</returns>
        /// <response code="200">Successfully retrieved users</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read users</response>
        [HttpGet("paged")]
        [RequirePermission(Permissions.Users.Read)]
        public async Task<ActionResult<ApiResponse<PagedResult<UserListItemDto>>>> GetPagedUsers(
            [FromQuery] MIS.Application.Common.Models.UserParameters parameters)
        {
            var query = new GetPagedUsersQuery(parameters ?? new MIS.Application.Common.Models.UserParameters());
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Update user
        /// </summary>
        /// <remarks>
        /// Updates user information such as username, email, nickname, phone number, and description.
        /// NationalId cannot be updated after creation.
        /// </remarks>
        /// <param name="id">The user ID</param>
        /// <param name="request">The user update request</param>
        /// <returns>The updated user</returns>
        /// <response code="200">User updated successfully</response>
        /// <response code="400">Invalid request or username/email already in use</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to update users</response>
        /// <response code="404">User not found</response>
        [HttpPut("{id}")]
        [RequirePermission(Permissions.Users.Update)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> UpdateUser(int id, [FromBody] UpdateUserRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != request.Id)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "User ID in URL does not match request body"
                });
            }

            var command = new UpdateUserCommand
            {
                Id = request.Id,
                UserName = request.UserName,
                Email = request.Email,
                Nickname = request.Nickname,
                PhoneNumber = request.PhoneNumber,
                Description = request.Description,
                AvatarUrl = request.AvatarUrl,
                ImagePayload = request.ImagePayload
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Deactivate user
        /// </summary>
        /// <remarks>
        /// Deactivates a user account. A deactivated user cannot log in until reactivated.
        /// </remarks>
        /// <param name="id">The user ID</param>
        /// <returns>The deactivated user</returns>
        /// <response code="200">User deactivated successfully</response>
        /// <response code="400">User is already deactivated</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to manage users</response>
        /// <response code="404">User not found</response>
        [HttpPut("{id}/deactivate")]
        [RequirePermission(Permissions.Users.Manage)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> DeactivateUser(int id)
        {
            var command = new DeactivateUserCommand(id);
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete user
        /// </summary>
        /// <remarks>
        /// Permanently deletes a user account from the system. This action cannot be undone.
        /// </remarks>
        /// <param name="id">The user ID</param>
        /// <returns>No content</returns>
        /// <response code="204">User deleted successfully</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to delete users</response>
        /// <response code="404">User not found</response>
        [HttpDelete("{id}")]
        [RequirePermission(Permissions.Users.Delete)]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var command = new DeleteUserCommand(id);
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return NoContent();
        }

        /// <summary>
        /// Change user password
        /// </summary>
        /// <remarks>
        /// Allows a user to change their password by verifying the current password first.
        /// </remarks>
        /// <param name="request">The change password request with user ID and passwords</param>
        /// <returns>Operation result</returns>
        /// <response code="200">Password changed successfully</response>
        /// <response code="400">Invalid current password or other error</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="404">User not found</response>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<ActionResult<ApiResponse>> ChangePassword([FromBody] ChangePasswordRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new ChangePasswordCommand
            {
                UserId = request.UserId,
                CurrentPassword = request.CurrentPassword,
                NewPassword = request.NewPassword
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
