using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Infrastructure.Authorization.Requirements;
using NexusFlow.Infrastructure.Persistence;

namespace NexusFlow.Infrastructure.Authorization.Handlers;

/// <summary>
/// Authorization handler to verify user is a member of a room
/// </summary>
public class RoomMemberHandler : AuthorizationHandler<RoomMemberRequirement>
{
    private readonly ApplicationDbContext _context;

    public RoomMemberHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        RoomMemberRequirement requirement)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return;
        }

        // Check if user is a member of the room
        var isMember = await _context.RoomMembers
            .AnyAsync(rm => rm.RoomId == requirement.RoomId && rm.UserId == userId);

        if (isMember)
        {
            context.Succeed(requirement);
        }
    }
}
