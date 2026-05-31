using event_platform.dto.response;
using event_platform.model;

namespace event_platform.dto;

public interface IMapper
{
    VenueResponse Map(Venue venue);
    EventResponse Map(Event evt);
    OrganizerResponse Map(Organizer organizer);
    ParticipantResponse Map(Participant participant);
    ParticipantBonusResponse MapBonus(Participant participant);
    TicketCategoryResponse Map(TicketCategory category);
    BookingResponse Map(Booking booking);
}
