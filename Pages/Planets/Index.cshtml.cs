using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;

namespace Wikitroid.Pages.Planets;

public class IndexModel(WikitroidContext db) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<PlanetRow> Planets { get; private set; } = default!;
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search);

    public record PlanetRow(int PlanetId, string Name, int Areas);

    public async Task OnGetAsync()
    {
        var query = db.Planets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(p => p.Name.Contains(term));
        }

        query = Sort switch
        {
            "name_desc" => query.OrderByDescending(p => p.Name),
            "areas" => query.OrderBy(p => p.PlanetAreas.Count).ThenBy(p => p.Name),
            "areas_desc" => query.OrderByDescending(p => p.PlanetAreas.Count).ThenBy(p => p.Name),
            _ => query.OrderBy(p => p.Name),
        };

        Planets = await PaginatedList<PlanetRow>.CreateAsync(
            query.Select(p => new PlanetRow(p.PlanetId, p.Name, p.PlanetAreas.Count)),
            PageNumber);
    }
}
