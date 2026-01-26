namespace NexusFlow.Domain.Enums;

/// <summary>
/// Defines system-wide user roles for authorization
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Default role for all registered users
    /// </summary>
    User = 0,
    
    /// <summary>
    /// Can moderate content and manage rooms across the system
    /// </summary>
    Moderator = 1,
    
    /// <summary>
    /// Full system access including user management
    /// </summary>
    Admin = 2
}
