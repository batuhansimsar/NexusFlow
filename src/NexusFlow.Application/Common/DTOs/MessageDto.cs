using NexusFlow.Domain.Enums;

namespace NexusFlow.Application.Common.DTOs;

public class MessageDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; }
    public DateTime SentAt { get; set; }
    public bool IsEdited { get; set; }
    public DateTime? EditedAt { get; set; }
    
    public Guid SenderId { get; set; }
    public UserDto Sender { get; set; } = null!;
    
    public Guid RoomId { get; set; }
    public Guid? ReplyToId { get; set; }
    public MessageDto? ReplyTo { get; set; }
    
    // File metadata
    public string? FileUrl { get; set; }
    public string? FileName { get; set; }
    public long? FileSize { get; set; }
    public string? MimeType { get; set; }
    
    // Link preview
    public string? PreviewTitle { get; set; }
    public string? PreviewDescription { get; set; }
    public string? PreviewImageUrl { get; set; }
    
    // Read receipts count
    public int ReadByCount { get; set; }
    public bool IsReadByCurrentUser { get; set; }
}
