using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Application.DTO;

/// <summary>Аналитическая сводка по посещаемости.</summary>
public record AnalyticsSummaryDto(
    int TotalEvents,
    IReadOnlyList<EventTypeCountDto> TopEventTypes,
    IReadOnlyList<GroupAttendanceDto> AttendanceByGroup,
    IReadOnlyList<UserActivityDto> TopUsers,
    IReadOnlyList<VisitEventDto> LastCriticalEvents);

public record EventTypeCountDto(VisitEventType Type, int Count);

public record GroupAttendanceDto(
    string GroupId,
    int Present,
    int Late,
    int Absent,
    double AttendanceRate);

public record UserActivityDto(int UserId, string UserName, int EventCount);
