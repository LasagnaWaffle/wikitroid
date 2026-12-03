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
    public HashSet<int> SelectedPlanets { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var area = await db.Areas.AsNoTracking().Include(a => a.PlanetAreas).FirstOrDefaultAsync(a => a.AreaId == id);
        if (area is null) return MissingRecord("Area");
        Area = area;
        OriginalName = area.Name;
        SelectedPlanets = area.PlanetAreas.Select(pa => pa.PlanetId).ToHashSet();
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, int[]? selectedPlanets)
    {
        var area = await db.Areas.Include(a => a.PlanetAreas).FirstOrDefaultAsync(a => a.AreaId == id);
        if (area is null) return MissingRecord("Area");
        Area = area;
        OriginalName = area.Name;
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        SelectedPlanets = (selectedPlanets ?? []).Where(pid => Planets.Any(p => p.PlanetId == pid)).ToHashSet();

        if (!await TryUpdateModelAsync(area, nameof(Area), a => a.Name))
        {
            return Page();
        }

        area.Name = area.Name.Trim();
        if (await db.Areas.AnyAsync(a => a.Name == area.Name && a.AreaId != id))
        {
            ModelState.AddModelError("Area.Name", $"Another area is already named \"{area.Name}\".");
            return Page();
        }

        var current = area.PlanetAreas.Select(pa => pa.PlanetId).ToHashSet();
        db.PlanetAreas.RemoveRange(area.PlanetAreas.Where(pa => !SelectedPlanets.Contains(pa.PlanetId)).ToList());
        db.PlanetAreas.AddRange(SelectedPlanets.Where(pid => !current.Contains(pid))
            .Select(pid => new PlanetArea { PlanetId = pid, AreaId = id }));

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
