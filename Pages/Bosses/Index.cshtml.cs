using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;

namespace Wikitroid.Pages.Bosses;

public class IndexModel(WikitroidContext db) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<BossRow> Bosses { get; private set; } = default!;
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search);

    public record BossRow(int BossId, string Name, int Games, int? MaxHealth);

    public async Task OnGetAsync()
    {
        var query = db.Bosses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(b => b.Name.Contains(term));
        }

        query = Sort switch
        {
            "name_desc" => query.OrderByDescending(b => b.Name),
            "games" => query.OrderBy(b => b.GameBosses.Count).ThenBy(b => b.Name),
            "games_desc" => query.OrderByDescending(b => b.GameBosses.Count).ThenBy(b => b.Name),
            "health" => query.OrderBy(b => b.GameBosses.Max(gb => (int?)gb.Health)).ThenBy(b => b.Name),
            "health_desc" => query.OrderByDescending(b => b.GameBosses.Max(gb => (int?)gb.Health)).ThenBy(b => b.Name),
            _ => query.OrderBy(b => b.Name),
        };

        Bosses = await PaginatedList<BossRow>.CreateAsync(
            query.Select(b => new BossRow(b.BossId, b.Name, b.GameBosses.Count, b.GameBosses.Max(gb => (int?)gb.Health))),
            PageNumber);
    }
}
