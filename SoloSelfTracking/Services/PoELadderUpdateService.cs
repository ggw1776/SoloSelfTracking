using SoloSelfTracking.Models;
using SoloSelfTracking.Repositories;
using SoloSelfTracking.Utilities.API;

namespace SoloSelfTracking.Services
{
    public class PoELadderUpdateService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        private static readonly TimeSpan UpdateInterval = TimeSpan.FromHours(2);

        public PoELadderUpdateService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await UpdateOwnershipAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                }

                await Task.Delay(UpdateInterval, stoppingToken);
            }
        }

        private async Task UpdateOwnershipAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var repository = scope.ServiceProvider.GetRequiredService<LadderRepository>();
            var settingsRepository = scope.ServiceProvider.GetRequiredService<SettingsRepository>();
            var api = scope.ServiceProvider.GetRequiredService<PoELadderApiAdapter>();

            var record = await repository.GetAsync();
            var settings = await settingsRepository.GetAsync();

            if (!settings.EnableLadder || record == null || string.IsNullOrWhiteSpace(record.Username) ||string.IsNullOrWhiteSpace(record.League))
            {
                return;
            }

            if (record.LastUpdate != default && DateTime.UtcNow - record.LastUpdate < UpdateInterval)
            {
                return;
            }

            var result = await api.GetFilteredUserOwnershipAsync(
                record.Username,
                record.League,
                "owned",
                "active");

            var ownership = LadderRecord.ExtractOwnership(result);

            var uniqueItems = await api.GetUniqueItemTiersAsync(record.League);
            var curioItems = await api.GetCurioItemTiersAsync();

            await repository.UpsertItemTiersAsync(
                uniqueItems.Concat(curioItems));

            var ladderData = new LadderRecord()
            {
                LastUpdate = DateTime.UtcNow,
                Username = record.Username,
                League = record.League,
                OwnedUniques = ownership
            };

            await repository.SaveAsync(ladderData);
        }
    }
}
