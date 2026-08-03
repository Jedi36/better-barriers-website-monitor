namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Extracts human-visible text from raw HTML.
    /// </summary>
    public interface IHtmlTextExtractor
    {
        /// <summary>
        /// Returns only the visible text of the page: tags, scripts, styles, and hidden elements are ignored.
        /// </summary>
        string ExtractVisibleText(string html);
    }
}
