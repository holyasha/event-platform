namespace event_platform.dto.request;

public class CreateBookingRequest
{
    public Guid ParticipantId { get; set; }
    public Guid EventId { get; set; }
    public List<Guid> TicketCategoryIds { get; set; } = [];
}
