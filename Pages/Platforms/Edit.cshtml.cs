using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Platforms;

public class EditModel(WikitroidContext db) : HudPageModel
{
    public Platform Platform { get; set; } = default!;
    public string OriginalName { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var platform = await db.Platforms.AsNoTracking().FirstOrDefaultAsync(p => p.PlatformId == id);
        if (platform is null) return MissingRecord("Platform");
        Platform = platform;
        OriginalName = platform.Name;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var platform = await db.Platforms.FindAsync(id);
        if (platform is null) return MissingRecord("Platform");
        Platform = platform;
        OriginalName = platform.Name;

        if (!await TryUpdateModelAsync(platform, nameof(Platform), p => p.Name, p => p.ReleaseYear))
        {
            return Page();
        }

        platform.Name = platform.Name.Trim();
        if (await db.Platforms.AnyAsync(p => p.Name == platform.Name && p.PlatformId != id))
        {
            ModelState.AddModelError("Platform.Name", $"Another platform is already named \"{platform.Name}\".");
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

        Flash($"Platform \"{platform.Name}\" was updated.");
        return RedirectToPage("Details", new { id });
    }
}
