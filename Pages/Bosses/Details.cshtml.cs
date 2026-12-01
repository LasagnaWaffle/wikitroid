using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Bosses;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Boss Boss { get; private set; } = default!;
    public List<Appearance> Appearances { get; private set; } = [];

    public record Appearance(int GameId, string GameName, int ReleaseYear, int Health);

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var boss = await db.Bosses.AsNoTracking().FirstOrDefaultAsync(b => b.BossId == id);
        if (boss is null) return MissingRecord("Boss");
        Boss = boss;
        Appearances = await db.GameBosses.AsNoTracking()
            .Where(gb => gb.BossId == id)
            .OrderBy(gb => gb.Game!.ReleaseYear).ThenBy(gb => gb.Game!.Name)
            .Select(gb => new Appearance(gb.GameId, gb.Game!.Name, gb.Game.ReleaseYear, gb.Health))
            .ToListAsync();
        return Page();
    }
}
