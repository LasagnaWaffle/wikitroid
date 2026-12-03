using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Wikitroid.Data;
using Wikitroid.Models;

namespace Wikitroid.Pages.PlanetScanner;

public class IndexModel(WikitroidContext db, ILogger<IndexModel> logger) : PageModel
{
    private const int ProcedureDoesNotExist = 1305;
    private const int TableDoesNotExist = 1146;

    [BindProperty(SupportsGet = true, Name = "planet")] public string? Planet { get; set; }

    public List<Planet> Planets { get; private set; } = [];
    public Planet? ScannedPlanet { get; private set; }
    public List<AreaScanResult>? Results { get; private set; }

    /// <summary>Set when the stored procedure could not be used and a direct query ran instead.</summary>
    public string? FallbackReason { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync()
    {
        Planets = await db.Planets.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        if (string.IsNullOrWhiteSpace(Planet)) return;

        var planetName = Planet.Trim();
        ScannedPlanet = Planets.FirstOrDefault(p => string.Equals(p.Name, planetName, StringComparison.OrdinalIgnoreCase));
        if (ScannedPlanet is null)
        {
            ErrorMessage = $"No planet named \"{planetName}\" is on the star map.";
            return;
        }

        try
        {
            Results = await db.AreaScanResults
                .FromSqlInterpolated($"CALL GetAreasByPlanet({ScannedPlanet.Name})")
                .ToListAsync();
        }
        catch (MySqlException ex) when (ex.Number is ProcedureDoesNotExist or TableDoesNotExist)
        {
            // A procedure written for a different schema (one that references a table that no
            // longer exists) fails with 1146; treat it the same as a missing procedure.
            logger.LogWarning(ex, "GetAreasByPlanet could not run; using an equivalent LINQ query.");
            FallbackReason = ex.Number == ProcedureDoesNotExist
                ? "The GetAreasByPlanet stored procedure does not exist in the database."
                : $"The GetAreasByPlanet stored procedure failed: {ex.Message}.";
            var planetId = ScannedPlanet.PlanetId;
            Results = await db.Areas.AsNoTracking()
                .Where(a => a.PlanetAreas.Any(pa => pa.PlanetId == planetId))
                .OrderBy(a => a.AreaId)
                .Select(a => new AreaScanResult { AreaId = a.AreaId, Name = a.Name })
                .ToListAsync();
        }
        catch (MySqlException ex)
        {
            logger.LogError(ex, "Planet scan failed for {Planet}.", ScannedPlanet.Name);
            ErrorMessage = "The scan failed: " + ex.Message;
        }
    }
}
