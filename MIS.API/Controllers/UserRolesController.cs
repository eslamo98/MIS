using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS.API.Attributes;
using MIS.Application.DTOs.UserRoles;
using MIS.Application.Features.UserRoles.Commands;
using MIS.Application.Features.UserRoles.Queries;
using MIS.Common.Models;
using MIS.Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserRolesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserRolesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("user/{userId}")]
        [RequirePermission(Permissions.Users.Read)]
        public async Task<ActionResult<ApiResponse<UserWithRolesDto>>> GetUserRoles(int userId)
        {
            var result = await _mediator.Send(new GetUserRolesQuery(userId));
            if (!result.IsSuccess) return NotFound(result);
            return Ok(result);
        }

        [HttpPost("assign")]
        [RequirePermission(Permissions.Users.Assign)]
        public async Task<ActionResult<ApiResponse<UserRoleResponseDto>>> AssignRoleToUser([FromBody] AssignRoleToUserRequestDto request)
        {
            var result = await _mediator.Send(new AssignRoleToUserCommand { UserId = request.UserId, RoleId = request.RoleId });
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("assign-multiple")]
        [RequirePermission(Permissions.Users.Assign)]
        public async Task<ActionResult<ApiResponse>> AssignMultipleRolesToUser([FromBody] AssignMultipleRolesToUserRequestDto request)
        {
            var result = await _mediator.Send(new AssignMultipleRolesToUserCommand { UserId = request.UserId, RoleIds = request.RoleIds });
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("remove/{userId}/{roleId}")]
        [RequirePermission(Permissions.Users.Manage)]
        public async Task<ActionResult<ApiResponse>> RemoveRoleFromUser(int userId, int roleId)
        {
            var result = await _mediator.Send(new RemoveRoleFromUserCommand { UserId = userId, RoleId = roleId });
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }
    }
}
