using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Wikitroid.Models;

[Table("Character")]
public class Character
{
    [Key]
    [Column("characterID")]
    public int CharacterId { get; set; }

    [Required(ErrorMessage = "A character name is required.")]
    [StringLength(50, ErrorMessage = "Character names can be at most 50 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A species is required.")]
    [StringLength(50, ErrorMessage = "Species can be at most 50 characters.")]
    [Column("species")]
    public string Species { get; set; } = string.Empty;

    [ValidateNever]
    public ICollection<GameCharacter> GameCharacters { get; set; } = new List<GameCharacter>();
}
