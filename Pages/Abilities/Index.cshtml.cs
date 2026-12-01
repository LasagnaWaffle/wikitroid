using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Abilities;

public class IndexModel(WikitroidContext db) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "type")] public string? Type { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<Ability> Abilities { get; private set; } = default!;
    public List<string> Types { get; private set; } = [];
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrEmpty(Type);

    public async Task OnGetAsync()
    {
        Types = await db.Abilities.AsNoTracking().Select(a => a.Type).Distinct().OrderBy(t => t).ToListAsync();

        var query = db.Abilities.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(a => a.Name.Contains(term));
        }
        if (!string.IsNullOrEmpty(Type))
        {
            query = query.Where(a => a.Type == Type);
        }

        query = Sort switch
        {
            "name_desc" => query.OrderByDescending(a => a.Name),
            "type" => query.OrderBy(a => a.Type).ThenBy(a => a.Name),
            "type_desc" => query.OrderByDescending(a => a.Type).ThenBy(a => a.Name),
            _ => query.OrderBy(a => a.Name),
        };

        Abilities = await PaginatedList<Ability>.CreateAsync(query, PageNumber);
    }
}
