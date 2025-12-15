using NexStoreIndustrial.Models;

namespace NexStoreIndustrial.Constants
{
    public static class AppConstants
    {
        public static readonly Application[] APPLICATIONS = new Application[]
        {
            new Application
            {
                Id = "1",
                Name = "EdgeLink Gateway",
                Version = "v2.1",
                Category = AppCategory.EDGE,
                ShortDescription = "IoT Edge configuration tool. Visual node-based flow editor.",
                FullDescription = "IoT Edge configuration tool. Visual node-based flow editor allows you to preprocess PLC data at the edge before sending it to the cloud. Supports Python scripting for custom protocols and complex data transformations.",
                Size = "85 MB",
                Os = "Win Srv 2019+",
                Ram = "16GB Min",
                ReleaseDate = "2023-10-15",
                Tags = new[] { "EDGE" },
                ImageColor = "bg-slate-400",
                Features = new[]
                {
                    new AppFeature
                    {
                        Title = "Enterprise Secure",
                        Description = "ISO 27001 Certified with Role-Based Access Control built-in.",
                        Icon = "secure"
                    },
                    new AppFeature
                    {
                        Title = "Cloud Ready",
                        Description = "Native MQTT & OPC UA support for seamless cloud integration.",
                        Icon = "cloud"
                    }
                }
            },
            new Application
            {
                Id = "2",
                Name = "VisionInspect AI",
                Version = "v1.8 Beta",
                Category = AppCategory.AI,
                ShortDescription = "Deep learning based visual inspection software. Detect defects.",
                FullDescription = "Automated optical inspection system powered by generative AI models to detect sub-millimeter defects in manufacturing lines.",
                Size = "1.2 GB",
                Os = "Ubuntu 20.04",
                Ram = "32GB Min",
                ReleaseDate = "2023-11-01",
                Tags = new[] { "AI", "BETA" },
                ImageColor = "bg-stone-400",
                Features = new[]
                {
                    new AppFeature
                    {
                        Title = "High Speed",
                        Description = "Process up to 120 frames per second.",
                        Icon = "speed"
                    },
                    new AppFeature
                    {
                        Title = "Auto-Train",
                        Description = "Self-learning models based on feedback.",
                        Icon = "connect"
                    }
                }
            },
            new Application
            {
                Id = "3",
                Name = "EnergyTrack EMS",
                Version = "v4.0",
                Category = AppCategory.MES,
                ShortDescription = "Plant-wide energy management system. Monitor electricity, water.",
                FullDescription = "Comprehensive Energy Management System (EMS) designed for large-scale industrial facilities to track consumption and reduce carbon footprint.",
                Size = "450 MB",
                Os = "Win 10/11",
                Ram = "8GB Min",
                ReleaseDate = "2023-09-20",
                Tags = new[] { "MES" },
                ImageColor = "bg-zinc-400",
                Features = new[]
                {
                    new AppFeature
                    {
                        Title = "Real-time",
                        Description = "Live dashboarding of power usage.",
                        Icon = "speed"
                    }
                }
            },
            new Application
            {
                Id = "4",
                Name = "DocuVault Pro",
                Version = "v2.1",
                Category = AppCategory.MES,
                ShortDescription = "Technical document and knowledge base manager. Securely store CAD.",
                FullDescription = "Centralized repository for technical drawings, CAD files, and compliance documents with version control and audit trails.",
                Size = "220 MB",
                Os = "Cloud / Web",
                Ram = "4GB Min",
                ReleaseDate = "2023-08-05",
                Tags = new[] { "MES" },
                ImageColor = "bg-neutral-400",
                Features = new[]
                {
                    new AppFeature
                    {
                        Title = "Encrypted",
                        Description = "AES-256 encryption at rest.",
                        Icon = "secure"
                    }
                }
            },
            new Application
            {
                Id = "5",
                Name = "InduView SCADA Pro",
                Version = "v5.2",
                Category = AppCategory.SCADA,
                ShortDescription = "The ultimate HMI/SCADA solution for modern factories.",
                FullDescription = "A flagship SCADA solution providing high-fidelity visualization, historical data trending, and alarm management for complex industrial processes.",
                Size = "2.5 GB",
                Os = "Win Server 2022",
                Ram = "64GB Min",
                ReleaseDate = "2023-12-01",
                Tags = new[] { "SCADA", "PRO" },
                ImageColor = "bg-slate-600",
                Features = new[]
                {
                    new AppFeature
                    {
                        Title = "Scalable",
                        Description = "Unlimited tags and screens.",
                        Icon = "cloud"
                    },
                    new AppFeature
                    {
                        Title = "Universal",
                        Description = "Drivers for Siemens, Allen-Bradley, Omron.",
                        Icon = "connect"
                    }
                }
            }
        };
    }
}