using Microsoft.EntityFrameworkCore;
using Wikitroid.Models;

namespace Wikitroid.Data;

/// <summary>
/// Maps the existing wikitroid schema. The database is managed outside this app:
/// never call EnsureCreated, EnsureDeleted, or migrations against it.
/// </summary>
public class WikitroidContext(DbContextOptions<WikitroidContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Ability> Abilities => Set<Ability>();
    public DbSet<Planet> Planets => Set<Planet>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<Enemy> Enemies => Set<Enemy>();
    public DbSet<Boss> Bosses => Set<Boss>();
    public DbSet<Character> Characters => Set<Character>();

    public DbSet<GamePlatform> GamePlatforms => Set<GamePlatform>();
    public DbSet<GameBoss> GameBosses => Set<GameBoss>();
    public DbSet<GameCharacter> GameCharacters => Set<GameCharacter>();
    public DbSet<GameAbility> GameAbilities => Set<GameAbility>();
    public DbSet<PlanetArea> PlanetAreas => Set<PlanetArea>();

    public DbSet<GameBossView> GameBossView => Set<GameBossView>();
    public DbSet<AreaScanResult> AreaScanResults => Set<AreaScanResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Every junction foreign key in the database is ON DELETE CASCADE, so deleting a game,
        // platform, boss, character, ability, planet, or area also removes its link rows.
        modelBuilder.Entity<PlanetArea>(e =>
        {
            e.HasKey(x => new { x.PlanetId, x.AreaId });
            e.HasOne(x => x.Planet).WithMany(p => p.PlanetAreas)
                .HasForeignKey(x => x.PlanetId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Area).WithMany(a => a.PlanetAreas)
                .HasForeignKey(x => x.AreaId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GamePlatform>(e =>
        {
            e.HasKey(x => new { x.GameId, x.PlatformId });
            e.HasOne(x => x.Game).WithMany(g => g.GamePlatforms)
                .HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Platform).WithMany(p => p.GamePlatforms)
                .HasForeignKey(x => x.PlatformId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GameBoss>(e =>
        {
            e.HasKey(x => new { x.GameId, x.BossId });
            e.HasOne(x => x.Game).WithMany(g => g.GameBosses)
                .HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Boss).WithMany(b => b.GameBosses)
                .HasForeignKey(x => x.BossId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GameCharacter>(e =>
        {
            e.HasKey(x => new { x.GameId, x.CharacterId });
            e.HasOne(x => x.Game).WithMany(g => g.GameCharacters)
                .HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Character).WithMany(c => c.GameCharacters)
                .HasForeignKey(x => x.CharacterId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GameAbility>(e =>
        {
            e.HasKey(x => new { x.GameId, x.AbilityId });
            e.HasOne(x => x.Game).WithMany(g => g.GameAbilities)
                .HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Ability).WithMany(a => a.GameAbilities)
                .HasForeignKey(x => x.AbilityId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GameBossView>().HasNoKey().ToView("GameBossView");

        // Only ever materialized from CALL GetAreasByPlanet(...); not backed by a table.
        modelBuilder.Entity<AreaScanResult>().HasNoKey().ToView(null);
    }
}
