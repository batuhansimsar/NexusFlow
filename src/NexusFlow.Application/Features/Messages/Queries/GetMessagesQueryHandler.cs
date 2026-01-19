using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Application.Common.DTOs;
using NexusFlow.Application.Common.Models;
using NexusFlow.Domain.Interfaces;

namespace NexusFlow.Application.Features.Messages.Queries;

public class GetMessagesQueryHandler : IRequestHandler<GetMessagesQuery, PaginatedList<MessageDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMessagesQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<MessageDto>> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.ReadReceipts)
            .Where(m => m.RoomId == request.RoomId);

        // Cursor-based pagination
        if (request.Before.HasValue)
        {
            query = query.Where(m => m.SentAt < request.Before.Value);
        }

        query = query.OrderByDescending(m => m.SentAt)
                    .Take(request.PageSize);

        var messages = await query.ToListAsync(cancellationToken);
        var totalCount = await _context.Messages
            .CountAsync(m => m.RoomId == request.RoomId, cancellationToken);

        var messageDtos = _mapper.Map<List<MessageDto>>(messages);

        // Set IsReadByCurrentUser for each message
        foreach (var dto in messageDtos)
        {
            dto.IsReadByCurrentUser = messages
                .First(m => m.Id == dto.Id)
                .ReadReceipts
                .Any(rr => rr.UserId == request.CurrentUserId);
        }

        // Reverse to show oldest first
        messageDtos.Reverse();

        return new PaginatedList<MessageDto>(messageDtos, totalCount, 1, request.PageSize);
    }
}
