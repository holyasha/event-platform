using event_platform.dto.request;
using event_platform.model;

namespace event_platform.interfaces;

public interface IBookingService
{
    Task<IReadOnlyList<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Booking>> GetByParticipantIdAsync(Guid participantId);
    Task<Booking> CreateAsync(CreateBookingRequest request);
    Task<bool> CancelAsync(Guid id);
}
