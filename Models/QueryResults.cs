using System.ComponentModel.DataAnnotations.Schema;

namespace Wikitroid.Models;

/// <summary>Row of the GameBossView database view.</summary>
public class GameBossView
{
    [Column("gameName")]
    public string GameName { get; set; } = string.Empty;

    [Column("releaseYear")]
    public int ReleaseYear { get; set; }

    [Column("bossName")]
    public string BossName { get; set; } = string.Empty;

    [Column("health")]
    public int Health { get; set; }
}

/// <summary>Row returned by the GetAreasByPlanet stored procedure.</summary>
public class AreaScanResult
{
    [Column("areaID")]
    public int AreaId { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;
}
