using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Enemies;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Enemy Enemy { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var enemy = await db.Enemies.AsNoTracking().FirstOrDefaultAsync(e => e.EnemyId == id);
        if (enemy is null) return MissingRecord("Enemy");
        Enemy = enemy;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var enemy = await db.Enemies.FindAsync(id);
        if (enemy is null) return MissingRecord("Enemy");

        db.Enemies.Remove(enemy);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError($"\"{enemy.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash($"Enemy \"{enemy.Name}\" was deleted from the bestiary.");
        return RedirectToPage("Index");
    }
}
