using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Wikitroid.Models;

[Table("Platform")]
public class Platform
{
    [Key]
    [Column("platformID")]
    public int PlatformId { get; set; }

    [Required(ErrorMessage = "A platform name is required.")]
    [StringLength(100, ErrorMessage = "Platform names can be at most 100 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Release year")]
    [Range(1970, int.MaxValue, ErrorMessage = "Release year must be 1970 or later.")]
    [Column("releaseYear")]
    public int ReleaseYear { get; set; }

    [ValidateNever]
    public ICollection<GamePlatform> GamePlatforms { get; set; } = new List<GamePlatform>();
}
