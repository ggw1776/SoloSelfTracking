using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SoloSelfTracking.Models;
using System.Text.Json;

namespace SoloSelfTracking.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<KillRecord> KillRecords => Set<KillRecord>();
        public DbSet<SimulacrumRecord> SimulacrumRecords => Set<SimulacrumRecord>();
        public DbSet<IncursionRecord> IncursionRecords => Set<IncursionRecord>();
        public DbSet<Settings> Settings => Set<Settings>();
        public DbSet<FateRecord> FateRecords => Set<FateRecord>();
        public DbSet<RegexRecord> RegexRecords => Set<RegexRecord>();
        public DbSet<LadderRecord> LadderRecords => Set<LadderRecord>();
        public DbSet<LinkRecord> LinkRecords => Set<LinkRecord>();
        public DbSet<ShippingRecord> ShippingRecords => Set<ShippingRecord>();
        public DbSet<LadderItemTier> LadderTiers => Set<LadderItemTier>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /*var dropsConverter = new ValueConverter<List<string>, string>(
                drops => JsonSerializer.Serialize(drops, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<List<string>>(
                    json, (JsonSerializerOptions?)null) ?? new List<string>());*/
            var dropsConverter = new ValueConverter<List<KillRecordDrop>, string>(
                drops => JsonSerializer.Serialize(drops ?? new List<KillRecordDrop>()),

                json => string.IsNullOrWhiteSpace(json)
                    ? new List<KillRecordDrop>()
                    : JsonSerializer.Deserialize<List<KillRecordDrop>>(json)
                        ?? new List<KillRecordDrop>()
            );

            modelBuilder.Entity<KillRecord>(entity =>
            {
                entity.HasDiscriminator<string>("RecordType");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Date)
                    .IsRequired();

                entity.Property(x => x.Boss)
                    .IsRequired();

                entity.Property(x => x.Drops)
                    .HasConversion(dropsConverter)
                    .IsRequired();

                entity.Property(x => x.UncollectedDrops)
                    .HasConversion(dropsConverter)
                    .IsRequired();
            });

            var simuDropsConverter = new ValueConverter<List<SimulacrumWave>, string>(
                waves => JsonSerializer.Serialize(waves, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<List<SimulacrumWave>>(
                    json,
                    (JsonSerializerOptions?)null
                ) ?? new List<SimulacrumWave>()
            );

            modelBuilder.Entity<SimulacrumRecord>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Date)
                    .IsRequired();

                entity.Property(x => x.Arena)
                    .IsRequired();

                entity.Property(x => x.Waves)
                    .HasConversion(simuDropsConverter)
                    .IsRequired(); 
                
                entity.Ignore(x => x.UniqueDrops);
            });

            modelBuilder.Entity<IncursionRecord>(entity =>
            {
                entity.Property(x => x.Date)
                    .IsRequired();

                entity.Property(x => x.Boss)
                    .IsRequired();

                entity.Property(x => x.Drops)
                    .HasConversion(dropsConverter)
                    .IsRequired();

                entity.HasMany(x => x.OpenRooms).WithOne().OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(x => x.ObstructedRooms).WithOne().OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<FateRecord>(entity =>
            {
                entity.Property(x => x.Date)
                    .IsRequired();

                entity.Property(x => x.Boss)
                    .IsRequired();

                entity.Property(x => x.Drops)
                    .HasConversion(dropsConverter)
                    .IsRequired();
            });

            modelBuilder.Entity<Settings>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<RegexRecord>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<LadderRecord>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<LinkRecord>()
                .HasKey(x => x.Id);



            modelBuilder.Entity<ShippingRecord>(entity =>
            {
                entity.Property(x => x.Date)
                    .IsRequired();

                entity.Property(x => x.Boss)
                    .IsRequired();

                entity.Property(x => x.Drops)
                    .HasConversion(dropsConverter)
                    .IsRequired();
            });

            modelBuilder.Entity<LadderItemTier>(entity =>
            {
                entity.HasKey(x => x.Name);
                entity.Property(x => x.Tier)
                    .IsRequired();
            });
        }
    }
}
