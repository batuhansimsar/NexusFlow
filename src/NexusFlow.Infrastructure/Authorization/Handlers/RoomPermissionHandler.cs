using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Domain.Enums;
using NexusFlow.Infrastructure.Authorization.Requirements;
using NexusFlow.Infrastructure.Persistence;

namespace NexusFlow.Infrastructure.Authorization.Handlers;

/// <summary>
/// Authorization handler to verify user has required room-level permissions
/// </summary>
public class RoomPermissionHandler : AuthorizationHandler<RoomPermissionRequirement>
{
    private readonly ApplicationDbContext _context;

    public RoomPermissionHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        RoomPermissionRequirement requirement)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return;
        }

        // Get user's room membership
        var roomMember = await _context.RoomMembers
            .FirstOrDefaultAsync(rm => rm.RoomId == requirement.RoomId && rm.UserId == userId);

        if (roomMember == null)
        {
            return; // User is not a member
        }

        // Check if user has the required permission
        if (roomMember.Permissions.HasFlag(requirement.RequiredPermission))
        {
            context.Succeed(requirement);
        }
        // Also check if user is room admin (has all permissions)
        else if (roomMember.IsAdmin || roomMember.Permissions.HasFlag(RoomPermission.All))
        {
            context.Succeed(requirement);
        }
    }
}
