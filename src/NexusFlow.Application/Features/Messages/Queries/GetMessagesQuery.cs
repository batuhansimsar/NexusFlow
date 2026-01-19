using MediatR;
using NexusFlow.Application.Common.DTOs;
using NexusFlow.Application.Common.Models;

namespace NexusFlow.Application.Features.Messages.Queries;

public class GetMessagesQuery : IRequest<PaginatedList<MessageDto>>
{
    public Guid RoomId { get; set; }
    public DateTime? Before { get; set; }  // Cursor for pagination
    public int PageSize { get; set; } = 50;
    public Guid CurrentUserId { get; set; }  // For read receipts
}
