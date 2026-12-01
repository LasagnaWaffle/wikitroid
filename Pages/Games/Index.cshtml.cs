using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;

namespace Wikitroid.Pages.Games;

public class IndexModel(WikitroidContext db) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "year")] public int? Year { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<GameRow> Games { get; private set; } = default!;
    public List<int> Years { get; private set; } = [];
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search) || Year is not null;

    public record GameRow(int GameId, string Name, int ReleaseYear, int Platforms, int Characters, int Bosses);

    public async Task OnGetAsync()
    {
        Years = await db.Games.AsNoTracking()
            .Select(g => g.ReleaseYear).Distinct().OrderBy(y => y).ToListAsync();

        var query = db.Games.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(g => g.Name.Contains(term));
        }
        if (Year is int year)
        {
            query = query.Where(g => g.ReleaseYear == year);
        }

        query = Sort switch
        {
            "name_desc" => query.OrderByDescending(g => g.Name),
            "year" => query.OrderBy(g => g.ReleaseYear).ThenBy(g => g.Name),
            "year_desc" => query.OrderByDescending(g => g.ReleaseYear).ThenBy(g => g.Name),
            "bosses" => query.OrderBy(g => g.GameBosses.Count).ThenBy(g => g.Name),
            "bosses_desc" => query.OrderByDescending(g => g.GameBosses.Count).ThenBy(g => g.Name),
            _ => query.OrderBy(g => g.Name),
        };

        Games = await PaginatedList<GameRow>.CreateAsync(
            query.Select(g => new GameRow(g.GameId, g.Name, g.ReleaseYear,
                g.GamePlatforms.Count, g.GameCharacters.Count, g.GameBosses.Count)),
            PageNumber);
    }
}
