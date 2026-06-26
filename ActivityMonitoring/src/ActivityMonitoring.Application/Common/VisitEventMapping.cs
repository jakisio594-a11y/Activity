using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Domain.Entities;

namespace ActivityMonitoring.Application.Common;

/// <summary>Преобразование доменной сущности в DTO.</summary>
public static class VisitEventMapping
{
    public static VisitEventDto ToDto(this VisitEvent e) => new(
        e.Id,
        e.UserId,
        e.User?.UserName ?? string.Empty,
        e.GroupId,
        e.EventType,
        e.Severity,
        e.CreatedAt,
        e.Source);
}
