using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Planets;

public class EditModel(WikitroidContext db) : HudPageModel
{
    public Planet Planet { get; set; } = default!;
    public string OriginalName { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var planet = await db.Planets.AsNoTracking().FirstOrDefaultAsync(p => p.PlanetId == id);
        if (planet is null) return MissingRecord("Planet");
        Planet = planet;
        OriginalName = planet.Name;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var planet = await db.Planets.FindAsync(id);
        if (planet is null) return MissingRecord("Planet");
        Planet = planet;
        OriginalName = planet.Name;

        if (!await TryUpdateModelAsync(planet, nameof(Planet), p => p.Name))
        {
            return Page();
        }

        planet.Name = planet.Name.Trim();
        if (await db.Planets.AnyAsync(p => p.Name == planet.Name && p.PlanetId != id))
        {
            ModelState.AddModelError("Planet.Name", $"Another planet is already named \"{planet.Name}\".");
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

        Flash($"Planet \"{planet.Name}\" was updated.");
        return RedirectToPage("Details", new { id });
    }
}
