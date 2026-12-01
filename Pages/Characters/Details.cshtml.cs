using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Characters;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Character Character { get; private set; } = default!;
    public List<Game> Games { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var character = await db.Characters.AsNoTracking().FirstOrDefaultAsync(c => c.CharacterId == id);
        if (character is null) return MissingRecord("Character");
        Character = character;
        Games = await db.GameCharacters.AsNoTracking()
            .Where(gc => gc.CharacterId == id)
            .Select(gc => gc.Game!)
            .OrderBy(g => g.ReleaseYear).ThenBy(g => g.Name)
            .ToListAsync();
        return Page();
    }
}
