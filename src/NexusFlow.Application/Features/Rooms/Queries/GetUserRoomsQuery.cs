using MediatR;
using NexusFlow.Application.Common.DTOs;

namespace NexusFlow.Application.Features.Rooms.Queries;

public class GetUserRoomsQuery : IRequest<List<RoomDto>>
{
    public Guid UserId { get; set; }
}
