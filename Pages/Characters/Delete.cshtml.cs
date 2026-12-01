using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Characters;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Character Character { get; private set; } = default!;
    public int GameLinks { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var character = await db.Characters.AsNoTracking().FirstOrDefaultAsync(c => c.CharacterId == id);
        if (character is null) return MissingRecord("Character");
        Character = character;
        GameLinks = await db.GameCharacters.CountAsync(x => x.CharacterId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, bool removeLinks)
    {
        var character = await db.Characters.FindAsync(id);
        if (character is null) return MissingRecord("Character");

        var removedLinks = 0;
        if (removeLinks)
        {
            var links = await db.GameCharacters.Where(x => x.CharacterId == id).ToListAsync();
            db.GameCharacters.RemoveRange(links);
            removedLinks = links.Count;
        }

        db.Characters.Remove(character);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError($"\"{character.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash(removedLinks > 0
            ? $"Character \"{character.Name}\" and their {removedLinks} game links were deleted."
            : $"Character \"{character.Name}\" was deleted.");
        return RedirectToPage("Index");
    }
}
