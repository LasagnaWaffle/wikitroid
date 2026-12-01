using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Games;

public class CreateModel(WikitroidContext db) : HudPageModel
{
    public Game Game { get; set; } = new() { ReleaseYear = DateTime.Today.Year };

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var game = new Game();
        Game = game;
        if (!await TryUpdateModelAsync(game, nameof(Game), g => g.Name, g => g.ReleaseYear))
        {
            return Page();
        }

        game.Name = game.Name.Trim();
        if (await db.Games.AnyAsync(g => g.Name == game.Name))
        {
            ModelState.AddModelError("Game.Name", $"A game named \"{game.Name}\" is already in the logbook.");
            return Page();
        }

        db.Games.Add(game);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"\"{game.Name}\" was added to the logbook. Link its platforms, characters, and bosses below.");
        return RedirectToPage("Details", new { id = game.GameId });
    }
}
