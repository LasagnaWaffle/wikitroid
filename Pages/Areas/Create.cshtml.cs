using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Areas;

public class CreateModel(WikitroidContext db) : HudPageModel
{
    public Area Area { get; set; } = new();
    public List<Planet> Planets { get; private set; } = [];

    public async Task OnGetAsync(int? planet)
    {
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        if (planet is int planetId) Area.PlanetId = planetId;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        var area = new Area();
        Area = area;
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
        if (await db.Areas.AnyAsync(a => a.PlanetId == area.PlanetId && a.Name == area.Name))
        {
            ModelState.AddModelError("Area.Name", $"{planet.Name} already has an area named \"{area.Name}\".");
            return Page();
        }

        db.Areas.Add(area);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"Area \"{area.Name}\" was charted on {planet.Name}.");
        return RedirectToPage("Details", new { id = area.AreaId });
    }
}
