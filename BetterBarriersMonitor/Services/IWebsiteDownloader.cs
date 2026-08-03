namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Downloads the raw HTML of a website.
    /// </summary>
    public interface IWebsiteDownloader
    {
        /// <summary>
        /// Downloads the raw HTML at the given URL.
        /// </summary>
        /// <exception cref="Models.WebsiteDownloadException">The page could not be downloaded.</exception>
        Task<string> DownloadHtmlAsync(Uri url, CancellationToken cancellationToken = default);
    }
}
