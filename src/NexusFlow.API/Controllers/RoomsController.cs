using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusFlow.Application.Features.Rooms.Commands;
using NexusFlow.Application.Features.Rooms.Queries;

namespace NexusFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserRooms()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var query = new GetUserRoomsQuery { UserId = userId };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        command.CreatedById = userId;
        
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Update room member permissions (requires ManageMembers permission)
    /// </summary>
    [HttpPost("{roomId}/members/{userId}/permissions")]
    public async Task<IActionResult> UpdateRoomPermissions(
        Guid roomId, 
        Guid userId, 
        [FromBody] UpdateRoomPermissionsRequest request)
    {
        try
        {
            var command = new UpdateRoomPermissionsCommand
            {
                RoomId = roomId,
                UserId = userId,
                Permissions = request.Permissions
            };

            await _mediator.Send(command);
            return Ok(new { message = "Permissions updated successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Remove a member from the room (requires ManageMembers permission)
    /// </summary>
    [HttpDelete("{roomId}/members/{userId}")]
    public async Task<IActionResult> RemoveRoomMember(Guid roomId, Guid userId)
    {
        try
        {
            var command = new RemoveRoomMemberCommand
            {
                RoomId = roomId,
                UserIdToRemove = userId
            };

            await _mediator.Send(command);
            return Ok(new { message = "Member removed successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class UpdateRoomPermissionsRequest
{
    public Domain.Enums.RoomPermission Permissions { get; set; }
}
