using Microsoft.EntityFrameworkCore;
using SoloSelfTracking.Data;
using SoloSelfTracking.Models;

namespace SoloSelfTracking.Repositories
{
    public class ShippingRecordRepository
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public ShippingRecordRepository(
            IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<ShippingRecord>> GetAllAsync()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            return await db.ShippingRecords
                .OrderByDescending(x => x.Date)
                .ToListAsync();
        }

        public async Task<ShippingRecord?> GetByIdAsync(int id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            return await db.ShippingRecords.FindAsync(id);
        }

        public async Task AddAsync(ShippingRecord record)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            db.ShippingRecords.Add(record);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var record = await db.ShippingRecords.FindAsync(id);

            if (record is null)
                return;

            db.ShippingRecords.Remove(record);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(ShippingRecord record)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            db.ShippingRecords.Update(record);

            await db.SaveChangesAsync();
        }
    }
}
