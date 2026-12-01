using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wikitroid.Models;

[Table("Ability")]
public class Ability
{
    [Key]
    [Column("abilityID")]
    public int AbilityId { get; set; }

    [Required(ErrorMessage = "An ability name is required.")]
    [StringLength(50, ErrorMessage = "Ability names can be at most 50 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "An ability type is required.")]
    [StringLength(30, ErrorMessage = "Ability types can be at most 30 characters.")]
    [Column("type")]
    public string Type { get; set; } = string.Empty;
}
