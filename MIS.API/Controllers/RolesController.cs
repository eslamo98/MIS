using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.API.Attributes;
using MIS.Application.Common.Models;
using MIS.Application.DTOs.Roles;
using MIS.Application.Features.Roles.Commands;
using MIS.Application.Features.Roles.Queries;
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
    public class RolesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RolesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all roles
        /// </summary>
        /// <remarks>
        /// Retrieves a list of all roles in the system with their permission and user counts.
        /// </remarks>
        /// <returns>List of all roles</returns>
        /// <response code="200">Successfully retrieved all roles</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read roles</response>
        [HttpGet]
        [RequirePermission(Permissions.RolesModule.Read)]
        public async Task<ActionResult<ApiResponse<List<RoleListItemDto>>>> GetAllRoles()
        {
            var query = new GetAllRolesQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Get role by ID
        /// </summary>
        /// <remarks>
        /// Retrieves detailed information about a specific role including its permissions.
        /// </remarks>
        /// <param name="id">The role ID</param>
        /// <returns>Role details</returns>
        /// <response code="200">Successfully retrieved the role</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read roles</response>
        /// <response code="404">Role not found</response>
        [HttpGet("{id}")]
        [RequirePermission(Permissions.RolesModule.Read)]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> GetRoleById(int id)
        {
            var query = new GetRoleByIdQuery(id);
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get paged roles
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of roles with advanced filtering, search, and sorting capabilities.
        /// Search: Role name
        /// Filter: Permission count, User count, Specific permission codes
        /// Sort: Name, PermissionCount, UserCount
        /// </remarks>
        /// <param name="parameters">Role search and pagination parameters</param>
        /// <returns>Paginated list of roles</returns>
        /// <response code="200">Successfully retrieved roles</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read roles</response>
        [HttpGet("paged")]
        [RequirePermission(Permissions.RolesModule.Read)]
        public async Task<ActionResult<ApiResponse<PagedResult<RoleListItemDto>>>> GetPagedRoles(
            [FromQuery] RoleParameters parameters)
        {
            var query = new GetPagedRolesQuery(parameters ?? new RoleParameters());
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Create a new role
        /// </summary>
        /// <remarks>
        /// Creates a new role with the specified name. Role names must be unique.
        /// </remarks>
        /// <param name="request">The role creation request</param>
        /// <returns>The created role</returns>
        /// <response code="201">Role created successfully</response>
        /// <response code="400">Invalid request or role already exists</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to create roles</response>
        [HttpPost]
        [RequirePermission(Permissions.RolesModule.Create)]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> CreateRole([FromBody] CreateRoleRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateRoleCommand
            {
                Name = request.Name
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetRoleById), new { id = result.Data.Id }, result);
        }

        /// <summary>
        /// Update an existing role
        /// </summary>
        /// <remarks>
        /// Updates the name of an existing role. Role names must be unique.
        /// </remarks>
        /// <param name="id">The role ID</param>
        /// <param name="request">The role update request</param>
        /// <returns>The updated role</returns>
        /// <response code="200">Role updated successfully</response>
        /// <response code="400">Invalid request or role already exists</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to update roles</response>
        /// <response code="404">Role not found</response>
        [HttpPut("{id}")]
        [RequirePermission(Permissions.RolesModule.Update)]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> UpdateRole(int id, [FromBody] UpdateRoleRequestDto request)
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
                    Message = "Role ID in URL does not match request body"
                });
            }

            var command = new UpdateRoleCommand
            {
                Id = request.Id,
                Name = request.Name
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
        /// Delete a role
        /// </summary>
        /// <remarks>
        /// Deletes a role from the system. The role must not be assigned to any users.
        /// </remarks>
        /// <param name="id">The role ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Role deleted successfully</response>
        /// <response code="400">Role is assigned to users or invalid request</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to delete roles</response>
        /// <response code="404">Role not found</response>
        [HttpDelete("{id}")]
        [RequirePermission(Permissions.RolesModule.Delete)]
        public async Task<ActionResult> DeleteRole(int id)
        {
            var command = new DeleteRoleCommand(id);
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
