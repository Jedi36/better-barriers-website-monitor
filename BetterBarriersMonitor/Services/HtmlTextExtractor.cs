using System.Text;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace BetterBarriersMonitor.Services
{
    /// <summary>
    /// Extracts human-visible text from raw HTML using HtmlAgilityPack, ignoring markup, scripts,
    /// styles, and elements hidden via attributes or inline styles.
    /// </summary>
    public sealed class HtmlTextExtractor : IHtmlTextExtractor
    {
        private static readonly HashSet<string> ExcludedTags = new(StringComparer.OrdinalIgnoreCase)
        {
            "script", "style", "noscript", "head", "template", "svg", "iframe"
        };

        private static readonly HashSet<string> BlockLevelTags = new(StringComparer.OrdinalIgnoreCase)
        {
            "p", "div", "br", "li", "h1", "h2", "h3", "h4", "h5", "h6",
            "tr", "section", "article", "header", "footer", "nav", "ul", "ol"
        };

        public string ExtractVisibleText(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return string.Empty;
            }

            var document = new HtmlDocument();
            document.LoadHtml(html);

            var builder = new StringBuilder();
            AppendVisibleText(document.DocumentNode, builder);

            var collapsed = Regex.Replace(builder.ToString(), @"[ \t]+", " ");
            collapsed = Regex.Replace(collapsed, @"[ \t]*\n[ \t]*", "\n");
            collapsed = Regex.Replace(collapsed, @"\n{2,}", "\n");
            return collapsed.Trim();
        }

        private static void AppendVisibleText(HtmlNode node, StringBuilder builder)
        {
            foreach (var child in node.ChildNodes)
            {
                switch (child.NodeType)
                {
                    case HtmlNodeType.Text:
                        var text = HtmlEntity.DeEntitize(child.InnerText);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            builder.Append(text.Trim()).Append(' ');
                        }

                        break;

                    case HtmlNodeType.Element:
                        if (ExcludedTags.Contains(child.Name) || IsHidden(child))
                        {
                            break;
                        }

                        AppendVisibleText(child, builder);

                        if (BlockLevelTags.Contains(child.Name))
                        {
                            builder.Append('\n');
                        }

                        break;
                }
            }
        }

        private static bool IsHidden(HtmlNode element)
        {
            if (element.Attributes["hidden"] is not null)
            {
                return true;
            }

            if (string.Equals(element.GetAttributeValue("aria-hidden", string.Empty), "true", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(element.GetAttributeValue("type", string.Empty), "hidden", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var style = element.GetAttributeValue("style", string.Empty);
            return style.Contains("display:none", StringComparison.OrdinalIgnoreCase)
                || style.Contains("display: none", StringComparison.OrdinalIgnoreCase)
                || style.Contains("visibility:hidden", StringComparison.OrdinalIgnoreCase)
                || style.Contains("visibility: hidden", StringComparison.OrdinalIgnoreCase);
        }
    }
}
