using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.API.Attributes;
using MIS.Application.DTOs.ActionTypes;
using MIS.Application.Features.ActionTypes.Commands;
using MIS.Application.Features.ActionTypes.Queries;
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
    public class ActionTypesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ActionTypesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all action types
        /// </summary>
        /// <remarks>
        /// Retrieves a list of all action types in the system.
        /// </remarks>
        /// <returns>List of all action types</returns>
        /// <response code="200">Successfully retrieved all action types</response>
        /// <response code="401">User is not authenticated</response>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ActionTypeListItemDto>>>> GetAllActionTypes()
        {
            var query = new GetAllActionTypesQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Get action type by ID
        /// </summary>
        /// <remarks>
        /// Retrieves detailed information about a specific action type.
        /// </remarks>
        /// <param name="id">The action type ID</param>
        /// <returns>Action type details</returns>
        /// <response code="200">Successfully retrieved the action type</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="404">Action type not found</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<ActionTypeResponseDto>>> GetActionTypeById(int id)
        {
            var query = new GetActionTypeByIdQuery(id);
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get paged action types
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of action types with optional search and sorting.
        /// </remarks>
        /// <param name="pageIndex">Page number (1-based, default: 1)</param>
        /// <param name="pageSize">Number of items per page (default: 10, max: 100)</param>
        /// <param name="searchTerm">Search by action type name or display name</param>
        /// <param name="sortBy">Sort field: OrderIndex, Name, DisplayName (default: OrderIndex)</param>
        /// <returns>Paginated list of action types</returns>
        /// <response code="200">Successfully retrieved action types</response>
        /// <response code="401">User is not authenticated</response>
        [HttpGet("paged")]
        public async Task<ActionResult<ApiResponse<PagedResult<ActionTypeListItemDto>>>> GetPagedActionTypes(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
            [FromQuery] string sortBy = "OrderIndex")
        {
            var query = new GetPagedActionTypesQuery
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
        /// Create a new action type
        /// </summary>
        /// <remarks>
        /// Creates a new action type with the specified details. Action type names must be unique.
        /// </remarks>
        /// <param name="request">The action type creation request</param>
        /// <returns>The created action type</returns>
        /// <response code="201">Action type created successfully</response>
        /// <response code="400">Invalid request or action type already exists</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to create action types</response>
        [HttpPost]
        [RequirePermission(Permissions.RolesModule.Create)]
        public async Task<ActionResult<ApiResponse<ActionTypeResponseDto>>> CreateActionType([FromBody] CreateActionTypeRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateActionTypeCommand
            {
                Name = request.Name,
                DisplayName = request.DisplayName,
                Description = request.Description,
                OrderIndex = request.OrderIndex
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetActionTypeById), new { id = result.Data.Id }, result);
        }

        /// <summary>
        /// Update an existing action type
        /// </summary>
        /// <remarks>
        /// Updates the details of an existing action type. Action type names must be unique.
        /// </remarks>
        /// <param name="id">The action type ID</param>
        /// <param name="request">The action type update request</param>
        /// <returns>The updated action type</returns>
        /// <response code="200">Action type updated successfully</response>
        /// <response code="400">Invalid request or action type already exists</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to update action types</response>
        /// <response code="404">Action type not found</response>
        [HttpPut("{id}")]
        [RequirePermission(Permissions.RolesModule.Update)]
        public async Task<ActionResult<ApiResponse<ActionTypeResponseDto>>> UpdateActionType(int id, [FromBody] UpdateActionTypeRequestDto request)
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
                    Message = "Action Type ID in URL does not match request body"
                });
            }

            var command = new UpdateActionTypeCommand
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
        /// Delete an action type
        /// </summary>
        /// <remarks>
        /// Deletes an action type from the system. The action type must not have any permissions assigned.
        /// </remarks>
        /// <param name="id">The action type ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Action type deleted successfully</response>
        /// <response code="400">Action type has permissions assigned</response>
        /// <response code="401">User is not authenticated</response>
        /// <response code="403">User does not have permission to delete action types</response>
        /// <response code="404">Action type not found</response>
        [HttpDelete("{id}")]
        [RequirePermission(Permissions.RolesModule.Delete)]
        public async Task<ActionResult> DeleteActionType(int id)
        {
            var command = new DeleteActionTypeCommand(id);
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
