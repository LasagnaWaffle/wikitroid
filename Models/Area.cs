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
    [StringLength(100, ErrorMessage = "Area names can be at most 100 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [ValidateNever]
    public ICollection<PlanetArea> PlanetAreas { get; set; } = new List<PlanetArea>();
}
