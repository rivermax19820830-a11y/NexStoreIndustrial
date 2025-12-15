using SqlSugar;
using NexStoreIndustrial.Core.Models;

namespace NexStoreIndustrial.Infrastructure.Data;

public static class SeedData
{
    public static void Seed()
    {
        var db = AppDbContext.GetDbClient();
        
        // Check if there are any users in the database
        var userCount = db.Queryable<User>().Count();
        if (userCount == 0)
        {
            Console.WriteLine("Seeding initial data...");
            
            // Create admin user
            var adminUser = new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Email = "admin@nexstore.com",
                FullName = "System Administrator",
                Role = UserRole.Admin,
                IsActive = true,
                LastLoginAt = DateTime.Now,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsDeleted = false
            };
            
            db.Insertable(adminUser).ExecuteReturnIdentityAsync();
            Console.WriteLine("Admin user created: username='admin', password='admin123'");
            
            // Create a test user
            var testUser = new User
            {
                Username = "testuser",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("test123"),
                Email = "test@nexstore.com",
                FullName = "Test User",
                Role = UserRole.User,
                IsActive = true,
                LastLoginAt = DateTime.Now,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsDeleted = false
            };
            
            db.Insertable(testUser).ExecuteReturnIdentityAsync();
            Console.WriteLine("Test user created: username='testuser', password='test123'");
        }
    }
}