using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Games;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Game Game { get; private set; } = default!;
    public int PlatformLinks { get; private set; }
    public int CharacterLinks { get; private set; }
    public int BossLinks { get; private set; }
    public int TotalLinks => PlatformLinks + CharacterLinks + BossLinks;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var game = await db.Games.AsNoTracking().FirstOrDefaultAsync(g => g.GameId == id);
        if (game is null) return MissingRecord("Game");
        Game = game;
        PlatformLinks = await db.GamePlatforms.CountAsync(x => x.GameId == id);
        CharacterLinks = await db.GameCharacters.CountAsync(x => x.GameId == id);
        BossLinks = await db.GameBosses.CountAsync(x => x.GameId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, bool removeLinks)
    {
        var game = await db.Games.FindAsync(id);
        if (game is null) return MissingRecord("Game");

        var removedLinks = 0;
        if (removeLinks)
        {
            var platforms = await db.GamePlatforms.Where(x => x.GameId == id).ToListAsync();
            var characters = await db.GameCharacters.Where(x => x.GameId == id).ToListAsync();
            var bosses = await db.GameBosses.Where(x => x.GameId == id).ToListAsync();
            db.GamePlatforms.RemoveRange(platforms);
            db.GameCharacters.RemoveRange(characters);
            db.GameBosses.RemoveRange(bosses);
            removedLinks = platforms.Count + characters.Count + bosses.Count;
        }

        db.Games.Remove(game);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError($"\"{game.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash(removedLinks > 0
            ? $"\"{game.Name}\" and its {removedLinks} relationship links were deleted."
            : $"\"{game.Name}\" was deleted from the logbook.");
        return RedirectToPage("Index");
    }
}
