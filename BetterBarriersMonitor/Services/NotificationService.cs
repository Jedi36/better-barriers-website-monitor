using BetterBarriersMonitor.Models;
using Microsoft.Toolkit.Uwp.Notifications;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Displays native Windows toast notifications via the Windows Notification Platform
    /// (<see cref="ToastContentBuilder"/>), which supports unpackaged WPF applications without
    /// requiring MSIX packaging or a system tray icon.
    /// </summary>
    /// <remarks>
    /// Notification logic is fully isolated here: every public entry point swallows its own
    /// exceptions so a failure to display a toast (e.g. notifications disabled in Windows
    /// Settings, or the Windows Notification Platform being unavailable) can never crash the
    /// application or change the result of a website check.
    /// </remarks>
    public sealed class NotificationService : INotificationService
    {
        private const string AppTitle = "Better Barriers Website Monitor";
        private const string ChangedTitle = "Better Barriers Website Changed";
        private const int MaxDetailLength = 200;

        public void ShowCheckResultNotification(MonitorCheckResult result)
        {
            try
            {
                if (!result.Success)
                {
                    ShowToast(AppTitle, "Website check failed.", result.ErrorMessage ?? "An unknown error occurred.");
                    return;
                }

                if (result.HasChanges)
                {
                    ShowToast(ChangedTitle, "Changes detected.", result.Summary);
                }
                else
                {
                    ShowToast(AppTitle, "No changes detected.", $"{result.CharacterCount} characters checked.");
                }
            }
            catch (Exception)
            {
                // Best-effort only: a notification failure must never crash the app or be
                // treated as a failed website check.
            }
        }

        private static void ShowToast(string title, string message, string? detail)
        {
            var builder = new ToastContentBuilder()
                .AddText(title)
                .AddText(message);

            var shortenedDetail = Shorten(detail);
            if (!string.IsNullOrWhiteSpace(shortenedDetail))
            {
                builder.AddText(shortenedDetail);
            }

            builder.Show();
        }

        private static string? Shorten(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            var singleLine = text.Replace('\r', ' ').Replace('\n', ' ').Trim();
            return singleLine.Length <= MaxDetailLength
                ? singleLine
                : singleLine[..MaxDetailLength] + "…";
        }
    }
}
