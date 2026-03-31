using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Project04.Domain.Enums;
using Project04.Infrastructure.Persistence;

namespace Project04.Infrastructure.Services;

public class PetStatDecayService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<PetStatDecayService> _logger;

    // Her 30 dakikada bir calis
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(30);

    public PetStatDecayService(IServiceProvider services, ILogger<PetStatDecayService> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PetStatDecayService baslatildi.");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(Interval, stoppingToken);

            try
            {
                await DecayAllPetsAsync(stoppingToken);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stat decay sirasinda hata olustu.");
            }
        }
    }

    private async Task DecayAllPetsAsync(CancellationToken ct)
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var pets = await db.Pets
            .Include(p => p.Template)
            .Include(p => p.Couple)
            .Where(p => p.Couple.Status != CoupleStatus.Dissolved)
            .ToListAsync(ct);

        if (pets.Count == 0) return;

        foreach (var pet in pets)
        {
            // Template'deki orana gore dus (minimum 1, maksimum 10)
            int hungerDecay = Math.Clamp(pet.Template.BaseHungerRate, 1, 10);
            int happinessDecay = Math.Clamp(pet.Template.BaseHappinessRate, 1, 10);
            int cleanlinessDecay = 3; // sabit

            pet.Hunger      = Math.Max(0, pet.Hunger      - hungerDecay);
            pet.Happiness   = Math.Max(0, pet.Happiness   - happinessDecay);
            pet.Cleanliness = Math.Max(0, pet.Cleanliness - cleanlinessDecay);
            pet.Health      = (pet.Hunger + pet.Happiness + pet.Cleanliness) / 3;
        }

        await db.SaveChangesAsync(ct);

        _logger.LogInformation("{Count} evcil hayvanin istatistikleri dusuruldu.", pets.Count);
    }
}
