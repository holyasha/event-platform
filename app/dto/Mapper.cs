using event_platform.dto.response;
using event_platform.model;

namespace event_platform.dto;

public class Mapper : IMapper
{
    public VenueResponse Map(Venue venue) => new()
    {
        Id = venue.Id,
        Name = venue.Name,
        Address = venue.Address,
        Capacity = venue.Capacity,
        Description = venue.Description
    };

    public EventResponse Map(Event evt) => new()
    {
        Id = evt.Id,
        Name = evt.Name,
        Description = evt.Description,
        VenueId = evt.VenueId,
        OrganizerId = evt.OrganizerId,
        StartDateUtc = evt.StartDateUtc,
        EndDateUtc = evt.EndDateUtc,
        TotalSeats = evt.TotalSeats,
        BookedSeats = evt.BookedSeats,
        Status = evt.Status
    };

    public OrganizerResponse Map(Organizer organizer) => new()
    {
        Id = organizer.Id,
        Name = organizer.Name,
        Email = organizer.Email,
        Phone = organizer.Phone,
        Description = organizer.Description
    };

    public ParticipantResponse Map(Participant participant) => new()
    {
        Id = participant.Id,
        FullName = participant.FullName,
        Email = participant.Email,
        Phone = participant.Phone,
        BonusPoints = participant.BonusPoints
    };

    public ParticipantBonusResponse MapBonus(Participant participant) => new()
    {
        Id = participant.Id,
        FullName = participant.FullName,
        BonusPoints = participant.BonusPoints
    };

    public TicketCategoryResponse Map(TicketCategory category) => new()
    {
        Id = category.Id,
        EventId = category.EventId,
        Name = category.Name,
        Price = category.Price,
        AvailableTickets = category.AvailableTickets,
        Description = category.Description
    };

    public BookingResponse Map(Booking booking) => new()
    {
        Id = booking.Id,
        ParticipantId = booking.ParticipantId,
        ParticipantName = booking.ParticipantName,
        EventId = booking.EventId,
        EventName = booking.EventName,
        TicketCategoryIds = booking.TicketCategoryIds,
        TotalCost = booking.TotalCost,
        SeatsBooked = booking.SeatsBooked,
        EarnedBonusPoints = booking.EarnedBonusPoints,
        CreatedAtUtc = booking.CreatedAtUtc,
        Status = booking.Status
    };
}
