using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Application.DTO;

/// <summary>Данные для создания новой отметки посещаемости.</summary>
public record CreateVisitEventDto(
    int UserId,
    string GroupId,
    VisitEventType EventType,
    string? Source = "manual");
