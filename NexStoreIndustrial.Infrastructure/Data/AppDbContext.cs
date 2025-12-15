using SqlSugar;
using NexStoreIndustrial.Core.Models;

namespace NexStoreIndustrial.Infrastructure.Data;

public class AppDbContext
{
    private static string ConnectionString => $"Data Source={AppContext.BaseDirectory}Data\\nexstore.db";
    
    public static SqlSugarClient GetDbClient()
    {
        var db = new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = ConnectionString,
            DbType = DbType.Sqlite,
            IsAutoCloseConnection = true,
            InitKeyType = InitKeyType.Attribute
        });
        
        // ??????????
        db.CodeFirst.SetStringDefaultLength(255);
        
        // ???????
        db.Aop.OnLogExecuting = (sql, pars) =>
        {
            Console.WriteLine($"SQL: {sql}");
        };
        
        return db;
    }
    
    public static void InitDatabase()
    {
        // 确保Data目录存在
        var dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        if (!Directory.Exists(dataDirectory))
        {
            Directory.CreateDirectory(dataDirectory);
        }
        
        var db = GetDbClient();
        
        // ?????????????????????
        db.CodeFirst.InitTables(
            typeof(User),
            typeof(Application),
            typeof(AppUpdateLog),
            typeof(AppInstallationPackage)
        );
        
        // Seed initial data only if no users exist
        var userCount = db.Queryable<User>().Count();
        if (userCount == 0)
        {
            SeedData.Seed();
        }
        
        Console.WriteLine("Database initialized successfully!");
    }
}
