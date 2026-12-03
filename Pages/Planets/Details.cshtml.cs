using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Planets;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Planet Planet { get; private set; } = default!;
    public List<AreaOption> AreaOptions { get; private set; } = [];

    /// <summary>An area in the checkbox list; OtherPlanets lists the other planets it is linked to.</summary>
    public record AreaOption(int AreaId, string Name, bool Selected, List<string> OtherPlanets);

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var planet = await db.Planets.AsNoTracking().FirstOrDefaultAsync(p => p.PlanetId == id);
        if (planet is null) return MissingRecord("Planet");
        Planet = planet;

        var areas = await db.Areas.AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new
            {
                a.AreaId,
                a.Name,
                PlanetIds = a.PlanetAreas.Select(pa => pa.PlanetId).ToList(),
                OtherPlanets = a.PlanetAreas.Where(pa => pa.PlanetId != id).Select(pa => pa.Planet!.Name).ToList(),
            })
            .ToListAsync();

        AreaOptions = areas
            .Select(a => new AreaOption(a.AreaId, a.Name, a.PlanetIds.Contains(id), a.OtherPlanets))
            .OrderByDescending(a => a.Selected).ThenBy(a => a.Name)
            .ToList();
        return Page();
    }

    public async Task<IActionResult> OnPostAreasAsync(int id, int[]? selectedAreas)
    {
        var planet = await db.Planets.Include(p => p.PlanetAreas).FirstOrDefaultAsync(p => p.PlanetId == id);
        if (planet is null) return MissingRecord("Planet");

        var wanted = (selectedAreas ?? []).Distinct().ToList();
        var validIds = await db.Areas.Where(a => wanted.Contains(a.AreaId)).Select(a => a.AreaId).ToListAsync();
        var current = planet.PlanetAreas.Select(pa => pa.AreaId).ToHashSet();

        var removed = planet.PlanetAreas.Where(pa => !validIds.Contains(pa.AreaId)).ToList();
        var added = validIds.Where(aid => !current.Contains(aid)).ToList();
        db.PlanetAreas.RemoveRange(removed);
        db.PlanetAreas.AddRange(added.Select(aid => new PlanetArea { PlanetId = id, AreaId = aid }));

        var summary = added.Count == 0 && removed.Count == 0
            ? "no changes"
            : $"{added.Count} added, {removed.Count} removed";
        return await SaveAsync(id, $"Areas for {planet.Name} saved ({summary}).");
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
        if (name.Length > 100)
        {
            FlashError("Area names can be at most 100 characters.");
            return RedirectToPage(new { id });
        }

        var existing = await db.Areas.Include(a => a.PlanetAreas).FirstOrDefaultAsync(a => a.Name == name);
        if (existing is not null)
        {
            if (existing.PlanetAreas.Any(pa => pa.PlanetId == id))
            {
                FlashError($"\"{existing.Name}\" is already linked to {planet.Name}.");
                return RedirectToPage(new { id });
            }

            db.PlanetAreas.Add(new PlanetArea { PlanetId = id, AreaId = existing.AreaId });
            return await SaveAsync(id, $"An area named \"{existing.Name}\" already existed, so it was linked to {planet.Name} instead of creating a duplicate.");
        }

        db.Areas.Add(new Area
        {
            Name = name,
            PlanetAreas = { new PlanetArea { PlanetId = id } },
        });
        return await SaveAsync(id, $"Area \"{name}\" was created and linked to {planet.Name}.");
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
