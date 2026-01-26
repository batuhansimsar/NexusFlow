using MediatR;

namespace NexusFlow.Application.Features.Rooms.Commands;

public class RemoveRoomMemberCommand : IRequest<Unit>
{
    public Guid RoomId { get; set; }
    public Guid UserIdToRemove { get; set; }
}
