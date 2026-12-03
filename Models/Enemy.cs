using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wikitroid.Models;

[Table("Enemy")]
public class Enemy
{
    [Key]
    [Column("enemyID")]
    public int EnemyId { get; set; }

    [Required(ErrorMessage = "An enemy name is required.")]
    [StringLength(100, ErrorMessage = "Enemy names can be at most 100 characters.")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A species is required.")]
    [StringLength(100, ErrorMessage = "Species can be at most 100 characters.")]
    [Column("species")]
    public string Species { get; set; } = string.Empty;
}
