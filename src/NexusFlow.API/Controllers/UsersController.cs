using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusFlow.Application.Features.UserManagement.Commands;
using NexusFlow.Domain.Enums;

namespace NexusFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "RequireAdminRole")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Promote or demote a user's role (Admin only)
    /// </summary>
    [HttpPost("{userId}/promote")]
    public async Task<IActionResult> PromoteUser(Guid userId, [FromBody] PromoteUserRequest request)
    {
        try
        {
            var command = new PromoteUserCommand
            {
                UserId = userId,
                NewRole = request.NewRole
            };

            await _mediator.Send(command);
            return Ok(new { message = $"User promoted to {request.NewRole}" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class PromoteUserRequest
{
    public UserRole NewRole { get; set; }
}
