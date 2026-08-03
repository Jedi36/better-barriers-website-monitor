using System.IO;
using BetterBarriersMonitor.Helpers;
using BetterBarriersMonitor.Models;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Reads and writes the application's persisted files under <see cref="AppPaths.StorageDirectory"/>,
    /// creating the directory automatically if it does not exist.
    /// </summary>
    public sealed class FileStorageService : IFileStorageService
    {
        public async Task<string?> ReadPreviousWebsiteTextAsync(CancellationToken cancellationToken = default)
        {
            EnsureStorageDirectoryExists();

            if (!File.Exists(AppPaths.WebsiteTextFile))
            {
                return null;
            }

            try
            {
                return await File.ReadAllTextAsync(AppPaths.WebsiteTextFile, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new FileStorageException($"Unable to read {AppPaths.WebsiteTextFile}.", ex);
            }
        }

        public Task SaveWebsiteTextAsync(string text, CancellationToken cancellationToken = default)
        {
            EnsureStorageDirectoryExists();
            return WriteFileAsync(AppPaths.WebsiteTextFile, text, cancellationToken);
        }

        public Task SaveChangesSummaryAsync(string summary, CancellationToken cancellationToken = default)
        {
            EnsureStorageDirectoryExists();
            return WriteFileAsync(AppPaths.ChangesFile, summary, cancellationToken);
        }

        public async Task AppendHistoryLogAsync(string message, CancellationToken cancellationToken = default)
        {
            EnsureStorageDirectoryExists();

            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";

            try
            {
                await File.AppendAllTextAsync(AppPaths.HistoryLogFile, line, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new FileStorageException($"Unable to write to {AppPaths.HistoryLogFile}.", ex);
            }
        }

        private static void EnsureStorageDirectoryExists()
        {
            try
            {
                Directory.CreateDirectory(AppPaths.StorageDirectory);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new FileStorageException($"Unable to create storage directory {AppPaths.StorageDirectory}.", ex);
            }
        }

        private static async Task WriteFileAsync(string path, string content, CancellationToken cancellationToken)
        {
            try
            {
                await File.WriteAllTextAsync(path, content, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new FileStorageException($"Unable to write to {path}.", ex);
            }
        }
    }
}
