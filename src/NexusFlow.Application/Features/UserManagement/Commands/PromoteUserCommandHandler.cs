using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Domain.Interfaces;

namespace NexusFlow.Application.Features.UserManagement.Commands;

public class PromoteUserCommandHandler : IRequestHandler<PromoteUserCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public PromoteUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(PromoteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new Exception("User not found");
        }

        user.Role = request.NewRole;
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
