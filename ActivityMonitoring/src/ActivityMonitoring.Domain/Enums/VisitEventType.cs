namespace ActivityMonitoring.Domain.Enums;

/// <summary>
/// Тип события посещаемости (адаптация базового ActivityEvent под учёт посещаемости).
/// </summary>
public enum VisitEventType
{
    /// <summary>Студент отмечен как присутствующий.</summary>
    VisitRegistered = 0,

    /// <summary>Студент пришёл с опозданием.</summary>
    LateVisit = 1,

    /// <summary>Студент отсутствовал.</summary>
    Absence = 2
}
