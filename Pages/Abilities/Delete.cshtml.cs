using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Abilities;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Ability Ability { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ability = await db.Abilities.AsNoTracking().FirstOrDefaultAsync(a => a.AbilityId == id);
        if (ability is null) return MissingRecord("Ability");
        Ability = ability;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ability = await db.Abilities.FindAsync(id);
        if (ability is null) return MissingRecord("Ability");

        db.Abilities.Remove(ability);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError($"\"{ability.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash($"Ability \"{ability.Name}\" was deleted.");
        return RedirectToPage("Index");
    }
}
