namespace BetterBarriersMonitor.Models
{
    /// <summary>
    /// Represents the result of comparing two versions of website text.
    /// </summary>
    public sealed class ChangeDetectionResult
    {
        public bool HasChanges { get; }

        public string Summary { get; }

        public ChangeDetectionResult(bool hasChanges, string summary)
        {
            HasChanges = hasChanges;
            Summary = summary;
        }
    }
}
