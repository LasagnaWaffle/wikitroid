using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Models;

namespace Wikitroid.Pages;

public class IndexModel(WikitroidContext db) : PageModel
{
    public TableCounts Counts { get; private set; } = default!;
    public List<Game> RecentGames { get; private set; } = [];
    public int BossEncounters { get; private set; }

    public async Task OnGetAsync()
    {
        Counts = await db.GetCountsAsync();
        RecentGames = await db.Games.AsNoTracking()
            .OrderByDescending(g => g.ReleaseYear).ThenByDescending(g => g.GameId)
            .Take(5)
            .ToListAsync();
        BossEncounters = await db.GameBosses.CountAsync();
    }
}
