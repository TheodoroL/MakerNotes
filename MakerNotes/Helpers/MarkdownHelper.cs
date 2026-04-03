using System.Text.RegularExpressions;
using Markdig;

namespace MakerNotes.Helpers;

public static class MarkdownHelper
{
    public static string ToPlainText(string text)
    {
        // Converta Markdown para HTML
        var html = Markdown.ToHtml(text);

        // Remova as tags HTML para obter o texto puro
        var plainText = Regex.Replace(html, "<.*?>", string.Empty);

        // Decodifique entidades HTML e remova espaços extras
        return System.Net.WebUtility.HtmlDecode(text).Trim();
    }

    public static string ToHtml(string text)
    {
        return Markdown.ToHtml(text);
    }
}
