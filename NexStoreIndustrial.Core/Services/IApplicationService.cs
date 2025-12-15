using NexStoreIndustrial.Core.Models;

namespace NexStoreIndustrial.Core.Services;

public interface IApplicationService
{
    Task<Application> GetApplicationByIdAsync(int id);
    Task<Application> GetApplicationByNameAsync(string name);
    Task<IEnumerable<Application>> GetAllApplicationsAsync(AppCategory? category = null, string? searchQuery = null);
    Task<Application> CreateApplicationAsync(Application application);
    Task<Application> UpdateApplicationAsync(Application application);
    Task<bool> DeleteApplicationAsync(int id);
    
    // 更新日志管理
    Task<AppUpdateLog> AddUpdateLogAsync(int applicationId, AppUpdateLog updateLog);
    Task<IEnumerable<AppUpdateLog>> GetUpdateLogsAsync(int applicationId);
    
    // 安装包管理
    Task<AppInstallationPackage> AddInstallationPackageAsync(int applicationId, AppInstallationPackage package);
    Task<bool> DeleteInstallationPackageAsync(int packageId);
    Task<IEnumerable<AppInstallationPackage>> GetInstallationPackagesAsync(int applicationId);
    
    Task<IEnumerable<AppCategory>> GetAllCategoriesAsync();
    Task<IEnumerable<string>> GetAllTagsAsync();
}
