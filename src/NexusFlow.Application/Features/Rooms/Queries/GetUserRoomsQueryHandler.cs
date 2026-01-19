using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Application.Common.DTOs;
using NexusFlow.Domain.Interfaces;

namespace NexusFlow.Application.Features.Rooms.Queries;

public class GetUserRoomsQueryHandler : IRequestHandler<GetUserRoomsQuery, List<RoomDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUserRoomsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<RoomDto>> Handle(GetUserRoomsQuery request, CancellationToken cancellationToken)
    {
        var rooms = await _context.Rooms
            .Include(r => r.CreatedBy)
            .Include(r => r.Members)
            .ThenInclude(m => m.User)
            .Include(r => r.Messages.OrderByDescending(m => m.SentAt).Take(1))
            .Where(r => r.Members.Any(m => m.UserId == request.UserId))
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<RoomDto>>(rooms);
    }
}
