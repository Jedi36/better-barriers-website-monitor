using BetterBarriersMonitor.Models;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Displays a native Windows desktop notification summarizing the outcome of a monitoring check.
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Shows a toast notification describing <paramref name="result"/>. Implementations must
        /// never throw — a notification failure must not affect the outcome of a website check.
        /// </summary>
        void ShowCheckResultNotification(MonitorCheckResult result);
    }
}
