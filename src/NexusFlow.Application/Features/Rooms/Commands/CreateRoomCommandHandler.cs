using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Application.Common.DTOs;
using NexusFlow.Domain.Entities;
using NexusFlow.Domain.Interfaces;

namespace NexusFlow.Application.Features.Rooms.Commands;

public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, RoomDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateRoomCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<RoomDto> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        // Create room
        var room = new Room
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Type = request.Type,
            CreatedById = request.CreatedById,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Rooms.AddAsync(room, cancellationToken);

        // Add creator as admin member with all permissions
        var creatorMember = new RoomMember
        {
            Id = Guid.NewGuid(),
            RoomId = room.Id,
            UserId = request.CreatedById,
            JoinedAt = DateTime.UtcNow,
            IsAdmin = true,
            Permissions = Domain.Enums.RoomPermission.All
        };

        await _context.RoomMembers.AddAsync(creatorMember, cancellationToken);

        // Add other members
        foreach (var memberId in request.MemberIds)
        {
            if (memberId != request.CreatedById) // Skip creator, already added
            {
                var member = new RoomMember
                {
                    Id = Guid.NewGuid(),
                    RoomId = room.Id,
                    UserId = memberId,
                    JoinedAt = DateTime.UtcNow,
                    IsAdmin = false,
                    Permissions = Domain.Enums.RoomPermission.SendMessages
                };

                await _context.RoomMembers.AddAsync(member, cancellationToken);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Load room with members for response
        var createdRoom = await _context.Rooms
            .Include(r => r.CreatedBy)
            .Include(r => r.Members)
            .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(r => r.Id == room.Id, cancellationToken);

        return _mapper.Map<RoomDto>(createdRoom);
    }
}
