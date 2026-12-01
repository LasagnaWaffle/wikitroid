using Microsoft.EntityFrameworkCore;

namespace Wikitroid.Data;

public record TableCounts(
    int Games, int Platforms, int Abilities, int Planets,
    int Areas, int Enemies, int Bosses, int Characters)
{
    public int Total => Games + Platforms + Abilities + Planets + Areas + Enemies + Bosses + Characters;
}

public static class ArchiveStats
{
    public static async Task<TableCounts> GetCountsAsync(this WikitroidContext db) => new(
        await db.Games.CountAsync(),
        await db.Platforms.CountAsync(),
        await db.Abilities.CountAsync(),
        await db.Planets.CountAsync(),
        await db.Areas.CountAsync(),
        await db.Enemies.CountAsync(),
        await db.Bosses.CountAsync(),
        await db.Characters.CountAsync());
}
