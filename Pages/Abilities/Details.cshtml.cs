using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Abilities;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Ability Ability { get; private set; } = default!;
    public List<Ability> SameType { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ability = await db.Abilities.AsNoTracking().FirstOrDefaultAsync(a => a.AbilityId == id);
        if (ability is null) return MissingRecord("Ability");
        Ability = ability;
        SameType = await db.Abilities.AsNoTracking()
            .Where(a => a.Type == ability.Type && a.AbilityId != id)
            .OrderBy(a => a.Name)
            .ToListAsync();
        return Page();
    }
}
