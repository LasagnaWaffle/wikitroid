using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Bosses;

public class CreateModel(WikitroidContext db) : HudPageModel
{
    public Boss Boss { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var boss = new Boss();
        Boss = boss;
        if (!await TryUpdateModelAsync(boss, nameof(Boss), b => b.Name))
        {
            return Page();
        }

        boss.Name = boss.Name.Trim();
        if (await db.Bosses.AnyAsync(b => b.Name == boss.Name))
        {
            ModelState.AddModelError("Boss.Name", $"A boss named \"{boss.Name}\" is already on the threat list.");
            return Page();
        }

        db.Bosses.Add(boss);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"Boss \"{boss.Name}\" was added. Link it to games from a game's details page.");
        return RedirectToPage("Details", new { id = boss.BossId });
    }
}
