using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Platforms;

public class CreateModel(WikitroidContext db) : HudPageModel
{
    public Platform Platform { get; set; } = new() { ReleaseYear = DateTime.Today.Year };

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var platform = new Platform();
        Platform = platform;
        if (!await TryUpdateModelAsync(platform, nameof(Platform), p => p.Name, p => p.ReleaseYear))
        {
            return Page();
        }

        platform.Name = platform.Name.Trim();
        if (await db.Platforms.AnyAsync(p => p.Name == platform.Name))
        {
            ModelState.AddModelError("Platform.Name", $"A platform named \"{platform.Name}\" already exists.");
            return Page();
        }

        db.Platforms.Add(platform);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"Platform \"{platform.Name}\" was added.");
        return RedirectToPage("Details", new { id = platform.PlatformId });
    }
}
