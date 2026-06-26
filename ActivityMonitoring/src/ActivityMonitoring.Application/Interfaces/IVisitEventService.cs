using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Application.DTO;

namespace ActivityMonitoring.Application.Interfaces;

public interface IVisitEventService
{
    Task<(IReadOnlyList<VisitEventDto> Items, int Total)> GetAsync(VisitEventFilter filter, CancellationToken ct = default);
    Task<VisitEventDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<VisitEventDto> CreateAsync(CreateVisitEventDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
