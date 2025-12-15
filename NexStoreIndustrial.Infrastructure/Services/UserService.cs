using SqlSugar;
using NexStoreIndustrial.Core.Models;
using NexStoreIndustrial.Core.Services;
using NexStoreIndustrial.Infrastructure.Data;

namespace NexStoreIndustrial.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly SqlSugarClient _db;
    
    public UserService()
    {
        _db = AppDbContext.GetDbClient();
    }
    
    public async Task<User> GetUserByIdAsync(int id)
    {
        return await _db.Queryable<User>().Where(u => u.Id == id && !u.IsDeleted).FirstAsync() ?? default!;
    }
    
    public async Task<User> GetUserByUsernameAsync(string username)
    {
        return await _db.Queryable<User>()
            .Where(u => u.Username == username && !u.IsDeleted)
            .OrderBy(u => u.Id)
            .FirstAsync() ?? default!;
    }
    
    public async Task<User> GetUserByEmailAsync(string email)
    {
        return await _db.Queryable<User>().Where(u => u.Email == email && !u.IsDeleted).FirstAsync() ?? default!;
    }
    
    public async Task<IEnumerable<User>> GetAllUsersAsync(bool includeInactive = false)
    {
        var query = _db.Queryable<User>().Where(u => !u.IsDeleted);
        
        if (!includeInactive)
        {
            query = query.Where(u => u.IsActive);
        }
        
        return await query.ToListAsync();
    }
    
    public async Task<User> CreateUserAsync(User user, string password)
    {
        // ??????????
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        
        var id = await _db.Insertable(user).ExecuteReturnIdentityAsync();
        return await GetUserByIdAsync(id);
    }
    
    public async Task<User> UpdateUserAsync(User user)
    {
        user.UpdatedAt = DateTime.Now;
        await _db.Updateable(user).ExecuteCommandAsync();
        return await GetUserByIdAsync(user.Id);
    }
    
    public async Task<bool> DeleteUserAsync(int id)
    {
        // ?????
        var result = await _db.Updateable<User>()
            .SetColumns(u => new User { IsDeleted = true, UpdatedAt = DateTime.Now })
            .Where(u => u.Id == id)
            .ExecuteCommandAsync();
        
        return result > 0;
    }
    
    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await GetUserByIdAsync(userId);
        if (user == null)
            return false;
        
        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            return false;
        
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.Now;
        
        var result = await _db.Updateable(user).ExecuteCommandAsync();
        return result > 0;
    }
    
    public async Task<bool> VerifyPasswordAsync(string username, string password)
    {
        var user = await GetUserByUsernameAsync(username);
        if (user == null)
            return false;
        
        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
    }
    
    public async Task<User> LoginAsync(string username, string password)
    {
        // ??????????????GetUserByUsernameAsync????
        var user = await _db.Queryable<User>()
            .Where(u => u.Username == username && !u.IsDeleted)
            .OrderBy(u => u.Id)
            .FirstAsync();
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null!;
        
        if (!user.IsActive)
            return null!;
        
        // ????????????
        user.LastLoginAt = DateTime.Now;
        await _db.Updateable(user).ExecuteCommandAsync();
        
        return user;
    }
}
