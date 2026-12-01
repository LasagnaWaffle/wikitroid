using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Wikitroid.Models;

[Table("Area")]
public class Area
{
    [Key]
    [Column("areaID")]
    public int AreaId { get; set; }

    [Required(ErrorMessage = "An area name is required.")]
    [StringLength(50, ErrorMessage = "Area names can be at most 50 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Planet")]
    [Range(1, int.MaxValue, ErrorMessage = "Choose the planet this area is on.")]
    [Column("planetID")]
    public int PlanetId { get; set; }

    [ValidateNever]
    public Planet? Planet { get; set; }
}
