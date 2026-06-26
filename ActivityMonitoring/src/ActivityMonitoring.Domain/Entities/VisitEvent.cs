using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Domain.Entities;

/// <summary>
/// Событие посещаемости — доменная сущность, заменяющая учебный ActivityEvent.
/// Фиксирует факт: кто, в какой группе, какого типа отметка, когда и насколько критично.
/// </summary>
public class VisitEvent
{
    public int Id { get; set; }

    /// <summary>Пользователь (студент), к которому относится отметка.</summary>
    public int UserId { get; set; }
    public User? User { get; set; }

    /// <summary>НОВОЕ ПОЛЕ адаптации: учебная группа, по которой считается посещаемость.</summary>
    public string GroupId { get; set; } = string.Empty;

    /// <summary>Тип отметки: присутствие / опоздание / отсутствие.</summary>
    public VisitEventType EventType { get; set; }

    /// <summary>Важность (для отсутствий — Critical).</summary>
    public EventSeverity Severity { get; set; } = EventSeverity.Normal;

    /// <summary>Момент фиксации отметки.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Источник отметки (например, "web", "turnstile", "manual").</summary>
    public string Source { get; set; } = "manual";
}
