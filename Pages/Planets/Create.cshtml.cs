using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Planets;

public class CreateModel(WikitroidContext db) : HudPageModel
{
    public Planet Planet { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var planet = new Planet();
        Planet = planet;
        if (!await TryUpdateModelAsync(planet, nameof(Planet), p => p.Name))
        {
            return Page();
        }

        planet.Name = planet.Name.Trim();
        if (await db.Planets.AnyAsync(p => p.Name == planet.Name))
        {
            ModelState.AddModelError("Planet.Name", $"A planet named \"{planet.Name}\" is already on the star map.");
            return Page();
        }

        db.Planets.Add(planet);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, DbErrors.Describe(ex));
            return Page();
        }

        Flash($"Planet \"{planet.Name}\" was charted. Add its areas below.");
        return RedirectToPage("Details", new { id = planet.PlanetId });
    }
}
