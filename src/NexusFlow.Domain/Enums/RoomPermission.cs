namespace NexusFlow.Domain.Enums;

/// <summary>
/// Defines room-level permissions using flags pattern
/// </summary>
[Flags]
public enum RoomPermission
{
    /// <summary>
    /// No permissions
    /// </summary>
    None = 0,
    
    /// <summary>
    /// Can send messages in the room
    /// </summary>
    SendMessages = 1,
    
    /// <summary>
    /// Can delete any message in the room
    /// </summary>
    DeleteMessages = 2,
    
    /// <summary>
    /// Can add/remove members from the room
    /// </summary>
    ManageMembers = 4,
    
    /// <summary>
    /// Can edit room name, description, and settings
    /// </summary>
    EditRoom = 8,
    
    /// <summary>
    /// All permissions combined (for room admins)
    /// </summary>
    All = SendMessages | DeleteMessages | ManageMembers | EditRoom
}
