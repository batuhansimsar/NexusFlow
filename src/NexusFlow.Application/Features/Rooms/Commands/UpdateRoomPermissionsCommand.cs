using MediatR;
using NexusFlow.Domain.Enums;

namespace NexusFlow.Application.Features.Rooms.Commands;

public class UpdateRoomPermissionsCommand : IRequest<Unit>
{
    public Guid RoomId { get; set; }
    public Guid UserId { get; set; }
    public RoomPermission Permissions { get; set; }
}
