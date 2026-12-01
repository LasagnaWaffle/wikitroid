using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Planets;

/// <summary>
/// Area.planetID is required, so an area always belongs to exactly one planet. "Unlinking" an area
/// therefore means relocating it to another planet; areas from other planets can be transferred here.
/// </summary>
public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Planet Planet { get; private set; } = default!;
    public List<Area> Areas { get; private set; } = [];
    public List<Area> OtherAreas { get; private set; } = [];
    public List<Planet> OtherPlanets { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var planet = await db.Planets.AsNoTracking().FirstOrDefaultAsync(p => p.PlanetId == id);
        if (planet is null) return MissingRecord("Planet");
        Planet = planet;

        Areas = await db.Areas.AsNoTracking().Where(a => a.PlanetId == id).OrderBy(a => a.Name).ToListAsync();
        OtherAreas = await db.Areas.AsNoTracking().Include(a => a.Planet)
            .Where(a => a.PlanetId != id)
            .OrderBy(a => a.Planet!.Name).ThenBy(a => a.Name)
            .ToListAsync();
        OtherPlanets = await db.Planets.AsNoTracking().Where(p => p.PlanetId != id).OrderBy(p => p.Name).ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostQuickAddAsync(int id, string? newAreaName)
    {
        var planet = await db.Planets.FindAsync(id);
        if (planet is null) return MissingRecord("Planet");

        var name = newAreaName?.Trim() ?? "";
        if (name.Length == 0)
        {
            FlashError("Enter a name for the new area.");
            return RedirectToPage(new { id });
        }
        if (name.Length > 50)
        {
            FlashError("Area names can be at most 50 characters.");
            return RedirectToPage(new { id });
        }
        if (await db.Areas.AnyAsync(a => a.PlanetId == id && a.Name == name))
        {
            FlashError($"{planet.Name} already has an area named \"{name}\".");
            return RedirectToPage(new { id });
        }

        db.Areas.Add(new Area { Name = name, PlanetId = id });
        return await SaveAsync(id, $"Area \"{name}\" was added to {planet.Name}.");
    }

    public async Task<IActionResult> OnPostTransferAsync(int id, int[]? transferAreas)
    {
        var planet = await db.Planets.FindAsync(id);
        if (planet is null) return MissingRecord("Planet");

        var ids = (transferAreas ?? []).Distinct().ToList();
        if (ids.Count == 0)
        {
            FlashError("Tick at least one area to transfer.");
            return RedirectToPage(new { id });
        }

        var areas = await db.Areas.Where(a => ids.Contains(a.AreaId) && a.PlanetId != id).ToListAsync();
        var existingNames = await db.Areas.Where(a => a.PlanetId == id).Select(a => a.Name).ToListAsync();
        var clashes = areas
            .Where(a => existingNames.Contains(a.Name, StringComparer.OrdinalIgnoreCase))
            .Select(a => a.Name)
            .Concat(areas.GroupBy(a => a.Name, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).Select(g => g.Key))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (clashes.Count > 0)
        {
            FlashError($"{planet.Name} already has areas named {string.Join(", ", clashes.Select(n => $"\"{n}\""))}. Nothing was transferred.");
            return RedirectToPage(new { id });
        }

        foreach (var area in areas) area.PlanetId = id;
        return await SaveAsync(id, $"Transferred {areas.Count} area(s) to {planet.Name}.");
    }

    public async Task<IActionResult> OnPostRelocateAsync(int id, int areaId, int targetPlanetId)
    {
        var area = await db.Areas.FirstOrDefaultAsync(a => a.AreaId == areaId && a.PlanetId == id);
        if (area is null)
        {
            FlashError("That area is no longer on this planet.");
            return RedirectToPage(new { id });
        }

        var target = await db.Planets.FindAsync(targetPlanetId);
        if (target is null || target.PlanetId == id)
        {
            FlashError("Choose a different planet to move the area to.");
            return RedirectToPage(new { id });
        }
        if (await db.Areas.AnyAsync(a => a.PlanetId == targetPlanetId && a.Name == area.Name))
        {
            FlashError($"{target.Name} already has an area named \"{area.Name}\".");
            return RedirectToPage(new { id });
        }

        area.PlanetId = targetPlanetId;
        return await SaveAsync(id, $"\"{area.Name}\" was moved to {target.Name}.");
    }

    private async Task<IActionResult> SaveAsync(int id, string successMessage)
    {
        try
        {
            await db.SaveChangesAsync();
            Flash(successMessage);
        }
        catch (DbUpdateException ex)
        {
            FlashError(DbErrors.Describe(ex));
        }
        return RedirectToPage(new { id });
    }
}
