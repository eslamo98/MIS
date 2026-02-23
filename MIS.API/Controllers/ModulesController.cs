using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.API.Attributes;
using MIS.Application.DTOs.Modules;
using MIS.Application.Features.Modules.Commands;
using MIS.Application.Features.Modules.Queries;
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
    public class ModulesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ModulesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all modules
        /// </summary>
        /// <remarks>
        /// Retrieves a list of all modules in the system.
        /// </remarks>
        /// <returns>List of all modules</returns>
        /// <response code="200">Successfully retrieved all modules</response>
        /// <response code="401">User is not authenticated</response>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ModuleListItemDto>>>> GetAllModules()
        {
            var query = new GetAllModulesQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Get module by ID
        /// </summary>
        /// <remarks>
        /// Retrieves detailed information about a specific module.
        /// </remarks>
        /// <param name="id">The module ID</param>
        /// <returns>Module details</returns>
        /// <response code="200">Successfully retrieved the module</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="404">Module not found</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<ModuleResponseDto>>> GetModuleById(int id)
        {
            var query = new GetModuleByIdQuery(id);
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get paged modules
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of modules with optional search and sorting.
        /// </remarks>
        /// <param name="pageIndex">Page number (1-based, default: 1)</param>
        /// <param name="pageSize">Number of items per page (default: 10, max: 100)</param>
        /// <param name="searchTerm">Search by module name or display name</param>
        /// <param name="sortBy">Sort field: OrderIndex, Name, DisplayName (default: OrderIndex)</param>
        /// <returns>Paginated list of modules</returns>
        /// <response code="200">Successfully retrieved modules</response>
        /// <response code="401">User is not authenticated</response>
        [HttpGet("paged")]
        public async Task<ActionResult<ApiResponse<PagedResult<ModuleListItemDto>>>> GetPagedModules(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
            [FromQuery] string sortBy = "OrderIndex")
        {
            var query = new GetPagedModulesQuery
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                SortBy = sortBy
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Create a new module
        /// </summary>
        /// <remarks>
        /// Creates a new module with the specified details. Module names must be unique.
        /// </remarks>
        /// <param name="request">The module creation request</param>
        /// <returns>The created module</returns>
        /// <response code="201">Module created successfully</response>
        /// <response code="400">Invalid request or module already exists</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to create modules</response>
        [HttpPost]
        [RequirePermission(Permissions.RolesModule.Create)]
        public async Task<ActionResult<ApiResponse<ModuleResponseDto>>> CreateModule([FromBody] CreateModuleRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateModuleCommand
            {
                Name = request.Name,
                DisplayName = request.DisplayName,
                Description = request.Description,
                OrderIndex = request.OrderIndex,
                InitializePermissions = request.InitializePermissions
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetModuleById), new { id = result.Data.Id }, result);
        }

        /// <summary>
        /// Initialize permissions for a module
        /// </summary>
        /// <remarks>
        /// Creates default permissions (READ, CREATE, UPDATE, DELETE) for the specified module based on system action types.
        /// </remarks>
        /// <param name="id">The module ID</param>
        /// <returns>Result of the initialization</returns>
        /// <response code="200">Permissions initialized successfully</response>
        /// <response code="400">Invalid request</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to create permissions</response>
        /// <response code="404">Module not found</response>
        [HttpPost("{id}/initialize-permissions")]
        [RequirePermission(Permissions.RolesModule.Create)]
        public async Task<ActionResult<ApiResponse>> InitializePermissions(int id)
        {
            var command = new InitializeModulePermissionsCommand(id);
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Update an existing module
        /// </summary>
        /// <remarks>
        /// Updates the details of an existing module. Module names must be unique.
        /// </remarks>
        /// <param name="id">The module ID</param>
        /// <param name="request">The module update request</param>
        /// <returns>The updated module</returns>
        /// <response code="200">Module updated successfully</response>
        /// <response code="400">Invalid request or module already exists</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to update modules</response>
        /// <response code="404">Module not found</response>
        [HttpPut("{id}")]
        [RequirePermission(Permissions.RolesModule.Update)]
        public async Task<ActionResult<ApiResponse<ModuleResponseDto>>> UpdateModule(int id, [FromBody] UpdateModuleRequestDto request)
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
                    Message = "Module ID in URL does not match request body"
                });
            }

            var command = new UpdateModuleCommand
            {
                Id = request.Id,
                Name = request.Name,
                DisplayName = request.DisplayName,
                Description = request.Description,
                OrderIndex = request.OrderIndex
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
        /// Delete a module
        /// </summary>
        /// <remarks>
        /// Deletes a module from the system. The module must not have any permissions assigned.
        /// </remarks>
        /// <param name="id">The module ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Module deleted successfully</response>
        /// <response code="400">Module has permissions assigned</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to delete modules</response>
        /// <response code="404">Module not found</response>
        [HttpDelete("{id}")]
        [RequirePermission(Permissions.RolesModule.Delete)]
        public async Task<ActionResult> DeleteModule(int id)
        {
            var command = new DeleteModuleCommand(id);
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
