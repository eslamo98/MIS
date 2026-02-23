using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.API.Attributes;
using MIS.Application.DTOs.Permissions;
using MIS.Application.Features.Permissions.Commands;
using MIS.Application.Features.Permissions.Queries;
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
    public class PermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PermissionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all permissions
        /// </summary>
        /// <remarks>
        /// Retrieves a list of all permissions in the system, optionally filtered by module.
        /// </remarks>
        /// <param name="module">Optional module filter</param>
        /// <returns>List of all permissions</returns>
        /// <response code="200">Successfully retrieved all permissions</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read permissions</response>
        [HttpGet]
        [RequirePermission(Permissions.RolesModule.Read)]
        public async Task<ActionResult<ApiResponse<List<PermissionListItemDto>>>> GetAllPermissions([FromQuery] string module = null)
        {
            var query = new GetAllPermissionsQuery { Module = module };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Get permission by ID
        /// </summary>
        /// <remarks>
        /// Retrieves detailed information about a specific permission.
        /// </remarks>
        /// <param name="id">The permission ID</param>
        /// <returns>Permission details</returns>
        /// <response code="200">Successfully retrieved the permission</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read permissions</response>
        /// <response code="404">Permission not found</response>
        [HttpGet("{id}")]
        [RequirePermission(Permissions.RolesModule.Read)]
        public async Task<ActionResult<ApiResponse<PermissionResponseDto>>> GetPermissionById(int id)
        {
            var query = new GetPermissionByIdQuery(id);
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get paged permissions
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of permissions with advanced filtering, search, and sorting capabilities.
        /// Search: Name, Code
        /// Filter: Module, Code Pattern, Role/User assignment counts
        /// Sort: Code, Name, Module, RoleCount, UserCount
        /// </remarks>
        /// <param name="parameters">Permission search and pagination parameters</param>
        /// <returns>Paginated list of permissions</returns>
        /// <response code="200">Successfully retrieved permissions</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to read permissions</response>
        [HttpGet("paged")]
        [RequirePermission(Permissions.RolesModule.Read)]
        public async Task<ActionResult<ApiResponse<PagedResult<PermissionListItemDto>>>> GetPagedPermissions(
            [FromQuery] MIS.Application.Common.Models.PermissionParameters parameters)
        {
            var query = new GetPagedPermissionsQuery(parameters ?? new MIS.Application.Common.Models.PermissionParameters());
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Create a new permission
        /// </summary>
        /// <remarks>
        /// Creates a new permission with the specified details. Permission codes must be unique.
        /// </remarks>
        /// <param name="request">The permission creation request</param>
        /// <returns>The created permission</returns>
        /// <response code="201">Permission created successfully</response>
        /// <response code="400">Invalid request or permission already exists</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to create permissions</response>
        [HttpPost]
        [RequirePermission(Permissions.RolesModule.Create)]
        public async Task<ActionResult<ApiResponse<PermissionResponseDto>>> CreatePermission([FromBody] CreatePermissionRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreatePermissionCommand
            {
                Name = request.Name,
                Code = request.Code,
                ModuleId = request.ModuleId,
                ActionTypeId = request.ActionTypeId
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetPermissionById), new { id = result.Data.Id }, result);
        }

        /// <summary>
        /// Update an existing permission
        /// </summary>
        /// <remarks>
        /// Updates the details of an existing permission. Permission codes must be unique.
        /// </remarks>
        /// <param name="id">The permission ID</param>
        /// <param name="request">The permission update request</param>
        /// <returns>The updated permission</returns>
        /// <response code="200">Permission updated successfully</response>
        /// <response code="400">Invalid request or permission already exists</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to update permissions</response>
        /// <response code="404">Permission not found</response>
        [HttpPut("{id}")]
        [RequirePermission(Permissions.RolesModule.Update)]
        public async Task<ActionResult<ApiResponse<PermissionResponseDto>>> UpdatePermission(int id, [FromBody] UpdatePermissionRequestDto request)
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
                    Message = "Permission ID in URL does not match request body"
                });
            }

            var command = new UpdatePermissionCommand
            {
                Id = request.Id,
                Name = request.Name,
                Code = request.Code,
                ModuleId = request.ModuleId,
                ActionTypeId = request.ActionTypeId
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
        /// Delete a permission
        /// </summary>
        /// <remarks>
        /// Deletes a permission from the system. The permission must not be assigned to any roles or users.
        /// </remarks>
        /// <param name="id">The permission ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Permission deleted successfully</response>
        /// <response code="400">Permission is assigned to roles or users</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to delete permissions</response>
        /// <response code="404">Permission not found</response>
        [HttpDelete("{id}")]
        [RequirePermission(Permissions.RolesModule.Delete)]
        public async Task<ActionResult> DeletePermission(int id)
        {
            var command = new DeletePermissionCommand(id);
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
