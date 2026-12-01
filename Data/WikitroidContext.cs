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

    public DbSet<GameBossView> GameBossView => Set<GameBossView>();
    public DbSet<AreaScanResult> AreaScanResults => Set<AreaScanResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // All foreign keys in the database are ON DELETE RESTRICT, so mirror that here
        // instead of EF's default cascade.
        modelBuilder.Entity<Area>()
            .HasOne(a => a.Planet).WithMany(p => p.Areas)
            .HasForeignKey(a => a.PlanetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GamePlatform>(e =>
        {
            e.HasKey(x => new { x.GameId, x.PlatformId });
            e.HasOne(x => x.Game).WithMany(g => g.GamePlatforms)
                .HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Platform).WithMany(p => p.GamePlatforms)
                .HasForeignKey(x => x.PlatformId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GameBoss>(e =>
        {
            e.HasKey(x => new { x.GameId, x.BossId });
            e.HasOne(x => x.Game).WithMany(g => g.GameBosses)
                .HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Boss).WithMany(b => b.GameBosses)
                .HasForeignKey(x => x.BossId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GameCharacter>(e =>
        {
            e.HasKey(x => new { x.GameId, x.CharacterId });
            e.HasOne(x => x.Game).WithMany(g => g.GameCharacters)
                .HasForeignKey(x => x.GameId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Character).WithMany(c => c.GameCharacters)
                .HasForeignKey(x => x.CharacterId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GameBossView>().HasNoKey().ToView("GameBossView");

        // Only ever materialized from CALL GetAreasByPlanet(...); not backed by a table.
        modelBuilder.Entity<AreaScanResult>().HasNoKey().ToView(null);
    }
}
