using Microsoft.EntityFrameworkCore;
using SoloSelfTracking.Data;
using SoloSelfTracking.Models;

namespace SoloSelfTracking.Repositories
{
    public class LinkRecordRepository
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public LinkRecordRepository(
            IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<LinkRecord>> GetAllAsync()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            return await db.LinkRecords
                .ToListAsync();
        }

        public async Task<LinkRecord?> GetByIdAsync(int id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            return await db.LinkRecords.FindAsync(id);
        }

        public async Task AddAsync(LinkRecord record)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            db.LinkRecords.Add(record);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var record = await db.LinkRecords.FindAsync(id);

            if (record is null)
                return;

            db.LinkRecords.Remove(record);
            await db.SaveChangesAsync();
        }
    }
}
