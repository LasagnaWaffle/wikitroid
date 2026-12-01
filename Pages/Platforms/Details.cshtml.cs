using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Platforms;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Platform Platform { get; private set; } = default!;
    public List<Game> Games { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var platform = await db.Platforms.AsNoTracking().FirstOrDefaultAsync(p => p.PlatformId == id);
        if (platform is null) return MissingRecord("Platform");
        Platform = platform;
        Games = await db.GamePlatforms.AsNoTracking()
            .Where(gp => gp.PlatformId == id)
            .Select(gp => gp.Game!)
            .OrderBy(g => g.ReleaseYear).ThenBy(g => g.Name)
            .ToListAsync();
        return Page();
    }
}
