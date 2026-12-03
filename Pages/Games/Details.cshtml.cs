using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;
using Wikitroid.Infrastructure;
using Wikitroid.Models;

namespace Wikitroid.Pages.Games;

public class DetailsModel(WikitroidContext db) : HudPageModel
{
    public Game Game { get; private set; } = default!;
    public List<CheckOption> PlatformOptions { get; private set; } = [];
    public List<CheckOption> CharacterOptions { get; private set; } = [];
    public List<CheckOption> AbilityOptions { get; private set; } = [];
    public List<BossEncounter> Bosses { get; private set; } = [];
    public List<Boss> AvailableBosses { get; private set; } = [];

    public record CheckOption(int Id, string Name, string Meta, bool Selected);
    public record BossEncounter(int BossId, string Name, int Health);

    public class BossHealthInput
    {
        public int BossId { get; set; }
        public int? Health { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var game = await db.Games.AsNoTracking()
            .Include(g => g.GamePlatforms)
            .Include(g => g.GameCharacters)
            .Include(g => g.GameAbilities)
            .Include(g => g.GameBosses).ThenInclude(gb => gb.Boss)
            .AsSplitQuery()
            .FirstOrDefaultAsync(g => g.GameId == id);
        if (game is null) return MissingRecord("Game");
        Game = game;

        var platformIds = game.GamePlatforms.Select(x => x.PlatformId).ToHashSet();
        PlatformOptions = (await db.Platforms.AsNoTracking()
                .OrderBy(p => p.ReleaseYear).ThenBy(p => p.Name).ToListAsync())
            .Select(p => new CheckOption(p.PlatformId, p.Name, p.ReleaseYear.ToString(), platformIds.Contains(p.PlatformId)))
            .ToList();

        var characterIds = game.GameCharacters.Select(x => x.CharacterId).ToHashSet();
        CharacterOptions = (await db.Characters.AsNoTracking().OrderBy(c => c.Name).ToListAsync())
            .Select(c => new CheckOption(c.CharacterId, c.Name, c.Species, characterIds.Contains(c.CharacterId)))
            .ToList();

        var abilityIds = game.GameAbilities.Select(x => x.AbilityId).ToHashSet();
        AbilityOptions = (await db.Abilities.AsNoTracking().OrderBy(a => a.Type).ThenBy(a => a.Name).ToListAsync())
            .Select(a => new CheckOption(a.AbilityId, a.Name, a.Type, abilityIds.Contains(a.AbilityId)))
            .ToList();

        Bosses = game.GameBosses
            .Select(gb => new BossEncounter(gb.BossId, gb.Boss!.Name, gb.Health))
            .OrderByDescending(b => b.Health).ThenBy(b => b.Name)
            .ToList();

        var bossIds = Bosses.Select(b => b.BossId).ToList();
        AvailableBosses = await db.Bosses.AsNoTracking()
            .Where(b => !bossIds.Contains(b.BossId))
            .OrderBy(b => b.Name)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostPlatformsAsync(int id, int[]? selectedPlatforms)
    {
        var game = await db.Games.Include(g => g.GamePlatforms).FirstOrDefaultAsync(g => g.GameId == id);
        if (game is null) return MissingRecord("Game");

        var wanted = (selectedPlatforms ?? []).Distinct().ToList();
        var validIds = await db.Platforms.Where(p => wanted.Contains(p.PlatformId)).Select(p => p.PlatformId).ToListAsync();
        var current = game.GamePlatforms.Select(gp => gp.PlatformId).ToHashSet();

        var removed = game.GamePlatforms.Where(gp => !validIds.Contains(gp.PlatformId)).ToList();
        var added = validIds.Where(pid => !current.Contains(pid)).ToList();
        db.GamePlatforms.RemoveRange(removed);
        db.GamePlatforms.AddRange(added.Select(pid => new GamePlatform { GameId = id, PlatformId = pid }));

        return await SaveAsync(id, $"Platforms for \"{game.Name}\" saved ({Changes(added.Count, removed.Count)}).");
    }

    public async Task<IActionResult> OnPostCharactersAsync(int id, int[]? selectedCharacters)
    {
        var game = await db.Games.Include(g => g.GameCharacters).FirstOrDefaultAsync(g => g.GameId == id);
        if (game is null) return MissingRecord("Game");

        var wanted = (selectedCharacters ?? []).Distinct().ToList();
        var validIds = await db.Characters.Where(c => wanted.Contains(c.CharacterId)).Select(c => c.CharacterId).ToListAsync();
        var current = game.GameCharacters.Select(gc => gc.CharacterId).ToHashSet();

        var removed = game.GameCharacters.Where(gc => !validIds.Contains(gc.CharacterId)).ToList();
        var added = validIds.Where(cid => !current.Contains(cid)).ToList();
        db.GameCharacters.RemoveRange(removed);
        db.GameCharacters.AddRange(added.Select(cid => new GameCharacter { GameId = id, CharacterId = cid }));

        return await SaveAsync(id, $"Characters for \"{game.Name}\" saved ({Changes(added.Count, removed.Count)}).");
    }

    public async Task<IActionResult> OnPostAbilitiesAsync(int id, int[]? selectedAbilities)
    {
        var game = await db.Games.Include(g => g.GameAbilities).FirstOrDefaultAsync(g => g.GameId == id);
        if (game is null) return MissingRecord("Game");

        var wanted = (selectedAbilities ?? []).Distinct().ToList();
        var validIds = await db.Abilities.Where(a => wanted.Contains(a.AbilityId)).Select(a => a.AbilityId).ToListAsync();
        var current = game.GameAbilities.Select(ga => ga.AbilityId).ToHashSet();

        var removed = game.GameAbilities.Where(ga => !validIds.Contains(ga.AbilityId)).ToList();
        var added = validIds.Where(aid => !current.Contains(aid)).ToList();
        db.GameAbilities.RemoveRange(removed);
        db.GameAbilities.AddRange(added.Select(aid => new GameAbility { GameId = id, AbilityId = aid }));

        return await SaveAsync(id, $"Abilities for \"{game.Name}\" saved ({Changes(added.Count, removed.Count)}).");
    }

    public async Task<IActionResult> OnPostBossHealthAsync(int id, List<BossHealthInput>? bossHealth)
    {
        var links = await db.GameBosses.Include(gb => gb.Boss).Where(gb => gb.GameId == id).ToListAsync();
        if (links.Count == 0) return RedirectToPage(new { id });

        var invalid = new List<string>();
        var changed = 0;
        foreach (var input in bossHealth ?? [])
        {
            var link = links.FirstOrDefault(l => l.BossId == input.BossId);
            if (link is null) continue;
            if (input.Health is not int health || health <= 0)
            {
                invalid.Add(link.Boss!.Name);
                continue;
            }
            if (link.Health != health)
            {
                link.Health = health;
                changed++;
            }
        }

        if (invalid.Count > 0)
        {
            FlashError($"Health must be a whole number greater than 0. Nothing was saved. Check: {string.Join(", ", invalid)}.");
            return RedirectToPage(new { id });
        }

        return await SaveAsync(id, changed == 0 ? "No boss health values changed." : $"Updated health for {changed} boss{(changed == 1 ? "" : "es")}.");
    }

    public async Task<IActionResult> OnPostAddBossAsync(int id, int newBossId, int? newBossHealth)
    {
        var game = await db.Games.FindAsync(id);
        if (game is null) return MissingRecord("Game");

        var boss = await db.Bosses.FindAsync(newBossId);
        if (boss is null)
        {
            FlashError("Choose a boss to add.");
            return RedirectToPage(new { id });
        }
        if (newBossHealth is not int health || health <= 0)
        {
            FlashError($"Enter a health value greater than 0 for {boss.Name}.");
            return RedirectToPage(new { id });
        }
        if (await db.GameBosses.AnyAsync(gb => gb.GameId == id && gb.BossId == newBossId))
        {
            FlashError($"{boss.Name} is already listed for \"{game.Name}\". Edit its health in the table instead.");
            return RedirectToPage(new { id });
        }

        db.GameBosses.Add(new GameBoss { GameId = id, BossId = newBossId, Health = health });
        return await SaveAsync(id, $"{boss.Name} added to \"{game.Name}\" with {health} health.");
    }

    public async Task<IActionResult> OnPostRemoveBossAsync(int id, int bossId)
    {
        var link = await db.GameBosses.Include(gb => gb.Boss)
            .FirstOrDefaultAsync(gb => gb.GameId == id && gb.BossId == bossId);
        if (link is null)
        {
            FlashError("That boss is no longer linked to this game.");
            return RedirectToPage(new { id });
        }

        db.GameBosses.Remove(link);
        return await SaveAsync(id, $"{link.Boss!.Name} was removed from this game.");
    }

    private async Task<IActionResult> SaveAsync(int id, string successMessage)
    {
        try
        {
            await db.SaveChangesAsync();
            Flash(successMessage);
        }
        catch (DbUpdateException ex)
        {
            FlashError(DbErrors.Describe(ex));
        }
        return RedirectToPage(new { id });
    }

    private static string Changes(int added, int removed) =>
        added == 0 && removed == 0 ? "no changes" : $"{added} added, {removed} removed";
}
