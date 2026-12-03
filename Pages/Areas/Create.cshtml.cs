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
    public HashSet<int> SelectedPlanets { get; private set; } = [];

    public async Task OnGetAsync(int? planet)
    {
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        if (planet is int planetId) SelectedPlanets.Add(planetId);
    }

    public async Task<IActionResult> OnPostAsync(int[]? selectedPlanets)
    {
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        SelectedPlanets = (selectedPlanets ?? []).Where(id => Planets.Any(p => p.PlanetId == id)).ToHashSet();

        var area = new Area();
        Area = area;
        if (!await TryUpdateModelAsync(area, nameof(Area), a => a.Name))
        {
            return Page();
        }

        area.Name = area.Name.Trim();
        if (await db.Areas.AnyAsync(a => a.Name == area.Name))
        {
            ModelState.AddModelError("Area.Name", $"An area named \"{area.Name}\" is already charted. Link it to more planets from its edit page instead.");
            return Page();
        }

        foreach (var planetId in SelectedPlanets)
        {
            area.PlanetAreas.Add(new PlanetArea { PlanetId = planetId });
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

        Flash($"Area \"{area.Name}\" was charted on {SelectedPlanets.Count} planet(s).");
        return RedirectToPage("Details", new { id = area.AreaId });
    }
}
