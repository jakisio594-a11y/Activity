using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Application.Common;

/// <summary>
/// Параметры фильтрации списка событий.
/// ВАЖНО для адаптации: добавлен фильтр по новому полю GroupId.
/// </summary>
public class VisitEventFilter
{
    /// <summary>Фильтр по учебной группе (новое поле адаптации).</summary>
    public string? GroupId { get; set; }

    public VisitEventType? EventType { get; set; }
    public int? UserId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
