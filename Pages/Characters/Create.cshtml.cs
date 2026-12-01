using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Characters;

public class CreateModel(WikitroidContext db) : HudPageModel
{
    public Character Character { get; set; } = new();
    public List<string> SpeciesOptions { get; private set; } = [];

    public async Task OnGetAsync() => await LoadSpeciesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadSpeciesAsync();
        var character = new Character();
        Character = character;
        if (!await TryUpdateModelAsync(character, nameof(Character), c => c.Name, c => c.Species))
        {
            return Page();
        }

        character.Name = character.Name.Trim();
        character.Species = character.Species.Trim();
        if (await db.Characters.AnyAsync(c => c.Name == character.Name))
        {
            ModelState.AddModelError("Character.Name", $"A character named \"{character.Name}\" is already on file.");
            return Page();
        }

        db.Characters.Add(character);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"Character \"{character.Name}\" was added to personnel.");
        return RedirectToPage("Details", new { id = character.CharacterId });
    }

    private async Task LoadSpeciesAsync() =>
        SpeciesOptions = await db.Characters.AsNoTracking().Select(c => c.Species).Distinct().OrderBy(s => s).ToListAsync();
}
