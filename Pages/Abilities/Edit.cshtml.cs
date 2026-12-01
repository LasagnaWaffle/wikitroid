using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Abilities;

public class EditModel(WikitroidContext db) : HudPageModel
{
    public Ability Ability { get; set; } = default!;
    public string OriginalName { get; private set; } = string.Empty;
    public List<string> Types { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ability = await db.Abilities.AsNoTracking().FirstOrDefaultAsync(a => a.AbilityId == id);
        if (ability is null) return MissingRecord("Ability");
        Ability = ability;
        OriginalName = ability.Name;
        await LoadTypesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ability = await db.Abilities.FindAsync(id);
        if (ability is null) return MissingRecord("Ability");
        Ability = ability;
        OriginalName = ability.Name;
        await LoadTypesAsync();

        if (!await TryUpdateModelAsync(ability, nameof(Ability), a => a.Name, a => a.Type))
        {
            return Page();
        }

        ability.Name = ability.Name.Trim();
        ability.Type = ability.Type.Trim();
        if (await db.Abilities.AnyAsync(a => a.Name == ability.Name && a.AbilityId != id))
        {
            ModelState.AddModelError("Ability.Name", $"Another ability is already named \"{ability.Name}\".");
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

        Flash($"Ability \"{ability.Name}\" was updated.");
        return RedirectToPage("Details", new { id });
    }

    private async Task LoadTypesAsync() =>
        Types = await db.Abilities.AsNoTracking().Select(a => a.Type).Distinct().OrderBy(t => t).ToListAsync();
}
