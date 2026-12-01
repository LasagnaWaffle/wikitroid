using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Bosses;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Boss Boss { get; private set; } = default!;
    public int GameLinks { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var boss = await db.Bosses.AsNoTracking().FirstOrDefaultAsync(b => b.BossId == id);
        if (boss is null) return MissingRecord("Boss");
        Boss = boss;
        GameLinks = await db.GameBosses.CountAsync(x => x.BossId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, bool removeLinks)
    {
        var boss = await db.Bosses.FindAsync(id);
        if (boss is null) return MissingRecord("Boss");

        var removedLinks = 0;
        if (removeLinks)
        {
            var links = await db.GameBosses.Where(x => x.BossId == id).ToListAsync();
            db.GameBosses.RemoveRange(links);
            removedLinks = links.Count;
        }

        db.Bosses.Remove(boss);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError($"\"{boss.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash(removedLinks > 0
            ? $"Boss \"{boss.Name}\" and its {removedLinks} game encounters were deleted."
            : $"Boss \"{boss.Name}\" was deleted.");
        return RedirectToPage("Index");
    }
}
