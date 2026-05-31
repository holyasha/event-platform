using event_platform.dto.request;
using event_platform.model;

namespace event_platform.interfaces;

public interface ITicketCategoryService
{
    Task<IReadOnlyList<TicketCategory>> GetAllAsync();
    Task<IReadOnlyList<TicketCategory>> GetByEventIdAsync(Guid eventId);
    Task<TicketCategory?> GetByIdAsync(Guid id);
    Task<TicketCategory> AddAsync(CreateTicketCategoryRequest request);
    Task<TicketCategory?> UpdateAsync(Guid id, UpdateTicketCategoryRequest request);
    Task<bool> DeleteAsync(Guid id);
}
