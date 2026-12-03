using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Areas;

public class IndexModel(WikitroidContext db) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "planet")] public int? PlanetId { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<AreaRow> Areas { get; private set; } = default!;
    public List<Planet> Planets { get; private set; } = [];
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search) || PlanetId is not null;

    public record PlanetLink(int PlanetId, string Name);
    public record AreaRow(int AreaId, string Name, List<PlanetLink> Planets);

    public async Task OnGetAsync()
    {
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();

        var query = db.Areas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(a => a.Name.Contains(term));
        }
        if (PlanetId is int planetId)
        {
            query = query.Where(a => a.PlanetAreas.Any(pa => pa.PlanetId == planetId));
        }

        // Areas with no planet sort last when sorting by planet.
        query = Sort switch
        {
            "name_desc" => query.OrderByDescending(a => a.Name),
            "planet" => query.OrderBy(a => a.PlanetAreas.Min(pa => pa.Planet!.Name) ?? "\uffff").ThenBy(a => a.Name),
            "planet_desc" => query.OrderByDescending(a => a.PlanetAreas.Min(pa => pa.Planet!.Name)).ThenBy(a => a.Name),
            _ => query.OrderBy(a => a.Name),
        };

        Areas = await PaginatedList<AreaRow>.CreateAsync(
            query.Select(a => new AreaRow(a.AreaId, a.Name,
                a.PlanetAreas.OrderBy(pa => pa.Planet!.Name)
                    .Select(pa => new PlanetLink(pa.PlanetId, pa.Planet!.Name)).ToList())),
            PageNumber);
    }
}
