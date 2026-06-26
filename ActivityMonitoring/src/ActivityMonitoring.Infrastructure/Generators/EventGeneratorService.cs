using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Entities;
using ActivityMonitoring.Domain.Enums;
using ActivityMonitoring.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ActivityMonitoring.Infrastructure.Generators;

/// <summary>
/// Генератор тестовой нагрузки: создаёт случайные отметки посещаемости
/// по реальным группам и типам событий, чтобы наполнить базу для аналитики.
/// </summary>
public class EventGeneratorService : IEventGeneratorService
{
    private static readonly string[] Groups = { "ДКИП302-прог", "ДКИП301-прог", "ДКИП202-прог", "ДКИП201-прог" };
    private static readonly VisitEventType[] Types =
    {
        VisitEventType.VisitRegistered, VisitEventType.VisitRegistered, VisitEventType.VisitRegistered,
        VisitEventType.LateVisit, VisitEventType.Absence
    }; // присутствие встречается чаще

    private readonly AppDbContext _db;
    private readonly IAnalyticsService _analytics;
    private readonly ILogger<EventGeneratorService> _logger;

    public EventGeneratorService(AppDbContext db, IAnalyticsService analytics, ILogger<EventGeneratorService> logger)
    {
        _db = db;
        _analytics = analytics;
        _logger = logger;
    }

    public async Task<int> GenerateAsync(int count, CancellationToken ct = default)
    {
        if (count < 1) count = 1;
        if (count > 10_000) count = 10_000;

        var userIds = await _db.Users.Select(u => u.Id).ToListAsync(ct);
        if (userIds.Count == 0)
            throw new InvalidOperationException("Нет пользователей в базе. Сначала выполните миграции и сидинг.");

        var rnd = Random.Shared;
        var batch = new List<VisitEvent>(count);

        for (int i = 0; i < count; i++)
        {
            var type = Types[rnd.Next(Types.Length)];
            batch.Add(new VisitEvent
            {
                UserId = userIds[rnd.Next(userIds.Count)],
                GroupId = Groups[rnd.Next(Groups.Length)],
                EventType = type,
                Severity = type switch
                {
                    VisitEventType.Absence => EventSeverity.Critical,
                    VisitEventType.LateVisit => EventSeverity.Warning,
                    _ => EventSeverity.Normal
                },
                Source = "generator",
                CreatedAt = DateTime.UtcNow.AddMinutes(-rnd.Next(0, 60 * 24 * 30)) // за последний месяц
            });
        }

        await _db.VisitEvents.AddRangeAsync(batch, ct);
        await _db.SaveChangesAsync(ct);
        _analytics.InvalidateCache();

        _logger.LogInformation("Сгенерировано {Count} отметок посещаемости.", count);
        return count;
    }
}
