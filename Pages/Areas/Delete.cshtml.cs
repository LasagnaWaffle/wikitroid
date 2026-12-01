using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Areas;

public class DeleteModel(WikitroidContext db) : HudPageModel
{
    public Area Area { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var area = await db.Areas.AsNoTracking().Include(a => a.Planet).FirstOrDefaultAsync(a => a.AreaId == id);
        if (area is null) return MissingRecord("Area");
        Area = area;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var area = await db.Areas.FindAsync(id);
        if (area is null) return MissingRecord("Area");
        var planetId = area.PlanetId;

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
        return RedirectToPage("/Planets/Details", new { id = planetId });
    }
}
