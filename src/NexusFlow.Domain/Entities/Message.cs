using NexusFlow.Domain.Common;
using NexusFlow.Domain.Enums;

namespace NexusFlow.Domain.Entities;

public class Message : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; } = MessageType.Text;
    public DateTime SentAt { get; set; }
    public bool IsEdited { get; set; }
    public DateTime? EditedAt { get; set; }
    
    // Foreign keys
    public Guid SenderId { get; set; }
    public Guid RoomId { get; set; }
    public Guid? ReplyToId { get; set; }
    
    // File metadata (for file/image messages)
    public string? FileUrl { get; set; }
    public string? FileName { get; set; }
    public long? FileSize { get; set; }
    public string? MimeType { get; set; }
    
    // Link preview (for LinkPreview type)
    public string? PreviewTitle { get; set; }
    public string? PreviewDescription { get; set; }
    public string? PreviewImageUrl { get; set; }
    
    // Navigation properties
    public User Sender { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public Message? ReplyTo { get; set; }
    public ICollection<ReadReceipt> ReadReceipts { get; set; } = new List<ReadReceipt>();
}
