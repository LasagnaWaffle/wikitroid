using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Areas;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Area Area { get; private set; } = default!;
    public List<Area> Neighbours { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var area = await db.Areas.AsNoTracking().Include(a => a.Planet).FirstOrDefaultAsync(a => a.AreaId == id);
        if (area is null) return MissingRecord("Area");
        Area = area;
        Neighbours = await db.Areas.AsNoTracking()
            .Where(a => a.PlanetId == area.PlanetId && a.AreaId != id)
            .OrderBy(a => a.Name)
            .ToListAsync();
        return Page();
    }
}
