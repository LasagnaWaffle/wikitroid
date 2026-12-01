using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Wikitroid.Models;

[Table("Planet")]
public class Planet
{
    [Key]
    [Column("planetID")]
    public int PlanetId { get; set; }

    [Required(ErrorMessage = "A planet name is required.")]
    [StringLength(50, ErrorMessage = "Planet names can be at most 50 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [ValidateNever]
    public ICollection<Area> Areas { get; set; } = new List<Area>();
}
