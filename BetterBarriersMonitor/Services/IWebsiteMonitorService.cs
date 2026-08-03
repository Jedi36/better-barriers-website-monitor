using BetterBarriersMonitor.Models;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Coordinates the end-to-end monitoring process.
    /// </summary>
    public interface IWebsiteMonitorService
    {
        /// <summary>
        /// Downloads, extracts, compares, saves, and logs a single check. Never throws for
        /// expected failures (network, storage) — those are reported via the returned result.
        /// </summary>
        Task<MonitorCheckResult> CheckNowAsync(CancellationToken cancellationToken = default);
    }
}
