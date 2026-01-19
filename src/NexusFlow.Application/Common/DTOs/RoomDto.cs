using NexusFlow.Domain.Enums;

namespace NexusFlow.Application.Common.DTOs;

public class RoomDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RoomType Type { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public Guid CreatedById { get; set; }
    public UserDto CreatedBy { get; set; } = null!;
    
    public List<UserDto> Members { get; set; } = new();
    public MessageDto? LastMessage { get; set; }
    public int UnreadCount { get; set; }
}
