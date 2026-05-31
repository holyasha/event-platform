using event_platform.dto.request;
using event_platform.model;

namespace event_platform.interfaces;

public interface IVenueService
{
    Task<IReadOnlyList<Venue>> GetAllAsync();
    Task<Venue?> GetByIdAsync(Guid id);
    Task<Venue> AddAsync(CreateVenueRequest request);
    Task<Venue?> UpdateAsync(Guid id, UpdateVenueRequest request);
    Task<bool> DeleteAsync(Guid id);
}
