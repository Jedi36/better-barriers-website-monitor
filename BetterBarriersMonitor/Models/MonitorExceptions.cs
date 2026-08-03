namespace BetterBarriersMonitor.Models
{
    /// <summary>
    /// Thrown when the website cannot be downloaded (network failure, timeout, non-success status code).
    /// </summary>
    public sealed class WebsiteDownloadException : Exception
    {
        public WebsiteDownloadException(string message) : base(message)
        {
        }

        public WebsiteDownloadException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// Thrown when reading or writing an application file under the storage directory fails.
    /// </summary>
    public sealed class FileStorageException : Exception
    {
        public FileStorageException(string message) : base(message)
        {
        }

        public FileStorageException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
