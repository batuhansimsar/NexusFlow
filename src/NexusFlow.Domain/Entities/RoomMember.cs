using NexusFlow.Domain.Common;

namespace NexusFlow.Domain.Entities;

public class RoomMember : BaseEntity
{
    public Guid RoomId { get; set; }
    public Guid UserId { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsAdmin { get; set; }
    
    // Navigation properties
    public Room Room { get; set; } = null!;
    public User User { get; set; } = null!;
}
