using event_platform.dto.request;
using event_platform.model;

namespace event_platform.interfaces;

public interface IParticipantService
{
    Task<IReadOnlyList<Participant>> GetAllAsync();
    Task<Participant?> GetByIdAsync(Guid id);
    Task<Participant> AddAsync(CreateParticipantRequest request);
    Task<Participant?> UpdateAsync(Guid id, UpdateParticipantRequest request);
    Task<bool> DeleteAsync(Guid id);
}
