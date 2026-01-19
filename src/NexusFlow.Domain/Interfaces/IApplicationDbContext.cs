using Microsoft.EntityFrameworkCore;
using NexusFlow.Domain.Entities;

namespace NexusFlow.Domain.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Room> Rooms { get; }
    DbSet<RoomMember> RoomMembers { get; }
    DbSet<Message> Messages { get; }
    DbSet<ReadReceipt> ReadReceipts { get; }
    DbSet<UserConnection> UserConnections { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
