namespace ActivityMonitoring.Domain.Enums;

/// <summary>
/// Важность события. Для посещаемости: обычное присутствие — Normal,
/// опоздание — Warning, отсутствие — Critical (попадает в "последние критические события").
/// </summary>
public enum EventSeverity
{
    Normal = 0,
    Warning = 1,
    Critical = 2
}
