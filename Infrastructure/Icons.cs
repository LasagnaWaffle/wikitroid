using Microsoft.AspNetCore.Html;

namespace Wikitroid.Infrastructure;

/// <summary>Original line icons drawn on a 24x24 grid, coloured with currentColor.</summary>
public static class Icons
{
    private static readonly Dictionary<string, string> Paths = new()
    {
        ["home"] = "<path d=\"M12 2 21 7v10l-9 5-9-5V7z\"/><circle cx=\"12\" cy=\"12\" r=\"3\"/><path d=\"M12 2v4M21 17l-3.5-2M3 17l3.5-2\"/>",
        ["logbook"] = "<rect x=\"4\" y=\"3\" width=\"16\" height=\"18\" rx=\"1\"/><path d=\"M8 3v18M11 8h6M11 12h6M11 16h4\"/>",
        ["arsenal"] = "<path d=\"M13 2 5 13h6l-1 9 8-11h-6z\"/>",
        ["starmap"] = "<circle cx=\"12\" cy=\"12\" r=\"5\"/><ellipse cx=\"12\" cy=\"12\" rx=\"10\" ry=\"3.5\" transform=\"rotate(-20 12 12)\"/><path d=\"M19 3.5v2M18 4.5h2\"/>",
        ["area"] = "<path d=\"M3 6l6-3 6 3 6-3v15l-6 3-6-3-6 3z\"/><path d=\"M9 3v15M15 6v15\"/>",
        ["bestiary"] = "<path d=\"M4 12a8 7 0 0 1 16 0z\"/><circle cx=\"9\" cy=\"9\" r=\"1.2\"/><circle cx=\"15\" cy=\"9\" r=\"1.2\"/><path d=\"M7 12c0 3-2 4-2 7M12 12v8M17 12c0 3 2 4 2 7\"/>",
        ["threats"] = "<path d=\"M12 3 22 20H2z\"/><path d=\"M12 9v5\"/><circle cx=\"12\" cy=\"17\" r=\".6\" fill=\"currentColor\"/>",
        ["personnel"] = "<circle cx=\"12\" cy=\"8\" r=\"4.5\"/><path d=\"M9 7.5h6\"/><path d=\"M4 21c.8-4.5 4-7 8-7s7.2 2.5 8 7\"/>",
        ["hardware"] = "<rect x=\"2\" y=\"7\" width=\"20\" height=\"11\" rx=\"4\"/><path d=\"M7 10.5v4M5 12.5h4\"/><circle cx=\"16\" cy=\"11.5\" r=\"1\"/><circle cx=\"18\" cy=\"14\" r=\"1\"/>",
        ["bossdb"] = "<ellipse cx=\"12\" cy=\"5\" rx=\"8\" ry=\"3\"/><path d=\"M4 5v14c0 1.7 3.6 3 8 3s8-1.3 8-3V5M4 12c0 1.7 3.6 3 8 3s8-1.3 8-3\"/>",
        ["scanner"] = "<circle cx=\"12\" cy=\"12\" r=\"9\"/><circle cx=\"12\" cy=\"12\" r=\"5\"/><path d=\"M12 12 18.5 5.5\"/><circle cx=\"15.5\" cy=\"15\" r=\"1\" fill=\"currentColor\"/>",
        ["search"] = "<circle cx=\"11\" cy=\"11\" r=\"6.5\"/><path d=\"m16 16 5 5\"/>",
        ["plus"] = "<path d=\"M12 5v14M5 12h14\"/>",
        ["edit"] = "<path d=\"M4 20h4L19 9l-4-4L4 16z\"/><path d=\"m13.5 6.5 4 4\"/>",
        ["trash"] = "<path d=\"M4 7h16M9 7V4h6v3M6 7l1 13h10l1-13\"/>",
        ["view"] = "<path d=\"M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12z\"/><circle cx=\"12\" cy=\"12\" r=\"3\"/>",
        ["back"] = "<path d=\"M10 6l-6 6 6 6M4 12h16\"/>",
        ["link"] = "<path d=\"M10 14a4 4 0 0 0 5.7 0l3-3a4 4 0 0 0-5.7-5.7l-1 1M14 10a4 4 0 0 0-5.7 0l-3 3a4 4 0 0 0 5.7 5.7l1-1\"/>",
    };

    public static IHtmlContent Get(string name, string cssClass = "icon") =>
        new HtmlString(
            $"<svg class=\"{cssClass}\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.7\" " +
            $"stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\">" +
            $"{(Paths.TryGetValue(name, out var path) ? path : Paths["home"])}</svg>");
}
