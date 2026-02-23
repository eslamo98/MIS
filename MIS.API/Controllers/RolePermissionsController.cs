using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.API.Attributes;
using MIS.Application.DTOs.RolePermissions;
using MIS.Application.Features.RolePermissions.Commands;
using MIS.Application.Features.RolePermissions.Queries;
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
    public class RolePermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RolePermissionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all role permissions
        /// </summary>
        /// <remarks>
        /// Retrieves all role-permission mappings in the system.
        /// </remarks>
        /// <returns>List of all role permissions</returns>
        /// <response code="200">Successfully retrieved all role permissions</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission</response>
        [HttpGet]
        [RequirePermission(Permissions.RolesModule.Read)]
        public async Task<ActionResult<ApiResponse<List<RolePermissionResponseDto>>>> GetAllRolePermissions()
        {
            var query = new GetAllRolePermissionsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Get role permissions by role ID
        /// </summary>
        /// <remarks>
        /// Retrieves all permissions assigned to a specific role.
        /// </remarks>
        /// <param name="roleId">The role ID</param>
        /// <returns>Role with its permissions</returns>
        /// <response code="200">Successfully retrieved role permissions</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission</response>
        /// <response code="404">Role not found</response>
        [HttpGet("role/{roleId}")]
        [RequirePermission(Permissions.RolesModule.Read)]
        public async Task<ActionResult<ApiResponse<RoleWithPermissionsDto>>> GetRolePermissions(int roleId)
        {
            var query = new GetRolePermissionsQuery(roleId);
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Assign permission to role
        /// </summary>
        /// <remarks>
        /// Assigns a permission to a role. The permission must not already be assigned to the role.
        /// </remarks>
        /// <param name="request">The assign permission request</param>
        /// <returns>The role-permission mapping</returns>
        /// <response code="200">Permission assigned successfully</response>
        /// <response code="400">Invalid request or permission already assigned</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to assign permissions</response>
        /// <response code="404">Role or permission not found</response>
        [HttpPost("assign")]
        [RequirePermission(Permissions.RolesModule.Assign)]
        public async Task<ActionResult<ApiResponse<RolePermissionResponseDto>>> AssignPermissionToRole([FromBody] AssignPermissionToRoleRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new AssignPermissionToRoleCommand
            {
                RoleId = request.RoleId,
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
        /// Assign multiple permissions to role
        /// </summary>
        /// <remarks>
        /// Assigns multiple permissions to a role. Permissions already assigned will be skipped.
        /// </remarks>
        /// <param name="request">The assign multiple permissions request</param>
        /// <returns>Operation result</returns>
        /// <response code="200">Permissions assigned successfully</response>
        /// <response code="400">Invalid request</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to assign permissions</response>
        /// <response code="404">Role not found</response>
        [HttpPost("assign-multiple")]
        [RequirePermission(Permissions.RolesModule.Assign)]
        public async Task<ActionResult<ApiResponse>> AssignMultiplePermissionsToRole([FromBody] AssignMultiplePermissionsToRoleRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new AssignMultiplePermissionsToRoleCommand
            {
                RoleId = request.RoleId,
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
        /// Remove permission from role
        /// </summary>
        /// <remarks>
        /// Removes a permission from a role.
        /// </remarks>
        /// <param name="roleId">The role ID</param>
        /// <param name="permissionId">The permission ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Permission removed successfully</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to remove permissions</response>
        /// <response code="404">Role permission mapping not found</response>
        [HttpDelete("remove/{roleId}/{permissionId}")]
        [RequirePermission(Permissions.RolesModule.Manage)]
        public async Task<ActionResult> RemovePermissionFromRole(int roleId, int permissionId)
        {
            var command = new RemovePermissionFromRoleCommand
            {
                RoleId = roleId,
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
