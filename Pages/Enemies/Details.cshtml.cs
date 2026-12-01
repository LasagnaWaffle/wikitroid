using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Enemies;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Enemy Enemy { get; private set; } = default!;
    public List<Enemy> SameSpecies { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var enemy = await db.Enemies.AsNoTracking().FirstOrDefaultAsync(e => e.EnemyId == id);
        if (enemy is null) return MissingRecord("Enemy");
        Enemy = enemy;
        SameSpecies = await db.Enemies.AsNoTracking()
            .Where(e => e.Species == enemy.Species && e.EnemyId != id)
            .OrderBy(e => e.Name)
            .ToListAsync();
        return Page();
    }
}
