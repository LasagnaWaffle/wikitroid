using Microsoft.AspNetCore.Mvc;
using Wikitroid.Data;

namespace Wikitroid.ViewComponents;

public record EnergyReadout(int? Total)
{
    public const int MaxTanksShown = 14;

    public int FullTanks => Total is int t ? t / 100 : 0;
    public int Reserve => Total is int t ? t % 100 : 0;
}

/// <summary>Top-bar "ENERGY" readout: one tank per hundred records, plus the remainder.</summary>
public class EnergyViewComponent(WikitroidContext db, ILogger<EnergyViewComponent> logger) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        try
        {
            var counts = await db.GetCountsAsync();
            return View(new EnergyReadout(counts.Total));
        }
        catch (Exception ex)
        {
            // The layout also renders the error page, so a database outage must not throw here.
            logger.LogWarning(ex, "Could not read record counts for the energy readout.");
            return View(new EnergyReadout(null));
        }
    }
}
