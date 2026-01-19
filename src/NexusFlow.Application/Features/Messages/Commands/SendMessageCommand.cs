using MediatR;
using NexusFlow.Application.Common.DTOs;
using NexusFlow.Domain.Enums;

namespace NexusFlow.Application.Features.Messages.Commands;

public class SendMessageCommand : IRequest<MessageDto>
{
    public Guid RoomId { get; set; }
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; } = MessageType.Text;
    public Guid? ReplyToId { get; set; }
    
    // File data (will be populated from controller)
    public byte[]? FileData { get; set; }
    public string? FileName { get; set; }
    public string? MimeType { get; set; }
    
    // Current user ID (set from authenticated context)
    public Guid SenderId { get; set; }
}
