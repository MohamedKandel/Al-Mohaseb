using System;
using Al_Mohaseb_API.Data;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class RevokedTokensCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RevokedTokensCleanupService> _logger;

    public RevokedTokensCleanupService(
        IServiceScopeFactory scopeFactory,
        ILogger<RevokedTokensCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // run once at startup, then every hour
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        do
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDBContext>();

                var deleted = await db.RevokedTokens
                    .Where(x => x.ExpiresAt < DateTime.UtcNow.AddMinutes(-10))
                    .ExecuteDeleteAsync(stoppingToken);

                if (deleted > 0)
                    _logger.LogInformation("Removed {Count} expired revoked tokens", deleted);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RevokedTokens cleanup failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}