using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Enemies;

public class CreateModel(WikitroidContext db) : HudPageModel
{
    public Enemy Enemy { get; set; } = new();
    public List<string> SpeciesOptions { get; private set; } = [];

    public async Task OnGetAsync() => await LoadSpeciesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadSpeciesAsync();
        var enemy = new Enemy();
        Enemy = enemy;
        if (!await TryUpdateModelAsync(enemy, nameof(Enemy), e => e.Name, e => e.Species))
        {
            return Page();
        }

        enemy.Name = enemy.Name.Trim();
        enemy.Species = enemy.Species.Trim();
        if (await db.Enemies.AnyAsync(e => e.Name == enemy.Name))
        {
            ModelState.AddModelError("Enemy.Name", $"An enemy named \"{enemy.Name}\" is already in the bestiary.");
            return Page();
        }

        db.Enemies.Add(enemy);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"Enemy \"{enemy.Name}\" was added to the bestiary.");
        return RedirectToPage("Details", new { id = enemy.EnemyId });
    }

    private async Task LoadSpeciesAsync() =>
        SpeciesOptions = await db.Enemies.AsNoTracking().Select(e => e.Species).Distinct().OrderBy(s => s).ToListAsync();
}
