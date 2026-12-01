using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;

namespace Wikitroid.Pages.Characters;

public class IndexModel(WikitroidContext db) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true, Name = "species")] public string? Species { get; set; }
    [BindProperty(SupportsGet = true, Name = "sort")] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true, Name = "pg")] public int PageNumber { get; set; } = 1;

    public PaginatedList<CharacterRow> Characters { get; private set; } = default!;
    public List<string> SpeciesOptions { get; private set; } = [];
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrEmpty(Species);

    public record CharacterRow(int CharacterId, string Name, string Species, int Games);

    public async Task OnGetAsync()
    {
        SpeciesOptions = await db.Characters.AsNoTracking().Select(c => c.Species).Distinct().OrderBy(s => s).ToListAsync();

        var query = db.Characters.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(c => c.Name.Contains(term));
        }
        if (!string.IsNullOrEmpty(Species))
        {
            query = query.Where(c => c.Species == Species);
        }

        query = Sort switch
        {
            "name_desc" => query.OrderByDescending(c => c.Name),
            "species" => query.OrderBy(c => c.Species).ThenBy(c => c.Name),
            "species_desc" => query.OrderByDescending(c => c.Species).ThenBy(c => c.Name),
            "games" => query.OrderBy(c => c.GameCharacters.Count).ThenBy(c => c.Name),
            "games_desc" => query.OrderByDescending(c => c.GameCharacters.Count).ThenBy(c => c.Name),
            _ => query.OrderBy(c => c.Name),
        };

        Characters = await PaginatedList<CharacterRow>.CreateAsync(
            query.Select(c => new CharacterRow(c.CharacterId, c.Name, c.Species, c.GameCharacters.Count)),
            PageNumber);
    }
}
