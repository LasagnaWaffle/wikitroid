using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wikitroid.Models;

[Table("GamePlatform")]
public class GamePlatform
{
    [Column("gameID")]
    public int GameId { get; set; }

    [Column("platformID")]
    public int PlatformId { get; set; }

    public Game? Game { get; set; }
    public Platform? Platform { get; set; }
}

[Table("GameBoss")]
public class GameBoss
{
    [Column("gameID")]
    public int GameId { get; set; }

    [Column("bossID")]
    public int BossId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Boss health must be greater than 0.")]
    [Column("health")]
    public int Health { get; set; }

    public Game? Game { get; set; }
    public Boss? Boss { get; set; }
}

[Table("GameAbility")]
public class GameAbility
{
    [Column("gameID")]
    public int GameId { get; set; }

    [Column("abilityID")]
    public int AbilityId { get; set; }

    public Game? Game { get; set; }
    public Ability? Ability { get; set; }
}

[Table("PlanetArea")]
public class PlanetArea
{
    [Column("planetID")]
    public int PlanetId { get; set; }

    [Column("areaID")]
    public int AreaId { get; set; }

    public Planet? Planet { get; set; }
    public Area? Area { get; set; }
}

[Table("GameCharacter")]
public class GameCharacter
{
    [Column("gameID")]
    public int GameId { get; set; }

    [Column("characterID")]
    public int CharacterId { get; set; }

    public Game? Game { get; set; }
    public Character? Character { get; set; }
}
