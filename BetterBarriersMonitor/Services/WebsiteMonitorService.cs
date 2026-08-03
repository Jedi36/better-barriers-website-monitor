using BetterBarriersMonitor.Helpers;
using BetterBarriersMonitor.Models;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Coordinates the monitoring process: download, extract, compare, save, log, and notify.
    /// Every check (currently only the manual Check Now check) goes through <see cref="CheckNowAsync"/>,
    /// which serializes concurrent calls so they never interfere with each other.
    /// </summary>
    public sealed class WebsiteMonitorService : IWebsiteMonitorService
    {
        private static readonly Uri MonitoredUrl = new(AppPaths.MonitoredWebsiteUrl);

        private readonly IWebsiteDownloader _downloader;
        private readonly IHtmlTextExtractor _textExtractor;
        private readonly IChangeDetector _changeDetector;
        private readonly IFileStorageService _fileStorage;
        private readonly INotificationService _notificationService;
        private readonly SemaphoreSlim _checkLock = new(1, 1);

        public WebsiteMonitorService(
            IWebsiteDownloader downloader,
            IHtmlTextExtractor textExtractor,
            IChangeDetector changeDetector,
            IFileStorageService fileStorage,
            INotificationService notificationService)
        {
            _downloader = downloader;
            _textExtractor = textExtractor;
            _changeDetector = changeDetector;
            _fileStorage = fileStorage;
            _notificationService = notificationService;
        }

        public async Task<MonitorCheckResult> CheckNowAsync(CancellationToken cancellationToken = default)
        {
            await _checkLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                return await RunCheckAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _checkLock.Release();
            }
        }

        private async Task<MonitorCheckResult> RunCheckAsync(CancellationToken cancellationToken)
        {
            var timestamp = DateTime.Now;

            try
            {
                await _fileStorage.AppendHistoryLogAsync("Check started.", cancellationToken).ConfigureAwait(false);

                var html = await _downloader.DownloadHtmlAsync(MonitoredUrl, cancellationToken).ConfigureAwait(false);
                var currentText = _textExtractor.ExtractVisibleText(html);

                var previousText = await _fileStorage.ReadPreviousWebsiteTextAsync(cancellationToken).ConfigureAwait(false);
                var changeResult = _changeDetector.Compare(previousText, currentText);

                await _fileStorage.SaveWebsiteTextAsync(currentText, cancellationToken).ConfigureAwait(false);

                if (changeResult.HasChanges)
                {
                    await _fileStorage.SaveChangesSummaryAsync(changeResult.Summary, cancellationToken).ConfigureAwait(false);
                }

                await _fileStorage.AppendHistoryLogAsync(
                    changeResult.HasChanges
                        ? $"Check completed. Changes detected. {currentText.Length} characters."
                        : $"Check completed. No changes detected. {currentText.Length} characters.",
                    cancellationToken).ConfigureAwait(false);

                var successResult = MonitorCheckResult.Successful(timestamp, changeResult.HasChanges, changeResult.Summary, currentText.Length);
                _notificationService.ShowCheckResultNotification(successResult);
                return successResult;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                var message = ex is WebsiteDownloadException or FileStorageException
                    ? ex.Message
                    : $"An unexpected error occurred: {ex.Message}";

                await TryLogFailureAsync(message, cancellationToken).ConfigureAwait(false);

                var failureResult = MonitorCheckResult.Failed(timestamp, message);
                _notificationService.ShowCheckResultNotification(failureResult);
                return failureResult;
            }
        }

        private async Task TryLogFailureAsync(string message, CancellationToken cancellationToken)
        {
            try
            {
                await _fileStorage.AppendHistoryLogAsync($"Check failed. {message}", cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                // Logging is best-effort; a logging failure must not mask the original error or crash the app.
            }
        }
    }
}
