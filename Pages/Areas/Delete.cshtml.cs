using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Areas;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Area Area { get; private set; } = default!;
    public List<string> PlanetNames { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var area = await db.Areas.AsNoTracking().FirstOrDefaultAsync(a => a.AreaId == id);
        if (area is null) return MissingRecord("Area");
        Area = area;
        PlanetNames = await db.PlanetAreas.AsNoTracking()
            .Where(pa => pa.AreaId == id)
            .Select(pa => pa.Planet!.Name)
            .OrderBy(n => n)
            .ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var area = await db.Areas.FindAsync(id);
        if (area is null) return MissingRecord("Area");

        // The database cascades the delete to this area's PlanetArea links.
        db.Areas.Remove(area);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            FlashError($"\"{area.Name}\" was not deleted. {DbErrors.Describe(ex)}");
            return RedirectToPage(new { id });
        }

        Flash($"Area \"{area.Name}\" was deleted.");
        return RedirectToPage("Index");
    }
}
