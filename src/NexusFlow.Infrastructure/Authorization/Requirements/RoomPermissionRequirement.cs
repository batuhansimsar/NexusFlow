using Microsoft.AspNetCore.Authorization;
using NexusFlow.Domain.Enums;

namespace NexusFlow.Infrastructure.Authorization.Requirements;

/// <summary>
/// Requirement to verify user has specific room-level permissions
/// </summary>
public class RoomPermissionRequirement : IAuthorizationRequirement
{
    public Guid RoomId { get; }
    public RoomPermission RequiredPermission { get; }

    public RoomPermissionRequirement(Guid roomId, RoomPermission requiredPermission)
    {
        RoomId = roomId;
        RequiredPermission = requiredPermission;
    }
}
