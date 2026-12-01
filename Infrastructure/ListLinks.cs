using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Wikitroid.Infrastructure;

public static class ListLinks
{
    /// <summary>Current path and query string with some keys replaced (null or empty removes the key).</summary>
    public static string WithQuery(this HttpRequest request, params (string Key, string? Value)[] changes)
    {
        var values = request.Query
            .Where(kv => !string.IsNullOrEmpty(kv.Value))
            .ToDictionary(kv => kv.Key, kv => kv.Value.ToString(), StringComparer.OrdinalIgnoreCase);

        foreach (var (key, value) in changes)
        {
            if (string.IsNullOrEmpty(value)) values.Remove(key);
            else values[key] = value;
        }

        var query = QueryString.Create(values.Select(kv => new KeyValuePair<string, string?>(kv.Key, kv.Value)));
        return request.PathBase + request.Path + query;
    }

    /// <summary>Column header link that toggles between ascending ("key") and descending ("key_desc").</summary>
    public static IHtmlContent SortLink(this IHtmlHelper html, string label, string key, string defaultSort = "name")
    {
        var request = html.ViewContext.HttpContext.Request;
        var current = request.Query["sort"].ToString();
        if (string.IsNullOrEmpty(current)) current = defaultSort;

        var ascending = current == key;
        var descending = current == key + "_desc";
        var href = request.WithQuery(("sort", ascending ? key + "_desc" : key), ("pg", null));
        var state = ascending ? " sort-asc" : descending ? " sort-desc" : "";
        var hint = ascending ? "sorted ascending, activate to sort descending"
                 : descending ? "sorted descending, activate to sort ascending"
                 : "activate to sort";

        var encoder = HtmlEncoder.Default;
        return new HtmlString(
            $"<a class=\"sort-link{state}\" href=\"{encoder.Encode(href)}\" aria-label=\"{encoder.Encode(label)}, {hint}\">" +
            $"{encoder.Encode(label)}<span class=\"sort-ind\" aria-hidden=\"true\"></span></a>");
    }
}
