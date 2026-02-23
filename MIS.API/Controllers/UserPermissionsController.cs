using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.API.Attributes;
using MIS.Application.DTOs.UserPermissions;
using MIS.Application.Features.UserPermissions.Commands;
using MIS.Application.Features.UserPermissions.Queries;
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
    public class UserPermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserPermissionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all user permissions
        /// </summary>
        /// <remarks>
        /// Retrieves all user-permission mappings in the system.
        /// </remarks>
        /// <returns>List of all user permissions</returns>
        /// <response code="200">Successfully retrieved all user permissions</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission</response>
        [HttpGet]
        [RequirePermission(Permissions.Users.Read)]
        public async Task<ActionResult<ApiResponse<List<UserPermissionResponseDto>>>> GetAllUserPermissions()
        {
            var query = new GetAllUserPermissionsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Get user permissions by user ID
        /// </summary>
        /// <remarks>
        /// Retrieves all direct permissions assigned to a specific user (not including permissions from roles).
        /// </remarks>
        /// <param name="userId">The user ID</param>
        /// <returns>User with direct permissions</returns>
        /// <response code="200">Successfully retrieved user permissions</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission</response>
        /// <response code="404">User not found</response>
        [HttpGet("user/{userId}")]
        [RequirePermission(Permissions.Users.Read)]
        public async Task<ActionResult<ApiResponse<UserWithPermissionsDto>>> GetUserPermissions(int userId)
        {
            var query = new GetUserPermissionsQuery(userId);
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Assign permission to user
        /// </summary>
        /// <remarks>
        /// Assigns a direct permission to a user. The permission must not already be assigned to the user.
        /// </remarks>
        /// <param name="request">The assign permission request</param>
        /// <returns>The user-permission mapping</returns>
        /// <response code="200">Permission assigned successfully</response>
        /// <response code="400">Invalid request or permission already assigned</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to assign permissions</response>
        /// <response code="404">User or permission not found</response>
        [HttpPost("assign")]
        [RequirePermission(Permissions.Users.Assign)]
        public async Task<ActionResult<ApiResponse<UserPermissionResponseDto>>> AssignPermissionToUser([FromBody] AssignPermissionToUserRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new AssignPermissionToUserCommand
            {
                UserId = request.UserId,
                PermissionId = request.PermissionId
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
        /// Assign multiple permissions to user
        /// </summary>
        /// <remarks>
        /// Assigns multiple direct permissions to a user. Permissions already assigned will be skipped.
        /// </remarks>
        /// <param name="request">The assign multiple permissions request</param>
        /// <returns>Operation result</returns>
        /// <response code="200">Permissions assigned successfully</response>
        /// <response code="400">Invalid request</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to assign permissions</response>
        /// <response code="404">User not found</response>
        [HttpPost("assign-multiple")]
        [RequirePermission(Permissions.Users.Assign)]
        public async Task<ActionResult<ApiResponse>> AssignMultiplePermissionsToUser([FromBody] AssignMultiplePermissionsToUserRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new AssignMultiplePermissionsToUserCommand
            {
                UserId = request.UserId,
                PermissionIds = request.PermissionIds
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
        /// Remove permission from user
        /// </summary>
        /// <remarks>
        /// Removes a direct permission from a user.
        /// </remarks>
        /// <param name="userId">The user ID</param>
        /// <param name="permissionId">The permission ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Permission removed successfully</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to remove permissions</response>
        /// <response code="404">User permission mapping not found</response>
        [HttpDelete("remove/{userId}/{permissionId}")]
        [RequirePermission(Permissions.Users.Manage)]
        public async Task<ActionResult> RemovePermissionFromUser(int userId, int permissionId)
        {
            var command = new RemovePermissionFromUserCommand
            {
                UserId = userId,
                PermissionId = permissionId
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

            return NoContent();
        }
    }
}
