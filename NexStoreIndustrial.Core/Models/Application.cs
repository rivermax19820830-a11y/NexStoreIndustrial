using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using SqlSugar;

namespace NexStoreIndustrial.Core.Models;

public class Application : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string FullDescription { get; set; } = string.Empty;
    public AppCategory Category { get; set; } = AppCategory.Other;
    public string Publisher { get; set; } = string.Empty;
    
    // 应用资源要求
    public string Size { get; set; } = string.Empty; // 软件大小，例如："500 MB"
    public string RAM { get; set; } = string.Empty; // 内存要求，例如："4 GB"
    public string OS { get; set; } = string.Empty; // 操作系统要求，例如："Windows 10+"
    
    // 图片相关
    public string IconUrl { get; set; } = string.Empty; // 自定义图标
    public string ImageUrl { get; set; } = string.Empty; // 主图片（兼容旧版本）
    public string ImageColor { get; set; } = string.Empty; // 图标颜色，用于生成默认图标
    
    // 用于数据库存储的JSON字符串属性
    [SugarColumn(IsIgnore = true)]
    public List<string> Screenshots { get; set; } = new List<string>(); // 多张截图
    
    public string ScreenshotsJson { get; set; } = string.Empty;
    public string TagsJson { get; set; } = string.Empty;
    public string FeaturesJson { get; set; } = string.Empty;
    
    [SugarColumn(IsIgnore = true)]
    public List<string> Tags { get; set; } = new List<string>();
    
    [SugarColumn(IsIgnore = true)]
    public List<string> Features { get; set; } = new List<string>();
    
    [SugarColumn(IsIgnore = true)]
    public List<AppUpdateLog> UpdateLogs { get; set; } = new List<AppUpdateLog>();
    
    [SugarColumn(IsIgnore = true)]
    public List<AppInstallationPackage> InstallationPackages { get; set; } = new List<AppInstallationPackage>(); // 安装包信息
    
    public DateTime ReleaseDate { get; set; } = DateTime.Now;
    
    // 在保存前将列表转换为JSON
    public void BeforeSave()
    {
        ScreenshotsJson = JsonConvert.SerializeObject(Screenshots);
        TagsJson = JsonConvert.SerializeObject(Tags);
        FeaturesJson = JsonConvert.SerializeObject(Features);
    }
    
    // 从JSON加载列表数据
    public void AfterLoad()
    {
        if (!string.IsNullOrEmpty(ScreenshotsJson))
            Screenshots = JsonConvert.DeserializeObject<List<string>>(ScreenshotsJson) ?? new List<string>();
        
        if (!string.IsNullOrEmpty(TagsJson))
            Tags = JsonConvert.DeserializeObject<List<string>>(TagsJson) ?? new List<string>();
        
        if (!string.IsNullOrEmpty(FeaturesJson))
            Features = JsonConvert.DeserializeObject<List<string>>(FeaturesJson) ?? new List<string>();
    }
}

public class AppUpdateLog : BaseEntity
{
    public int ApplicationId { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime UpdateDate { get; set; } = DateTime.Now;
    
    // 使用JSON序列化存储Changes列表
    [SugarColumn(IsIgnore = true)]
    public List<string> Changes { get; set; } = new List<string>();
    
    public string ChangesJson { get; set; } = string.Empty;
    
    [SugarColumn(IsIgnore = true)]
    public Application Application { get; set; } = default!;
    
    // 在保存前将列表转换为JSON
    public void BeforeSave()
    {
        ChangesJson = JsonConvert.SerializeObject(Changes);
    }
    
    // 从JSON加载列表数据
    public void AfterLoad()
    {
        if (!string.IsNullOrEmpty(ChangesJson))
            Changes = JsonConvert.DeserializeObject<List<string>>(ChangesJson) ?? new List<string>();
    }
}

// 安装包信息类
public class AppInstallationPackage : BaseEntity
{
    public int ApplicationId { get; set; }
    public string Version { get; set; } = string.Empty;
    public string PackageType { get; set; } = string.Empty; // "Full" 或 "Incremental"
    public string FileUrl { get; set; } = string.Empty; // 安装包下载链接
    public string FileName { get; set; } = string.Empty; // 文件名
    public string FileSize { get; set; } = string.Empty; // 文件大小
    public DateTime UploadDate { get; set; } = DateTime.Now;
    public string FromVersion { get; set; } = string.Empty; // 增量更新的起始版本（仅增量更新包使用）
    public string ToVersion { get; set; } = string.Empty; // 增量更新的目标版本（仅增量更新包使用）
    public Application Application { get; set; } = default!;
}

public enum AppCategory
{
    ALL,
    SCADA,
    MES,
    PLC,
    HMI,
    IoT,
    Analytics,
    Edge,
    Other
}
