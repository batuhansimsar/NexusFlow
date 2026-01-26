using MediatR;
using NexusFlow.Domain.Enums;

namespace NexusFlow.Application.Features.UserManagement.Commands;

public class PromoteUserCommand : IRequest<Unit>
{
    public Guid UserId { get; set; }
    public UserRole NewRole { get; set; }
}
