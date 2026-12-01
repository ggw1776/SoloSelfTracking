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
}