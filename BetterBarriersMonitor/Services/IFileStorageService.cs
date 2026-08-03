namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Reads and writes the application's persisted files under the storage directory.
    /// </summary>
    public interface IFileStorageService
    {
        /// <summary>
        /// Returns the previously saved website text, or <see langword="null"/> if no baseline exists yet.
        /// </summary>
        /// <exception cref="Models.FileStorageException">The file exists but could not be read.</exception>
        Task<string?> ReadPreviousWebsiteTextAsync(CancellationToken cancellationToken = default);

        /// <exception cref="Models.FileStorageException">The file could not be written.</exception>
        Task SaveWebsiteTextAsync(string text, CancellationToken cancellationToken = default);

        /// <exception cref="Models.FileStorageException">The file could not be written.</exception>
        Task SaveChangesSummaryAsync(string summary, CancellationToken cancellationToken = default);

        /// <exception cref="Models.FileStorageException">The file could not be written.</exception>
        Task AppendHistoryLogAsync(string message, CancellationToken cancellationToken = default);
    }
}
