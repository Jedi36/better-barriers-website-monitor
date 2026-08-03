using System.Net.Http;
using BetterBarriersMonitor.Models;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Downloads raw HTML using <see cref="HttpClient"/>, translating network failures into
    /// <see cref="WebsiteDownloadException"/> so callers can handle them gracefully.
    /// </summary>
    public sealed class WebsiteDownloader : IWebsiteDownloader
    {
        private readonly HttpClient _httpClient;

        public WebsiteDownloader(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> DownloadHtmlAsync(Uri url, CancellationToken cancellationToken = default)
        {
            try
            {
                using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (HttpRequestException ex)
            {
                throw new WebsiteDownloadException($"Unable to reach {url}. {ex.Message}", ex);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new WebsiteDownloadException($"The request to {url} timed out.", ex);
            }
        }
    }
}
