using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Entities;
using ActivityMonitoring.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace ActivityMonitoring.Application.Services;

/// <summary>
/// Бизнес-логика работы с отметками посещаемости.
/// Проверяет правила, расставляет важность и сбрасывает кэш аналитики при изменениях.
/// </summary>
public class VisitEventService : IVisitEventService
{
    private readonly IVisitEventRepository _repository;
    private readonly IAnalyticsService _analytics;
    private readonly ILogger<VisitEventService> _logger;

    public VisitEventService(
        IVisitEventRepository repository,
        IAnalyticsService analytics,
        ILogger<VisitEventService> logger)
    {
        _repository = repository;
        _analytics = analytics;
        _logger = logger;
    }

    public async Task<(IReadOnlyList<VisitEventDto> Items, int Total)> GetAsync(
        VisitEventFilter filter, CancellationToken ct = default)
    {
        var (items, total) = await _repository.GetAsync(filter, ct);
        return (items.Select(x => x.ToDto()).ToList(), total);
    }

    public async Task<VisitEventDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repository.GetByIdAsync(id, ct);
        return entity?.ToDto();
    }

    public async Task<VisitEventDto> CreateAsync(CreateVisitEventDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.GroupId))
            throw new ArgumentException("Группа (GroupId) обязательна для отметки посещаемости.");

        var entity = new VisitEvent
        {
            UserId = dto.UserId,
            GroupId = dto.GroupId.Trim(),
            EventType = dto.EventType,
            Severity = MapSeverity(dto.EventType),
            Source = string.IsNullOrWhiteSpace(dto.Source) ? "manual" : dto.Source!,
            CreatedAt = DateTime.UtcNow
        };

        var saved = await _repository.AddAsync(entity, ct);
        _analytics.InvalidateCache();
        _logger.LogInformation(
            "Создана отметка посещаемости: User={UserId}, Group={GroupId}, Type={Type}",
            saved.UserId, saved.GroupId, saved.EventType);

        return saved.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var deleted = await _repository.DeleteAsync(id, ct);
        if (deleted)
        {
            _analytics.InvalidateCache();
            _logger.LogInformation("Удалена отметка посещаемости Id={Id}", id);
        }
        return deleted;
    }

    /// <summary>Правило важности: отсутствие — критично, опоздание — предупреждение.</summary>
    private static EventSeverity MapSeverity(VisitEventType type) => type switch
    {
        VisitEventType.Absence => EventSeverity.Critical,
        VisitEventType.LateVisit => EventSeverity.Warning,
        _ => EventSeverity.Normal
    };
}
