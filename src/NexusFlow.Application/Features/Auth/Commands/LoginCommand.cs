using MediatR;
using NexusFlow.Application.Common.DTOs;

namespace NexusFlow.Application.Features.Auth.Commands;

public class LoginCommand : IRequest<AuthResponseDto>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
