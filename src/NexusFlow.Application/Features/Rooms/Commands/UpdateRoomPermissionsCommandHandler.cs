using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Domain.Interfaces;

namespace NexusFlow.Application.Features.Rooms.Commands;

public class UpdateRoomPermissionsCommandHandler : IRequestHandler<UpdateRoomPermissionsCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateRoomPermissionsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateRoomPermissionsCommand request, CancellationToken cancellationToken)
    {
        var roomMember = await _context.RoomMembers
            .FirstOrDefaultAsync(rm => rm.RoomId == request.RoomId && rm.UserId == request.UserId, cancellationToken);

        if (roomMember == null)
        {
            throw new Exception("Room member not found");
        }

        roomMember.Permissions = request.Permissions;
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
