using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Areas;

public class EditModel(WikitroidContext db) : HudPageModel
{
    public Area Area { get; set; } = default!;
    public string OriginalName { get; private set; } = string.Empty;
    public List<Planet> Planets { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var area = await db.Areas.AsNoTracking().FirstOrDefaultAsync(a => a.AreaId == id);
        if (area is null) return MissingRecord("Area");
        Area = area;
        OriginalName = area.Name;
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var area = await db.Areas.FindAsync(id);
        if (area is null) return MissingRecord("Area");
        Area = area;
        OriginalName = area.Name;
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();

        if (!await TryUpdateModelAsync(area, nameof(Area), a => a.Name, a => a.PlanetId))
        {
            return Page();
        }

        area.Name = area.Name.Trim();
        var planet = Planets.FirstOrDefault(p => p.PlanetId == area.PlanetId);
        if (planet is null)
        {
            ModelState.AddModelError("Area.PlanetId", "That planet no longer exists. Choose another.");
            return Page();
        }
        if (await db.Areas.AnyAsync(a => a.PlanetId == area.PlanetId && a.Name == area.Name && a.AreaId != id))
        {
            ModelState.AddModelError("Area.Name", $"{planet.Name} already has an area named \"{area.Name}\".");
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

        Flash($"Area \"{area.Name}\" was updated.");
        return RedirectToPage("Details", new { id });
    }
}
