using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Planets;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Planet Planet { get; private set; } = default!;
    public int AreaLinks { get; private set; }

    /// <summary>Areas linked only to this planet; they would be left with no planet.</summary>
    public int ExclusiveAreas { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var planet = await db.Planets.AsNoTracking().FirstOrDefaultAsync(p => p.PlanetId == id);
        if (planet is null) return MissingRecord("Planet");
        Planet = planet;
        AreaLinks = await db.PlanetAreas.CountAsync(pa => pa.PlanetId == id);
        ExclusiveAreas = await ExclusiveAreasQuery(id).CountAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, bool deleteExclusiveAreas)
    {
        var planet = await db.Planets.FindAsync(id);
        if (planet is null) return MissingRecord("Planet");

        var deletedAreas = 0;
        if (deleteExclusiveAreas)
        {
            var areas = await ExclusiveAreasQuery(id).ToListAsync();
            db.Areas.RemoveRange(areas);
            deletedAreas = areas.Count;
        }

        // The database cascades the delete to this planet's PlanetArea links.
        db.Planets.Remove(planet);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError($"\"{planet.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash(deletedAreas > 0
            ? $"Planet \"{planet.Name}\" was deleted, along with {deletedAreas} area(s) that were only on it."
            : $"Planet \"{planet.Name}\" was deleted.");
        return RedirectToPage("Index");
    }

    private IQueryable<Area> ExclusiveAreasQuery(int planetId) =>
        db.Areas.Where(a => a.PlanetAreas.Any(pa => pa.PlanetId == planetId)
                         && a.PlanetAreas.All(pa => pa.PlanetId == planetId));
}
