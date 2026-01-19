using NexusFlow.Domain.Common;
using NexusFlow.Domain.Enums;

namespace NexusFlow.Domain.Entities;

public class Room : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RoomType Type { get; set; }
    public Guid CreatedById { get; set; }
    public string? ImageUrl { get; set; }
    
    // Navigation properties
    public User CreatedBy { get; set; } = null!;
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<RoomMember> Members { get; set; } = new List<RoomMember>();
}
