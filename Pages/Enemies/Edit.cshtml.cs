using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Enemies;

public class EditModel(WikitroidContext db) : HudPageModel
{
    public Enemy Enemy { get; set; } = default!;
    public string OriginalName { get; private set; } = string.Empty;
    public List<string> SpeciesOptions { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var enemy = await db.Enemies.AsNoTracking().FirstOrDefaultAsync(e => e.EnemyId == id);
        if (enemy is null) return MissingRecord("Enemy");
        Enemy = enemy;
        OriginalName = enemy.Name;
        await LoadSpeciesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var enemy = await db.Enemies.FindAsync(id);
        if (enemy is null) return MissingRecord("Enemy");
        Enemy = enemy;
        OriginalName = enemy.Name;
        await LoadSpeciesAsync();

        if (!await TryUpdateModelAsync(enemy, nameof(Enemy), e => e.Name, e => e.Species))
        {
            return Page();
        }

        enemy.Name = enemy.Name.Trim();
        enemy.Species = enemy.Species.Trim();
        if (await db.Enemies.AnyAsync(e => e.Name == enemy.Name && e.EnemyId != id))
        {
            ModelState.AddModelError("Enemy.Name", $"Another enemy is already named \"{enemy.Name}\".");
            return Page();
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"Enemy \"{enemy.Name}\" was updated.");
        return RedirectToPage("Details", new { id });
    }

    private async Task LoadSpeciesAsync() =>
        SpeciesOptions = await db.Enemies.AsNoTracking().Select(e => e.Species).Distinct().OrderBy(s => s).ToListAsync();
}
