using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Wikitroid.Models;

[Table("Ability")]
public class Ability
{
    [Key]
    [Column("abilityID")]
    public int AbilityId { get; set; }

    [Required(ErrorMessage = "An ability name is required.")]
    [StringLength(100, ErrorMessage = "Ability names can be at most 100 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "An ability type is required.")]
    [StringLength(50, ErrorMessage = "Ability types can be at most 50 characters.")]
    [Column("type")]
    public string Type { get; set; } = string.Empty;

    [ValidateNever]
    public ICollection<GameAbility> GameAbilities { get; set; } = new List<GameAbility>();
}
