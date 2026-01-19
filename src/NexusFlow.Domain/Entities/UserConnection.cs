using NexusFlow.Domain.Common;

namespace NexusFlow.Domain.Entities;

public class UserConnection : BaseEntity
{
    public Guid UserId { get; set; }
    public string ConnectionId { get; set; } = string.Empty;
    public DateTime ConnectedAt { get; set; }
    public DateTime? DisconnectedAt { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public User User { get; set; } = null!;
}
