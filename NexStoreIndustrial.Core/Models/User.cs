namespace NexStoreIndustrial.Core.Models;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsActive { get; set; } = true;
    public DateTime LastLoginAt { get; set; } = DateTime.MinValue;
}

public enum UserRole
{
    User,
    Admin,
    SuperAdmin
}
