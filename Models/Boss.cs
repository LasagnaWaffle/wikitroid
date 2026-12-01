using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Wikitroid.Models;

[Table("Boss")]
public class Boss
{
    [Key]
    [Column("bossID")]
    public int BossId { get; set; }

    [Required(ErrorMessage = "A boss name is required.")]
    [StringLength(50, ErrorMessage = "Boss names can be at most 50 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [ValidateNever]
    public ICollection<GameBoss> GameBosses { get; set; } = new List<GameBoss>();
}
