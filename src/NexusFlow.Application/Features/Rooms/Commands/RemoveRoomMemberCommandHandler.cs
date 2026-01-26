using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Domain.Interfaces;

namespace NexusFlow.Application.Features.Rooms.Commands;

public class RemoveRoomMemberCommandHandler : IRequestHandler<RemoveRoomMemberCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public RemoveRoomMemberCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(RemoveRoomMemberCommand request, CancellationToken cancellationToken)
    {
        var roomMember = await _context.RoomMembers
            .FirstOrDefaultAsync(rm => rm.RoomId == request.RoomId && rm.UserId == request.UserIdToRemove, cancellationToken);

        if (roomMember == null)
        {
            throw new Exception("Room member not found");
        }

        _context.RoomMembers.Remove(roomMember);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
