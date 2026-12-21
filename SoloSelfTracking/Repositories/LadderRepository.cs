using Microsoft.EntityFrameworkCore;
using SoloSelfTracking.Data;
using SoloSelfTracking.Models;

namespace SoloSelfTracking.Repositories;

public class LadderRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public LadderRepository(
        IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<LadderRecord> GetAsync()
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        var ladderRecord = await db.LadderRecords
            .FirstOrDefaultAsync(x => x.Id == 1);

        if (ladderRecord != null)
            return ladderRecord;

        ladderRecord = new LadderRecord { Id = 1 };

        db.LadderRecords.Add(ladderRecord);
        await db.SaveChangesAsync();

        return ladderRecord;
    }

    public async Task SaveAsync(LadderRecord ladderRecord)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        var existing = await db.LadderRecords
            .FirstOrDefaultAsync(x => x.Id == 1);

        if (existing != null)
        {
            db.LadderRecords.Remove(existing);
        }

        ladderRecord.Id = 1;
        db.LadderRecords.Add(ladderRecord);

        await db.SaveChangesAsync();
    }

    public async Task<List<LadderItemTier>> GetItemTiersAsync()
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        return await db.Set<LadderItemTier>()
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<int?> GetItemTierAsync(string name)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        return await db.Set<LadderItemTier>()
            .Where(x => x.Name == name)
            .Select(x => (int?)x.Tier)
            .FirstOrDefaultAsync();
    }

    public async Task<Dictionary<string, int>> GetItemTierDictionaryAsync()
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        return await db.Set<LadderItemTier>()
            .AsNoTracking()
            .ToDictionaryAsync(
                x => x.Name,
                x => x.Tier,
                StringComparer.OrdinalIgnoreCase
            );
    }

    public async Task UpsertItemTiersAsync(
    IEnumerable<LadderItemTier> items)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        var incoming = items
            .Where(x => !string.IsNullOrWhiteSpace(x.Name))
            .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .Select(x => x.Last())
            .ToList();

        var existing = await db.Set<LadderItemTier>()
            .ToDictionaryAsync(
                x => x.Name,
                StringComparer.OrdinalIgnoreCase
            );

        foreach (var item in incoming)
        {
            if (existing.TryGetValue(item.Name, out var stored))
            {
                if (stored.Tier != item.Tier)
                    stored.Tier = item.Tier;
            }
            else
            {
                db.Set<LadderItemTier>().Add(new LadderItemTier
                {
                    Name = item.Name,
                    Tier = item.Tier
                });
            }
        }

        await db.SaveChangesAsync();
    }
}