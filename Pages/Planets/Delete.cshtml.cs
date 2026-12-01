using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Planets;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Planet Planet { get; private set; } = default!;
    public int AreaCount { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var planet = await db.Planets.AsNoTracking().FirstOrDefaultAsync(p => p.PlanetId == id);
        if (planet is null) return MissingRecord("Planet");
        Planet = planet;
        AreaCount = await db.Areas.CountAsync(a => a.PlanetId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, bool deleteAreas)
    {
        var planet = await db.Planets.FindAsync(id);
        if (planet is null) return MissingRecord("Planet");

        var deletedAreas = 0;
        if (deleteAreas)
        {
            var areas = await db.Areas.Where(a => a.PlanetId == id).ToListAsync();
            db.Areas.RemoveRange(areas);
            deletedAreas = areas.Count;
        }

        db.Planets.Remove(planet);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError(DbErrors.IsForeignKeyViolation(ex)
                ? $"\"{planet.Name}\" was not deleted because it still has areas. Tick the option to delete them too, or move them to another planet first."
                : $"\"{planet.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash(deletedAreas > 0
            ? $"Planet \"{planet.Name}\" and its {deletedAreas} areas were deleted."
            : $"Planet \"{planet.Name}\" was deleted.");
        return RedirectToPage("Index");
    }
}
