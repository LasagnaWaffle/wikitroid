using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;

namespace Wikitroid.Pages.Platforms;

public class IndexModel(WikitroidContext db) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<PlatformRow> Platforms { get; private set; } = default!;
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search);

    public record PlatformRow(int PlatformId, string Name, int ReleaseYear, int Games);

    public async Task OnGetAsync()
    {
        var query = db.Platforms.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(p => p.Name.Contains(term));
        }

        query = Sort switch
        {
            "name_desc" => query.OrderByDescending(p => p.Name),
            "year" => query.OrderBy(p => p.ReleaseYear).ThenBy(p => p.Name),
            "year_desc" => query.OrderByDescending(p => p.ReleaseYear).ThenBy(p => p.Name),
            "games" => query.OrderBy(p => p.GamePlatforms.Count).ThenBy(p => p.Name),
            "games_desc" => query.OrderByDescending(p => p.GamePlatforms.Count).ThenBy(p => p.Name),
            _ => query.OrderBy(p => p.Name),
        };

        Platforms = await PaginatedList<PlatformRow>.CreateAsync(
            query.Select(p => new PlatformRow(p.PlatformId, p.Name, p.ReleaseYear, p.GamePlatforms.Count)),
            PageNumber);
    }
}
