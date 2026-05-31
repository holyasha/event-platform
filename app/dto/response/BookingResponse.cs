namespace event_platform.dto.response;

public class BookingResponse
{
    public Guid Id { get; set; }
    public Guid ParticipantId { get; set; }
    public string ParticipantName { get; set; } = string.Empty;
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public Guid[] TicketCategoryIds { get; set; } = [];
    public decimal TotalCost { get; set; }
    public int SeatsBooked { get; set; }
    public int EarnedBonusPoints { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Status { get; set; } = string.Empty;
}
