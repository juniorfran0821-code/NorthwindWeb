using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace NorthwindWeb.Services;

public interface IEmailTemplateRenderer
{
    Task<string> RenderAsync(
        string title,
        string message,
        IEnumerable<KeyValuePair<string, string?>> details);
}

public sealed class EmailTemplateRenderer : IEmailTemplateRenderer
{
    private static readonly Regex Placeholder =
        new(@"\{\{(\w+)\}\}", RegexOptions.Compiled);

    private readonly string _templatePath;

    public EmailTemplateRenderer(IWebHostEnvironment env)
    {
        _templatePath = Path.Combine(
            env.ContentRootPath, "Templates", "Email", "Notification.html");
    }

    public async Task<string> RenderAsync(
        string title,
        string message,
        IEnumerable<KeyValuePair<string, string?>> details)
    {
        var template = await File.ReadAllTextAsync(_templatePath);

        var rows = new StringBuilder();
        foreach (var item in details)
        {
            rows.Append("<tr><td style=\"padding:8px 12px;border-bottom:1px solid #e5e7eb;color:#6b7280;font-size:14px;width:40%;\">")
                .Append(WebUtility.HtmlEncode(item.Key))
                .Append("</td><td style=\"padding:8px 12px;border-bottom:1px solid #e5e7eb;color:#111827;font-size:14px;\">")
                .Append(WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(item.Value) ? "-" : item.Value))
                .Append("</td></tr>");
        }

        var values = new Dictionary<string, string>
        {
            ["AppName"] = "Northwind",
            ["Title"] = WebUtility.HtmlEncode(title),
            ["Message"] = WebUtility.HtmlEncode(message),
            ["Rows"] = rows.ToString(),
            ["GeneratedAt"] = DateTime.Now.ToString(
                "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)
        };

        return Placeholder.Replace(template, m =>
            values.TryGetValue(m.Groups[1].Value, out var v) ? v : m.Value);
    }
}