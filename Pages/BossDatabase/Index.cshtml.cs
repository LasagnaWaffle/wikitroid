using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.BossDatabase;

/// <summary>Read-only report over the GameBossView database view.</summary>
public class IndexModel(WikitroidContext db) : PageModel
{
    public const string DefaultSort = "health_desc";

    [BindProperty(SupportsGet = true, Name = "game")] public string? Game { get; set; }
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "minHealth")] public int? MinHealth { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<GameBossView> Rows { get; private set; } = default!;
    public List<string> Games { get; private set; } = [];
    public int MatchMaxHealth { get; private set; }
    public double MatchAverageHealth { get; private set; }
    public bool IsFiltered => !string.IsNullOrEmpty(Game) || !string.IsNullOrWhiteSpace(Search) || MinHealth is not null;

    public async Task OnGetAsync()
    {
        Games = await db.GameBossView.AsNoTracking()
            .GroupBy(v => new { v.GameName, v.ReleaseYear })
            .OrderBy(g => g.Key.ReleaseYear).ThenBy(g => g.Key.GameName)
            .Select(g => g.Key.GameName)
            .ToListAsync();

        var query = db.GameBossView.AsNoTracking();
        if (!string.IsNullOrEmpty(Game))
        {
            query = query.Where(v => v.GameName == Game);
        }
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(v => v.BossName.Contains(term));
        }
        if (MinHealth is int min)
        {
            query = query.Where(v => v.Health >= min);
        }

        if (await query.AnyAsync())
        {
            MatchMaxHealth = await query.MaxAsync(v => v.Health);
            MatchAverageHealth = await query.AverageAsync(v => v.Health);
        }

        query = (Sort ?? DefaultSort) switch
        {
            "health" => query.OrderBy(v => v.Health).ThenBy(v => v.BossName),
            "boss" => query.OrderBy(v => v.BossName).ThenBy(v => v.ReleaseYear),
            "boss_desc" => query.OrderByDescending(v => v.BossName).ThenBy(v => v.ReleaseYear),
            "game" => query.OrderBy(v => v.GameName).ThenByDescending(v => v.Health),
            "game_desc" => query.OrderByDescending(v => v.GameName).ThenByDescending(v => v.Health),
            "year" => query.OrderBy(v => v.ReleaseYear).ThenBy(v => v.GameName).ThenByDescending(v => v.Health),
            "year_desc" => query.OrderByDescending(v => v.ReleaseYear).ThenBy(v => v.GameName).ThenByDescending(v => v.Health),
            _ => query.OrderByDescending(v => v.Health).ThenBy(v => v.BossName),
        };

        Rows = await PaginatedList<GameBossView>.CreateAsync(query, PageNumber, pageSize: 15);
    }
}
