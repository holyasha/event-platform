using event_platform.dto.request;
using event_platform.model;

namespace event_platform.interfaces;

public interface IEventService
{
    Task<IReadOnlyList<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Event>> SearchAsync(string? name, Guid? venueId, Guid? organizerId, string? status);
    Task<Event> AddAsync(CreateEventRequest request);
    Task<Event?> UpdateAsync(Guid id, UpdateEventRequest request);
    Task<bool> DeleteAsync(Guid id);
}
