using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Areas;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Area Area { get; private set; } = default!;
    public List<Planet> Planets { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var area = await db.Areas.AsNoTracking().FirstOrDefaultAsync(a => a.AreaId == id);
        if (area is null) return MissingRecord("Area");
        Area = area;
        Planets = await db.PlanetAreas.AsNoTracking()
            .Where(pa => pa.AreaId == id)
            .Select(pa => pa.Planet!)
            .OrderBy(p => p.Name)
            .ToListAsync();
        return Page();
    }
}
