namespace BetterBarriersMonitor.Models
{
    /// <summary>
    /// Represents the outcome of a single website monitoring check, ready for display in the UI.
    /// </summary>
    public sealed class MonitorCheckResult
    {
        public DateTime Timestamp { get; }

        public bool Success { get; }

        public bool HasChanges { get; }

        /// <summary>
        /// Human-readable status/result text. On success this is the change summary;
        /// on failure this is the error message.
        /// </summary>
        public string Summary { get; }

        public int CharacterCount { get; }

        public string? ErrorMessage { get; }

        private MonitorCheckResult(DateTime timestamp, bool success, bool hasChanges, string summary, int characterCount, string? errorMessage)
        {
            Timestamp = timestamp;
            Success = success;
            HasChanges = hasChanges;
            Summary = summary;
            CharacterCount = characterCount;
            ErrorMessage = errorMessage;
        }

        public static MonitorCheckResult Successful(DateTime timestamp, bool hasChanges, string summary, int characterCount) =>
            new(timestamp, true, hasChanges, summary, characterCount, null);

        public static MonitorCheckResult Failed(DateTime timestamp, string errorMessage) =>
            new(timestamp, false, false, errorMessage, 0, errorMessage);
    }
}
