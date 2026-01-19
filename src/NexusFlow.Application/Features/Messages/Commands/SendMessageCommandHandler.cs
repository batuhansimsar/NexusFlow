using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Application.Common.DTOs;
using NexusFlow.Application.Common.Interfaces;
using NexusFlow.Domain.Entities;
using NexusFlow.Domain.Interfaces;

namespace NexusFlow.Application.Features.Messages.Commands;

public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, MessageDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorage;
    private readonly IMapper _mapper;

    public SendMessageCommandHandler(
        IApplicationDbContext context,
        IFileStorageService fileStorage,
        IMapper mapper)
    {
        _context = context;
        _fileStorage = fileStorage;
        _mapper = mapper;
    }

    public async Task<MessageDto> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        string? fileUrl = null;

        // Upload file if provided
        if (request.FileData != null && !string.IsNullOrEmpty(request.FileName))
        {
            fileUrl = await _fileStorage.UploadFileAsync(
                request.FileData,
                request.FileName,
                request.MimeType ?? "application/octet-stream");
        }

        var message = new Message
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            Type = request.Type,
            SenderId = request.SenderId,
            RoomId = request.RoomId,
            ReplyToId = request.ReplyToId,
            SentAt = DateTime.UtcNow,
            FileUrl = fileUrl,
            FileName = request.FileName,
            FileSize = request.FileData?.Length,
            MimeType = request.MimeType,
            IsEdited = false
        };

        await _context.Messages.AddAsync(message, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Load message with sender for response
        var createdMessage = await _context.Messages
            .Include(m => m.Sender)
            .FirstOrDefaultAsync(m => m.Id == message.Id, cancellationToken);

        return _mapper.Map<MessageDto>(createdMessage);
    }
}
