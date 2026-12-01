using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Bosses;

public class EditModel(WikitroidContext db) : HudPageModel
{
    public Boss Boss { get; set; } = default!;
    public string OriginalName { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var boss = await db.Bosses.AsNoTracking().FirstOrDefaultAsync(b => b.BossId == id);
        if (boss is null) return MissingRecord("Boss");
        Boss = boss;
        OriginalName = boss.Name;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var boss = await db.Bosses.FindAsync(id);
        if (boss is null) return MissingRecord("Boss");
        Boss = boss;
        OriginalName = boss.Name;

        if (!await TryUpdateModelAsync(boss, nameof(Boss), b => b.Name))
        {
            return Page();
        }

        boss.Name = boss.Name.Trim();
        if (await db.Bosses.AnyAsync(b => b.Name == boss.Name && b.BossId != id))
        {
            ModelState.AddModelError("Boss.Name", $"Another boss is already named \"{boss.Name}\".");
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

        Flash($"Boss \"{boss.Name}\" was updated.");
        return RedirectToPage("Details", new { id });
    }
}
