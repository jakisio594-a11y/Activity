using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Enums;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ActivityMonitoring.Application.Services;

/// <summary>
/// Аналитика посещаемости. Результат кэшируется в памяти и сбрасывается
/// при создании/удалении событий (через InvalidateCache).
/// </summary>
public class AnalyticsService : IAnalyticsService
{
    private const string CacheKey = "analytics_summary";
    private readonly IVisitEventRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<AnalyticsService> _logger;

    public AnalyticsService(
        IVisitEventRepository repository,
        IMemoryCache cache,
        ILogger<AnalyticsService> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<AnalyticsSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(CacheKey, out AnalyticsSummaryDto? cached) && cached is not null)
        {
            _logger.LogInformation("Аналитика отдана из кэша.");
            return cached;
        }

        _logger.LogInformation("Аналитика пересчитывается из базы.");
        var all = await _repository.GetAllAsync(ct);

        var topTypes = all
            .GroupBy(e => e.EventType)
            .Select(g => new EventTypeCountDto(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();

        var byGroup = all
            .GroupBy(e => e.GroupId)
            .Select(g =>
            {
                int present = g.Count(x => x.EventType == VisitEventType.VisitRegistered);
                int late = g.Count(x => x.EventType == VisitEventType.LateVisit);
                int absent = g.Count(x => x.EventType == VisitEventType.Absence);
                int total = present + late + absent;
                // Явка = (присутствия + опоздания) / все отметки
                double rate = total == 0 ? 0 : Math.Round((present + late) * 100.0 / total, 1);
                return new GroupAttendanceDto(g.Key, present, late, absent, rate);
            })
            .OrderBy(x => x.GroupId)
            .ToList();

        var topUsers = all
            .GroupBy(e => new { e.UserId, UserName = e.User?.UserName ?? string.Empty })
            .Select(g => new UserActivityDto(g.Key.UserId, g.Key.UserName, g.Count()))
            .OrderByDescending(x => x.EventCount)
            .Take(5)
            .ToList();

        var lastCritical = all
            .Where(e => e.Severity == EventSeverity.Critical)
            .OrderByDescending(e => e.CreatedAt)
            .Take(10)
            .Select(e => e.ToDto())
            .ToList();

        var summary = new AnalyticsSummaryDto(all.Count, topTypes, byGroup, topUsers, lastCritical);

        _cache.Set(CacheKey, summary, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });

        return summary;
    }

    public void InvalidateCache()
    {
        _cache.Remove(CacheKey);
        _logger.LogInformation("Кэш аналитики сброшен.");
    }
}
