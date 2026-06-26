using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Domain.Entities;

namespace ActivityMonitoring.Application.Interfaces;

public interface IVisitEventRepository
{
    Task<(IReadOnlyList<VisitEvent> Items, int Total)> GetAsync(VisitEventFilter filter, CancellationToken ct = default);
    Task<VisitEvent?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<VisitEvent> AddAsync(VisitEvent entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<VisitEvent> entities, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<VisitEvent>> GetAllAsync(CancellationToken ct = default);
}
