using System.IO;

namespace BetterBarriersMonitor.Helpers
{
    /// <summary>
    /// Central definition of the application's on-disk storage locations.
    /// </summary>
    public static class AppPaths
    {
        /// <summary>
        /// The single website this application monitors.
        /// </summary>
        public static readonly string MonitoredWebsiteUrl = "https://www.betterbarriers.com";

        public static readonly string StorageDirectory = @"C:\Meridian\Website";

        public static readonly string WebsiteTextFile = Path.Combine(StorageDirectory, "website.txt");

        public static readonly string ChangesFile = Path.Combine(StorageDirectory, "changes.txt");

        public static readonly string HistoryLogFile = Path.Combine(StorageDirectory, "history.log");
    }
}
