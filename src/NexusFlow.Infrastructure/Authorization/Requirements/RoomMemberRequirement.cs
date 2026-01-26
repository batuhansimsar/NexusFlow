using Microsoft.AspNetCore.Authorization;

namespace NexusFlow.Infrastructure.Authorization.Requirements;

/// <summary>
/// Requirement to verify user is a member of a specific room
/// </summary>
public class RoomMemberRequirement : IAuthorizationRequirement
{
    public Guid RoomId { get; }

    public RoomMemberRequirement(Guid roomId)
    {
        RoomId = roomId;
    }
}
