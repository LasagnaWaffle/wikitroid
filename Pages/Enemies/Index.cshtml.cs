using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Enemies;

public class IndexModel(WikitroidContext db) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "species")] public string? Species { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<Enemy> Enemies { get; private set; } = default!;
    public List<string> SpeciesOptions { get; private set; } = [];
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrEmpty(Species);

    public async Task OnGetAsync()
    {
        SpeciesOptions = await db.Enemies.AsNoTracking().Select(e => e.Species).Distinct().OrderBy(s => s).ToListAsync();

        var query = db.Enemies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(e => e.Name.Contains(term));
        }
        if (!string.IsNullOrEmpty(Species))
        {
            query = query.Where(e => e.Species == Species);
        }

        query = Sort switch
        {
            "name_desc" => query.OrderByDescending(e => e.Name),
            "species" => query.OrderBy(e => e.Species).ThenBy(e => e.Name),
            "species_desc" => query.OrderByDescending(e => e.Species).ThenBy(e => e.Name),
            _ => query.OrderBy(e => e.Name),
        };

        Enemies = await PaginatedList<Enemy>.CreateAsync(query, PageNumber);
    }
}
