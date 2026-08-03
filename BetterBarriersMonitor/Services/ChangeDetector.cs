using System.Text;
using BetterBarriersMonitor.Models;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Compares two versions of website text and produces a human-readable summary of the differences.
    /// </summary>
    public sealed class ChangeDetector : IChangeDetector
    {
        private const int MaxLinesPerSection = 20;

        public ChangeDetectionResult Compare(string? previousText, string currentText)
        {
            if (previousText is null)
            {
                return new ChangeDetectionResult(false, "Baseline established. No previous version was available for comparison.");
            }

            if (string.Equals(previousText.Trim(), currentText.Trim(), StringComparison.Ordinal))
            {
                return new ChangeDetectionResult(false, "No changes detected.");
            }

            var previousLines = SplitLines(previousText);
            var currentLines = SplitLines(currentText);

            var addedLines = currentLines.Except(previousLines).ToList();
            var removedLines = previousLines.Except(currentLines).ToList();

            var summary = new StringBuilder();
            summary.AppendLine("Changes detected.");

            if (addedLines.Count == 0 && removedLines.Count == 0)
            {
                summary.AppendLine("Content changed, but no distinct added or removed lines could be identified (formatting or ordering may have changed).");
            }
            else
            {
                AppendSection(summary, "Added", addedLines, '+');
                AppendSection(summary, "Removed", removedLines, '-');
            }

            return new ChangeDetectionResult(true, summary.ToString().TrimEnd());
        }

        private static List<string> SplitLines(string text) =>
            text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(line => line.Length > 0)
                .ToList();

        private static void AppendSection(StringBuilder summary, string label, List<string> lines, char marker)
        {
            if (lines.Count == 0)
            {
                return;
            }

            summary.AppendLine();
            summary.AppendLine($"{label} ({lines.Count}):");

            foreach (var line in lines.Take(MaxLinesPerSection))
            {
                summary.AppendLine($"  {marker} {line}");
            }

            if (lines.Count > MaxLinesPerSection)
            {
                summary.AppendLine($"  ...and {lines.Count - MaxLinesPerSection} more.");
            }
        }
    }
}
