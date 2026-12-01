using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Abilities;

public class CreateModel(WikitroidContext db) : HudPageModel
{
    public Ability Ability { get; set; } = new();
    public List<string> Types { get; private set; } = [];

    public async Task OnGetAsync() => await LoadTypesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadTypesAsync();
        var ability = new Ability();
        Ability = ability;
        if (!await TryUpdateModelAsync(ability, nameof(Ability), a => a.Name, a => a.Type))
        {
            return Page();
        }

        ability.Name = ability.Name.Trim();
        ability.Type = ability.Type.Trim();
        if (await db.Abilities.AnyAsync(a => a.Name == ability.Name))
        {
            ModelState.AddModelError("Ability.Name", $"An ability named \"{ability.Name}\" is already in the arsenal.");
            return Page();
        }

        db.Abilities.Add(ability);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"Ability \"{ability.Name}\" was added to the arsenal.");
        return RedirectToPage("Details", new { id = ability.AbilityId });
    }

    private async Task LoadTypesAsync() =>
        Types = await db.Abilities.AsNoTracking().Select(a => a.Type).Distinct().OrderBy(t => t).ToListAsync();
}
