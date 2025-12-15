using NexStoreIndustrial.Core.Models;

namespace NexStoreIndustrial.Core.Services;

public interface IUserService
{
    Task<User> GetUserByIdAsync(int id);
    Task<User> GetUserByUsernameAsync(string username);
    Task<User> GetUserByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllUsersAsync(bool includeInactive = false);
    Task<User> CreateUserAsync(User user, string password);
    Task<User> UpdateUserAsync(User user);
    Task<bool> DeleteUserAsync(int id);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<bool> VerifyPasswordAsync(string username, string password);
    Task<User> LoginAsync(string username, string password);
}
