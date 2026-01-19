using MediatR;
using NexusFlow.Application.Common.DTOs;
using NexusFlow.Domain.Enums;

namespace NexusFlow.Application.Features.Rooms.Commands;

public class CreateRoomCommand : IRequest<RoomDto>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RoomType Type { get; set; }
    public List<Guid> MemberIds { get; set; } = new();
    public Guid CreatedById { get; set; }  // From authenticated context
}
