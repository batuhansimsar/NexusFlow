using NexusFlow.Domain.Common;
using NexusFlow.Domain.Enums;

namespace NexusFlow.Domain.Entities;

public class RoomMember : BaseEntity
{
    public Guid RoomId { get; set; }
    public Guid UserId { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsAdmin { get; set; }
    
    /// <summary>
    /// Room-level permissions for this member
    /// </summary>
    public RoomPermission Permissions { get; set; } = RoomPermission.SendMessages;
    
    // Navigation properties
    public Room Room { get; set; } = null!;
    public User User { get; set; } = null!;
}
