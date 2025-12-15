using SqlSugar;
using NexStoreIndustrial.Core.Models;
using NexStoreIndustrial.Core.Services;
using NexStoreIndustrial.Infrastructure.Data;

namespace NexStoreIndustrial.Infrastructure.Services;

public class ApplicationService : IApplicationService
{
    private readonly SqlSugarClient _db;
    
    public ApplicationService()
    {
        _db = AppDbContext.GetDbClient();
    }
    
    public async Task<Application> GetApplicationByIdAsync(int id)
    {
        // 先获取应用基本信息
        var app = await _db.Queryable<Application>()
            .Where(app => app.Id == id && !app.IsDeleted)
            .FirstAsync() ?? default!;
        
        // 从JSON加载列表数据
        app.AfterLoad();
        
        // 再获取关联的更新日志
        app.UpdateLogs = await _db.Queryable<AppUpdateLog>()
            .Where(log => log.ApplicationId == app.Id)
            .OrderByDescending(log => log.UpdateDate)
            .ToListAsync();
        
        // 获取关联的安装包信息
        app.InstallationPackages = await _db.Queryable<AppInstallationPackage>()
            .Where(pkg => pkg.ApplicationId == app.Id)
            .OrderByDescending(pkg => pkg.UploadDate)
            .ToListAsync();
        
        return app;
    }
    
    public async Task<Application> GetApplicationByNameAsync(string name)
    {
        var app = await _db.Queryable<Application>()
            .Where(app => app.Name == name && !app.IsDeleted)
            .FirstAsync() ?? default!;
        
        // 从JSON加载列表数据
        app.AfterLoad();
        
        return app;
    }
    
    public async Task<IEnumerable<Application>> GetAllApplicationsAsync(AppCategory? category = null, string? searchQuery = null)
    {
        var query = _db.Queryable<Application>().Where(app => !app.IsDeleted);
        
        if (category.HasValue && category.Value != AppCategory.ALL)
        {
            query = query.Where(app => app.Category == category.Value);
        }
        
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            query = query.Where(app => 
                app.Name.Contains(searchQuery) || 
                app.ShortDescription.Contains(searchQuery) ||
                app.FullDescription.Contains(searchQuery)
            );
        }
        
        var apps = await query.ToListAsync();
        
        // 为每个应用从JSON加载列表数据
        foreach (var app in apps)
        {
            app.AfterLoad();
        }
        
        return apps;
    }
    
    public async Task<Application> CreateApplicationAsync(Application application)
    {
        // 在保存前将列表转换为JSON
        application.BeforeSave();
        
        var id = await _db.Insertable(application).ExecuteReturnIdentityAsync();
        return await GetApplicationByIdAsync(id);
    }
    
    public async Task<Application> UpdateApplicationAsync(Application application)
    {
        application.UpdatedAt = DateTime.Now;
        
        // 在保存前将列表转换为JSON
        application.BeforeSave();
        
        await _db.Updateable(application).ExecuteCommandAsync();
        return await GetApplicationByIdAsync(application.Id);
    }
    
    public async Task<bool> DeleteApplicationAsync(int id)
    {
        // 软删除
        var result = await _db.Updateable<Application>()
            .SetColumns(app => new Application { IsDeleted = true, UpdatedAt = DateTime.Now })
            .Where(app => app.Id == id)
            .ExecuteCommandAsync();
        
        return result > 0;
    }
    
    public async Task<AppUpdateLog> AddUpdateLogAsync(int applicationId, AppUpdateLog updateLog)
    {
        updateLog.ApplicationId = applicationId;
        
        // 在保存前将列表转换为JSON
        updateLog.BeforeSave();
        
        var id = await _db.Insertable(updateLog).ExecuteReturnIdentityAsync();
        
        // 更新应用的版本
        await _db.Updateable<Application>()
            .SetColumns(app => new Application { Version = updateLog.Version, UpdatedAt = DateTime.Now })
            .Where(app => app.Id == applicationId)
            .ExecuteCommandAsync();
        
        var savedLog = await _db.Queryable<AppUpdateLog>().Where(u => u.Id == id).FirstAsync() ?? default!;
        savedLog.AfterLoad();
        
        return savedLog;
    }
    
    public async Task<IEnumerable<AppUpdateLog>> GetUpdateLogsAsync(int applicationId)
    {
        var logs = await _db.Queryable<AppUpdateLog>()
            .Where(u => u.ApplicationId == applicationId)
            .OrderByDescending(u => u.UpdateDate)
            .ToListAsync();
        
        // 从JSON加载列表数据
        foreach (var log in logs)
        {
            log.AfterLoad();
        }
        
        return logs;
    }
    
    public async Task<IEnumerable<AppCategory>> GetAllCategoriesAsync()
    {
        return Enum.GetValues<AppCategory>().Where(cat => cat != AppCategory.ALL);
    }
    
    public async Task<IEnumerable<string>> GetAllTagsAsync()
    {
        var applications = await _db.Queryable<Application>().Where(app => !app.IsDeleted).ToListAsync();
        return applications
            .SelectMany(app => app.Tags)
            .Distinct()
            .OrderBy(tag => tag)
            .ToList();
    }
    
    // 安装包管理方法实现
    public async Task<AppInstallationPackage> AddInstallationPackageAsync(int applicationId, AppInstallationPackage package)
    {
        package.ApplicationId = applicationId;
        var id = await _db.Insertable(package).ExecuteReturnIdentityAsync();
        return await _db.Queryable<AppInstallationPackage>().Where(p => p.Id == id).FirstAsync() ?? default!;
    }
    
    public async Task<bool> DeleteInstallationPackageAsync(int packageId)
    {
        // 软删除
        var result = await _db.Updateable<AppInstallationPackage>()
            .SetColumns(pkg => new AppInstallationPackage { IsDeleted = true, UpdatedAt = DateTime.Now })
            .Where(pkg => pkg.Id == packageId)
            .ExecuteCommandAsync();
        
        return result > 0;
    }
    
    public async Task<IEnumerable<AppInstallationPackage>> GetInstallationPackagesAsync(int applicationId)
    {
        return await _db.Queryable<AppInstallationPackage>()
            .Where(pkg => pkg.ApplicationId == applicationId && !pkg.IsDeleted)
            .OrderByDescending(pkg => pkg.UploadDate)
            .ToListAsync();
    }
}
