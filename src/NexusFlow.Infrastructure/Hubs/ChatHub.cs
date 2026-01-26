using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NexusFlow.Application.Features.Messages.Commands;
using NexusFlow.Domain.Entities;
using NexusFlow.Infrastructure.Persistence;

namespace NexusFlow.Infrastructure.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IMediator _mediator;
    private readonly ApplicationDbContext _context;

    public ChatHub(IMediator mediator, ApplicationDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();
        if (userId == Guid.Empty)
        {
            Context.Abort();
            return;
        }

        // Track connection
        var connection = new UserConnection
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ConnectionId = Context.ConnectionId,
            ConnectedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _context.UserConnections.AddAsync(connection);

        // Mark user as online
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.IsOnline = true;
            user.LastSeenAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        // Join user's rooms
        var userRooms = await _context.RoomMembers
            .Where(rm => rm.UserId == userId)
            .Select(rm => rm.RoomId.ToString())
            .ToListAsync();

        foreach (var roomId in userRooms)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        }

        // Notify all users about online status
        await Clients.All.SendAsync("UserStatusChanged", userId, true);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetUserId();
        if (userId != Guid.Empty)
        {
            // Mark connection as inactive
            var connection = await _context.UserConnections
                .FirstOrDefaultAsync(c => c.ConnectionId == Context.ConnectionId);

            if (connection != null)
            {
                connection.IsActive = false;
                connection.DisconnectedAt = DateTime.UtcNow;
            }

            // Check if user has any other active connections
            var hasActiveConnections = await _context.UserConnections
                .AnyAsync(c => c.UserId == userId && c.IsActive && c.ConnectionId != Context.ConnectionId);

            if (!hasActiveConnections)
            {
                // Mark user as offline
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    user.IsOnline = false;
                    user.LastSeenAt = DateTime.UtcNow;
                }

                // Notify all users about offline status
                await Clients.All.SendAsync("UserStatusChanged", userId, false);
            }

            await _context.SaveChangesAsync();
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(SendMessageCommand command)
    {
        command.SenderId = GetUserId();
        
        // Check if user has SendMessages permission
        var roomMember = await _context.RoomMembers
            .FirstOrDefaultAsync(rm => rm.RoomId == command.RoomId && rm.UserId == command.SenderId);

        if (roomMember == null)
        {
            throw new UnauthorizedAccessException("You are not a member of this room");
        }

        if (!roomMember.Permissions.HasFlag(Domain.Enums.RoomPermission.SendMessages))
        {
            throw new UnauthorizedAccessException("You don't have permission to send messages in this room");
        }

        var message = await _mediator.Send(command);

        // Broadcast to all users in the room
        await Clients.Group(command.RoomId.ToString())
            .SendAsync("ReceiveMessage", message);
    }

    public async Task JoinRoom(Guid roomId)
    {
        var userId = GetUserId();
        
        // Verify user is a member of the room
        var isMember = await _context.RoomMembers
            .AnyAsync(rm => rm.RoomId == roomId && rm.UserId == userId);

        if (isMember)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId.ToString());
        }
    }

    public async Task LeaveRoom(Guid roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId.ToString());
    }

    public async Task SendTypingIndicator(Guid roomId)
    {
        var userId = GetUserId();
        
        await Clients.OthersInGroup(roomId.ToString())
            .SendAsync("UserTyping", roomId, userId);
    }

    public async Task StopTypingIndicator(Guid roomId)
    {
        var userId = GetUserId();
        
        await Clients.OthersInGroup(roomId.ToString())
            .SendAsync("UserStoppedTyping", roomId, userId);
    }

    public async Task MarkAsRead(Guid messageId)
    {
        var userId = GetUserId();

        // Check if already read
        var existingReceipt = await _context.ReadReceipts
            .FirstOrDefaultAsync(rr => rr.MessageId == messageId && rr.UserId == userId);

        if (existingReceipt == null)
        {
            var readReceipt = new ReadReceipt
            {
                Id = Guid.NewGuid(),
                MessageId = messageId,
                UserId = userId,
                ReadAt = DateTime.UtcNow
            };

            await _context.ReadReceipts.AddAsync(readReceipt);
            await _context.SaveChangesAsync();

            // Get the message to find the sender
            var message = await _context.Messages
                .Include(m => m.Room)
                .FirstOrDefaultAsync(m => m.Id == messageId);

            if (message != null)
            {
                // Notify the sender and room members about read receipt
                await Clients.Group(message.RoomId.ToString())
                    .SendAsync("MessageRead", messageId, userId);
            }
        }
    }

    private Guid GetUserId()
    {
        var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
    }
}
