using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Games;

public class EditModel(WikitroidContext db) : HudPageModel
{
    public Game Game { get; set; } = default!;
    public string OriginalName { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var game = await db.Games.AsNoTracking().FirstOrDefaultAsync(g => g.GameId == id);
        if (game is null) return MissingRecord("Game");
        Game = game;
        OriginalName = game.Name;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var game = await db.Games.FindAsync(id);
        if (game is null) return MissingRecord("Game");
        Game = game;
        OriginalName = game.Name;

        if (!await TryUpdateModelAsync(game, nameof(Game), g => g.Name, g => g.ReleaseYear))
        {
            return Page();
        }

        game.Name = game.Name.Trim();
        if (await db.Games.AnyAsync(g => g.Name == game.Name && g.GameId != id))
        {
            ModelState.AddModelError("Game.Name", $"Another game is already named \"{game.Name}\".");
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

        Flash($"\"{game.Name}\" was updated.");
        return RedirectToPage("Details", new { id });
    }
}
