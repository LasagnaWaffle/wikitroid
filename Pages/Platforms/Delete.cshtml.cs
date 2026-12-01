using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Platforms;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Platform Platform { get; private set; } = default!;
    public int GameLinks { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var platform = await db.Platforms.AsNoTracking().FirstOrDefaultAsync(p => p.PlatformId == id);
        if (platform is null) return MissingRecord("Platform");
        Platform = platform;
        GameLinks = await db.GamePlatforms.CountAsync(x => x.PlatformId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, bool removeLinks)
    {
        var platform = await db.Platforms.FindAsync(id);
        if (platform is null) return MissingRecord("Platform");

        var removedLinks = 0;
        if (removeLinks)
        {
            var links = await db.GamePlatforms.Where(x => x.PlatformId == id).ToListAsync();
            db.GamePlatforms.RemoveRange(links);
            removedLinks = links.Count;
        }

        db.Platforms.Remove(platform);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError($"\"{platform.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash(removedLinks > 0
            ? $"Platform \"{platform.Name}\" and its {removedLinks} game links were deleted."
            : $"Platform \"{platform.Name}\" was deleted.");
        return RedirectToPage("Index");
    }
}
