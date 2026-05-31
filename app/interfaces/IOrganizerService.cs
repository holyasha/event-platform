using event_platform.dto.request;
using event_platform.model;

namespace event_platform.interfaces;

public interface IOrganizerService
{
    Task<IReadOnlyList<Organizer>> GetAllAsync();
    Task<Organizer?> GetByIdAsync(Guid id);
    Task<Organizer> AddAsync(CreateOrganizerRequest request);
    Task<Organizer?> UpdateAsync(Guid id, UpdateOrganizerRequest request);
    Task<bool> DeleteAsync(Guid id);
}
