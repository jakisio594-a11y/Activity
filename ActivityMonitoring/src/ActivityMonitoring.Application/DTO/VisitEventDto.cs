using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Application.DTO;

/// <summary>Событие посещаемости в виде, отдаваемом наружу через API.</summary>
public record VisitEventDto(
    int Id,
    int UserId,
    string UserName,
    string GroupId,
    VisitEventType EventType,
    EventSeverity Severity,
    DateTime CreatedAt,
    string Source);
