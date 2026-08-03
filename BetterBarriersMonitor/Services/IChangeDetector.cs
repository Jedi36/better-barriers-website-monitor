using BetterBarriersMonitor.Models;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Compares two versions of website text and reports whether they differ.
    /// </summary>
    public interface IChangeDetector
    {
        /// <summary>
        /// Compares <paramref name="currentText"/> against <paramref name="previousText"/>.
        /// A <see langword="null"/> <paramref name="previousText"/> means no baseline exists yet.
        /// </summary>
        ChangeDetectionResult Compare(string? previousText, string currentText);
    }
}
