using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Characters;

public class EditModel(WikitroidContext db) : HudPageModel
{
    public Character Character { get; set; } = default!;
    public string OriginalName { get; private set; } = string.Empty;
    public List<string> SpeciesOptions { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var character = await db.Characters.AsNoTracking().FirstOrDefaultAsync(c => c.CharacterId == id);
        if (character is null) return MissingRecord("Character");
        Character = character;
        OriginalName = character.Name;
        await LoadSpeciesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var character = await db.Characters.FindAsync(id);
        if (character is null) return MissingRecord("Character");
        Character = character;
        OriginalName = character.Name;
        await LoadSpeciesAsync();

        if (!await TryUpdateModelAsync(character, nameof(Character), c => c.Name, c => c.Species))
        {
            return Page();
        }

        character.Name = character.Name.Trim();
        character.Species = character.Species.Trim();
        if (await db.Characters.AnyAsync(c => c.Name == character.Name && c.CharacterId != id))
        {
            ModelState.AddModelError("Character.Name", $"Another character is already named \"{character.Name}\".");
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

        Flash($"Character \"{character.Name}\" was updated.");
        return RedirectToPage("Details", new { id });
    }

    private async Task LoadSpeciesAsync() =>
        SpeciesOptions = await db.Characters.AsNoTracking().Select(c => c.Species).Distinct().OrderBy(s => s).ToListAsync();
}
