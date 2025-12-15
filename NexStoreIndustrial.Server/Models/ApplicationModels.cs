namespace NexStoreIndustrial.Models
{
    public enum AppCategory
    {
        ALL = 0,
        SCADA = 1,
        MES = 2,
        EDGE = 3,
        AI = 4
    }

    public static class AppCategoryExtensions
    {
        public static string GetDisplayName(this AppCategory category)
        {
            return category switch
            {
                AppCategory.ALL => "All Systems",
                AppCategory.SCADA => "SCADA / HMI",
                AppCategory.MES => "MES / ERP",
                AppCategory.EDGE => "IoT Edge",
                AppCategory.AI => "AI / Analytics",
                _ => category.ToString()
            };
        }
    }

    public class AppFeature
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Icon { get; set; }
    }

    public class Application
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Version { get; set; }
        public AppCategory Category { get; set; }
        public string? ShortDescription { get; set; }
        public string? FullDescription { get; set; }
        public string? Size { get; set; }
        public string? Os { get; set; }
        public string? Ram { get; set; }
        public string? ReleaseDate { get; set; }
        public string[] Tags { get; set; } = Array.Empty<string>();
        public AppFeature[] Features { get; set; } = Array.Empty<AppFeature>();
        public string? ImageColor { get; set; }
        public string? ImageUrl { get; set; }
    }
}