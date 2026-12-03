using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Wikitroid.Models;

[Table("Game")]
public class Game
{
    [Key]
    [Column("gameID")]
    public int GameId { get; set; }

    [Required(ErrorMessage = "A game name is required.")]
    [StringLength(100, ErrorMessage = "Game names can be at most 100 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Release year")]
    [Range(1986, int.MaxValue, ErrorMessage = "Release year must be 1986 or later.")]
    [Column("releaseYear")]
    public int ReleaseYear { get; set; }

    [ValidateNever]
    public ICollection<GamePlatform> GamePlatforms { get; set; } = new List<GamePlatform>();

    [ValidateNever]
    public ICollection<GameBoss> GameBosses { get; set; } = new List<GameBoss>();

    [ValidateNever]
    public ICollection<GameCharacter> GameCharacters { get; set; } = new List<GameCharacter>();

    [ValidateNever]
    public ICollection<GameAbility> GameAbilities { get; set; } = new List<GameAbility>();
}
